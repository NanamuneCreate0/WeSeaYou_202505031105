using UnityEngine;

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

    void Update()
    {
        // ÉJÉÅÉâí«è]êÊ
        Vector3 targetPos = new Vector3(
            MyChikyu.transform.position.x,
            MyChikyu.transform.position.y,
            -1
        ) + Misalignment;

        // ÉJÉÅÉâíÜêSÇÃXà⁄ìÆîÕàÕÇåvéZ
        float left = borderObjLeft.transform.position.x;
        float right = borderObjRight.transform.position.x;
        float halfWidth = view.orthographicSize * view.aspect;
        float cameraMinX = left + halfWidth;
        float cameraMaxX = right - halfWidth;
        // Center the view if the entire area is narrower than the viewport.
        if (cameraMinX > cameraMaxX)
            cameraMinX = cameraMaxX = (left + right) * 0.5f;

        targetPos.x = Mathf.Clamp(targetPos.x, cameraMinX, cameraMaxX);

        // Start places the player before the first Update and camera render.
        if (!initialPositionSet)
        {
            MyMainCamera.transform.position = targetPos;
            initialPositionSet = true;
            return;
        }

        // ÉJÉÅÉâí«è]
        Vector3 next = Vector3.Lerp(
            targetPos,
            MyMainCamera.transform.position,
            Mathf.Pow(0.1f, Time.deltaTime)
        );
        // Resizing the viewport can put the previous position outside the new bounds.
        next.x = Mathf.Clamp(next.x, cameraMinX, cameraMaxX);
        MyMainCamera.transform.position = next;
    }

    public void SetBorderObjects(GameObject left, GameObject right)
    {
        borderObjLeft = left;
        borderObjRight = right;
    }
}