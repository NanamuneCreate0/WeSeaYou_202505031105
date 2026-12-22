using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Mode = GameModeController_ActionScene.GameMode;

public class MainCamera : MonoBehaviour
{
    [SerializeField]
    GameObject MyMainCamera;

    [SerializeField]
    GameObject MyChikyu;

    [SerializeField]
    Vector3 Misalignment;

    [SerializeField]
    GameObject borderObjLeft;

    [SerializeField]
    GameObject borderObjRight;

    private Camera view;
    private bool initialPositionSet;

    private void Awake()
    {
        view = MyMainCamera.GetComponent<Camera>();
    }

    private readonly Queue<(Vector3 plate, MonoBehaviour target)> pending = new();
    private bool revealing;

    public void RevealSwitch(Vector3 plate, MonoBehaviour target)
    {
        pending.Enqueue((plate, target));
        if (!revealing) StartCoroutine(ShowSwitches());
    }

    private IEnumerator ShowSwitches()
    {
        revealing = true;
        var controller = FindFirstObjectByType<GameModeController_ActionScene>();
        try
        {
            if (controller) controller.ChangeGameMode(Mode.Event, true);
            while (pending.Count > 0)
            {
                var (plate, target) = pending.Dequeue();

                if (SEManager_Nana.Instance && GameAssetManager.Instance)
                    SEManager_Nana.Instance.PlaySE(GameAssetManager.Instance.GameAssets.puzzleSolvedSE);
                yield return Pan(plate);
                yield return new WaitForSeconds(switchHoldSeconds);
                foreach (var item in Expand(target, new HashSet<MonoBehaviour>()))
                {
                    if (!item) continue;
                    var focus = item is ChangePoweredOnActivate power ? power.Focus : item.transform;
                    yield return Pan(focus.position, focus);
                    yield return new WaitForSeconds(0.15f);
                    if (!item) continue;
                    ((IActivatable)item).Activate();
                    yield return new WaitForSeconds(0.55f);
                }
            }
        }
        finally
        {
            revealing = false;
            if (controller && InputManager.Instance) controller.ChangeGameMode(Mode.Action, true);
        }
    }

    private static IEnumerable<MonoBehaviour> Expand(MonoBehaviour item, HashSet<MonoBehaviour> path)
    {
        if (!item || item is not IActivatable || !path.Add(item)) yield break;
        if (item is MultiTargetActivatorOnActivate group)
        {
            foreach (var child in group.Targets)
                foreach (var leaf in Expand(child, path))
                    yield return leaf;
        }
        else yield return item;
        path.Remove(item);
    }

    [SerializeField, Min(0.1f)] private float switchPanSpeed = 12f;
    [SerializeField, Min(0f)] private float switchHoldSeconds = 0.5f;

    private IEnumerator Pan(Vector3 point, Transform focus = null)
    {
        var rig = MyMainCamera.transform;
        while (true)
        {
            var destination = FramePosition(focus ? focus.position : point);
            rig.position = Vector3.MoveTowards(rig.position, destination,
                Mathf.Max(0.1f, switchPanSpeed) * Time.deltaTime);
            if (rig.position == destination) yield break;
            yield return null;
        }
    }

    private Vector3 FramePosition(Vector3 point)
    {
        var position = new Vector3(point.x, point.y, -1f) + Misalignment;
        GetLimits(out float min, out float max);
        position.x = Mathf.Clamp(position.x, min, max);
        return position;
    }

    void Update()
    {
        if (revealing) return;
        // ƒJƒƒ‰’Ç]æ
        Vector3 targetPos = new Vector3(
            MyChikyu.transform.position.x,
            MyChikyu.transform.position.y,
            -1
        ) + Misalignment;

        // ƒJƒƒ‰’†S‚ÌXˆÚ“®”ÍˆÍ‚ðŒvŽZ
        GetLimits(out float cameraMinX, out float cameraMaxX);

        targetPos.x = Mathf.Clamp(targetPos.x, cameraMinX, cameraMaxX);

        // Start places the player before the first Update and camera render.
        if (!initialPositionSet)
        {
            MyMainCamera.transform.position = targetPos;
            initialPositionSet = true;
            return;
        }

        // ƒJƒƒ‰’Ç]
        Vector3 next = Vector3.Lerp(
            targetPos,
            MyMainCamera.transform.position,
            Mathf.Pow(0.1f, Time.deltaTime)
        );
        // Resizing the viewport can put the previous position outside the new bounds.
        next.x = Mathf.Clamp(next.x, cameraMinX, cameraMaxX);
        MyMainCamera.transform.position = next;
    }

    private void GetLimits(out float cameraMinX, out float cameraMaxX)
    {
        float left = borderObjLeft.transform.position.x;
        float right = borderObjRight.transform.position.x;
        float halfWidth = view.orthographicSize * view.aspect;
        cameraMinX = left + halfWidth;
        cameraMaxX = right - halfWidth;
        // Center the view if the entire area is narrower than the viewport.
        if (cameraMinX > cameraMaxX)
            cameraMinX = cameraMaxX = (left + right) * 0.5f;
    }

    public void SetBorderObjects(GameObject left, GameObject right)
    {
        borderObjLeft = left;
        borderObjRight = right;
    }
}