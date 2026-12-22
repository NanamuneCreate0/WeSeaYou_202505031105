using UnityEngine;

public class AreaInitializer : MonoBehaviour
{
    [SerializeField]
    MainCamera mainCamera;

    [SerializeField]
    SceneInitializer_ActionScene sceneInitializer;

    [SerializeField]
    GameObject borderObjLeft;

    [SerializeField]
    GameObject borderObjRight;

    [SerializeField]
    GameObject startObj;

    [SerializeField, Tooltip("Chapter to load after reaching the goal. None keeps the original progression.")]
    private PublicStaticStatus.Chapter goalChapter = PublicStaticStatus.Chapter.None;
    public PublicStaticStatus.Chapter GoalChapter => goalChapter;

    private void Awake()
    {
        mainCamera.SetBorderObjects(borderObjLeft, borderObjRight);
        sceneInitializer.SetStartObj(startObj);
    }
}