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

    private RectTransform easyPanel, advancedPanel;

    public void Bind(SeaSkillExecutor source)
    {
        executor = source;
        easyPanel = transform.parent.Find("easy/Background") as RectTransform;
        advancedPanel = transform.parent.Find("advanced/Background") as RectTransform;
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
        tracked = null;
        pointer.enabled = leftHint.enabled = rightHint.enabled = false;
    }

    private void LateUpdate()
    {
        var camera = Camera.main;
        var target = executor ? executor.CurrentTarget : null;
        if (!camera || !target || !target.isActiveAndEnabled)
        {
            Clear();
            return;
        }

        Vector3 destination = target.bounds.center;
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
        // Hold the smallest frame during travel, then open once and stay open.
        float sinceArrival = elapsed - travelSeconds;
        if (sinceArrival < 0.15f) return 1;
        if (sinceArrival < 0.20f) return 0;
        if (sinceArrival < 0.25f) return 2;
        return 3;
    }

    private void Hint(Image image, Camera camera, bool right)
    {
        var candidate = executor.GetNeighbor(right);
        if (!candidate)
        {
            image.enabled = false;
            return;
        }
        var bounds = candidate.bounds;
        var corner = new Vector3(right ? bounds.max.x : bounds.min.x, bounds.max.y, bounds.center.z);
        Place(image, camera, corner, new Vector2(right ? 22 : -22, 18));

        var panel = easyPanel && easyPanel.gameObject.activeInHierarchy ? easyPanel : advancedPanel;
        if (!panel || !panel.gameObject.activeInHierarchy) return;
        var icon = image.rectTransform;
        Vector2 center = panel.InverseTransformPoint(icon.position);
        var area = icon.rect;
        area.position += center;
        if (area.Overlaps(panel.rect))
            icon.anchoredPosition += Vector2.up * (panel.rect.yMax - area.yMin + 4f);
    }

    private void Place(Image image, Camera camera, Vector3 world, Vector2 offset)
    {
        var screen = camera.WorldToScreenPoint(world);
        image.enabled = screen.z > 0f;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, screen, null, out var point))
            image.rectTransform.anchoredPosition = point + offset;
    }
}
