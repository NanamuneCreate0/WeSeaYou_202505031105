using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(1000)]
public sealed class SeaSkillTargetGuide : MonoBehaviour
{
    private SeaSkillExecutor executor;
    [SerializeField] private Image pointer, leftHint, rightHint;
    [SerializeField] private Sprite[] frames;
    [SerializeField, Min(0.01f)] private float travelSeconds = 0.2f;

    private Collider2D tracked;
    private Vector3 origin, displayed;
    private float elapsed;

    private SeaSkillMoveGuide moveGuide;
    private BoxCollider2D playerBody;

    public void Bind(SeaSkillExecutor source)
    {
        executor = source;
        // Draw the pointer behind both movement key groups.
        transform.SetAsFirstSibling();
        moveGuide = transform.parent.GetComponent<SeaSkillMoveGuide>();
        playerBody = source.PlayerBody;
    }

    private void OnEnable()
    {
        pointer.SetNativeSize();
        leftHint.SetNativeSize();
        rightHint.SetNativeSize();
    }

    private void OnDisable() => Clear();

    private void Clear()
    {
        if (moveGuide) moveGuide.PlaceKeys(null);
        tracked = null;
        pointer.enabled = leftHint.enabled = rightHint.enabled = false;
    }

    private void LateUpdate()
    {
        var camera = Camera.main;
        if (camera && playerBody)
        {
            var body = playerBody.bounds;
            var feet = new Vector3(body.center.x, body.min.y, body.center.z);
            if (Project(camera, feet, out var footPoint))
                moveGuide.PlaceCancel(footPoint);
        }

        var target = executor ? executor.CurrentTarget : null;
        if (!camera || !target || !target.isActiveAndEnabled)
        {
            Clear();
            return;
        }

        Vector3 destination = target.bounds.center;
        moveGuide.PlaceKeys(Project(camera, destination, out var center) ? center : (Vector2?)null);
        if (tracked != target)
        {
            // Retarget from the visible position, even during a previous slide.
            origin = tracked ? displayed : destination;
            elapsed = tracked ? 0f : travelSeconds;
            tracked = target;
        }
        else elapsed += Time.deltaTime;

        float t = Mathf.Clamp01(elapsed / travelSeconds);
        float eased = t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(2f - 2f * t, 3f) * 0.5f;
        displayed = Vector3.Lerp(origin, destination, eased);
        var frame = frames[FrameIndex()];
        if (pointer.sprite != frame)
        {
            pointer.sprite = frame;
            pointer.SetNativeSize();
        }
        Place(pointer, camera, displayed, Vector2.zero);
        Hint(leftHint, camera, false);
        Hint(rightHint, camera, true);
    }

    private int FrameIndex()
    {
        float animationTime = Mathf.Repeat(Mathf.Max(0f, elapsed - travelSeconds), 1f);
        float phase = Mathf.Min(animationTime, 1f - animationTime);
        if (phase < 0.15f) return 1;
        if (phase < 0.25f) return 0;
        if (phase < 0.35f) return 2;
        return 3;
    }

    private void Hint(Image image, Camera camera, bool right)
    {
        var action = right ? InputManager.Instance.actions.Player.SkillSelectRight : InputManager.Instance.actions.Player.SkillSelectLeft;
        image.overrideSprite = KeyboardHints.Active ? KeyboardHints.Key(right ? HintKey.D : HintKey.A, action.IsPressed()) : null;
        var candidate = executor.GetNeighbor(right);
        if (!candidate)
        {
            image.enabled = false;
            return;
        }
        var bounds = candidate.bounds;
        var corner = new Vector3(right ? bounds.max.x : bounds.min.x, bounds.max.y, bounds.center.z);
        Place(image, camera, corner, new Vector2(right ? 22 : -22, 18));
    }

    private bool Project(Camera camera, Vector3 world, out Vector2 point)
    {
        var screen = camera.WorldToScreenPoint(world);
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, screen, null, out point) && screen.z > 0f;
    }

    private void Place(Image image, Camera camera, Vector3 world, Vector2 offset)
    {
        image.enabled = Project(camera, world, out var point);
        if (image.enabled) image.rectTransform.anchoredPosition = point + offset;
    }
}
