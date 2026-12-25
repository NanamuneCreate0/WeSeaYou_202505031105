using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

// Install scene bindings before gameplay components subscribe in OnEnable.
[DefaultExecutionOrder(-2)]
public class SceneInitializer_ActionScene : MonoBehaviour
{
    [System.Serializable]
    public class StartObjectToPlace
    {
        public GameObject obj;
        public Vector3 offset;
    }
    [SerializeField]
    List<StartObjectToPlace> objects;
    [SerializeField]
    GameObject StartObj;
    [SerializeField]
    GameObject FadePannel;

    [SerializeField]
    List<ChikyuSkillItemData> debugItems = new List<ChikyuSkillItemData>();
    [SerializeField] private GameObject chapterAObj;
    [SerializeField] private GameObject chapterBObj;
    [SerializeField] private GameObject chapterCObj;
    [SerializeField] private GameObject otherObj;

    [SerializeField] private AudioClip BGM;
    [SerializeField] private AudioClip BGM2;

    [SerializeField] private GameModeController_ActionScene gameModeController;
    [SerializeField] private ActionModeChanger actionModeChanger;
    private void Awake()
    {
        if (gameObject.scene.name == "ActionScene_Nana2")
            gameObject.AddComponent<Nana2Controls>().Initialize(actionModeChanger);
    }

    void Start()
    {
        Application.targetFrameRate = 60;

        //各ボタンの初期化は各々Scriptがやるが、ボタン割り当ては初期化する。
        PublicStaticStatus.SwapABXY = PublicStaticStatus.SwapABXY;

        gameModeController.ChangeGameMode(GameModeController_ActionScene.GameMode.Action, true);
        actionModeChanger.ChangeActionMode(ActionModeChanger.ActionModeType.Neutral, ActionModeChanger.ActionModeType.Neutral);
        DebugFunction();
        //Chapterに相当するStageを有効化
        GameObject area = ActivateChapterArea();
        Vector3 spawn = StageCheckpoint.ResolveSpawn(area, StartObj.transform.position);

        foreach (StartObjectToPlace so in objects)
        {
            if (so.obj != null)
            {
                so.obj.transform.position = spawn + so.offset;
            }
        }

        //BGM
        BGMManager_ActionScene.Instance.PlayBGM(BGM);
        SubBGMManager_ActionScene.Instance.PlayBGM(BGM2);
    }

    private GameObject ActivateChapterArea()
    {
        GameObject selectedArea = PublicStaticStatus.ClearedChapter switch
        {
            PublicStaticStatus.Chapter.ChapterA => chapterAObj,
            PublicStaticStatus.Chapter.ChapterB => chapterBObj,
            PublicStaticStatus.Chapter.ChapterC => chapterCObj,
            _ => otherObj
        };

        foreach (Transform sibling in selectedArea.transform.parent)
        {
            if (sibling.gameObject != selectedArea && sibling.TryGetComponent<AreaInitializer>(out _))
                sibling.gameObject.SetActive(false);
        }
        selectedArea.SetActive(true);
        return selectedArea;
    }

    public void SetStartObj(GameObject startObj)
    {
        StartObj = startObj;
    }
    void DebugFunction()
    {
        //Item足す
        PublicStaticItem.ChikyuSkillItemList.Clear();
        Debug.Log("Get Item for Debug");
        foreach (ChikyuSkillItemData item in debugItems)
        {
            PublicStaticItem.ChikyuSkillItemList.Add(item);
        }
    }
}
