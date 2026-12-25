using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneOnActivate : MonoBehaviour, IActivatable
{
    [SerializeField] bool isGoal=false; 
    [SerializeField] Animator fadeAnimator;
    [SerializeField] private GameModeController_ActionScene gameModeController;
    private bool goalReached;

    public void Activate()
    {
        if (isGoal && !goalReached)
        {
            goalReached = true;
            StageCheckpoint.EndAttempt();
            var area = GetComponentInParent<AreaInitializer>();
            if (area && area.GoalChapter != PublicStaticStatus.Chapter.None)
                PublicStaticStatus.ClearedChapter = area.GoalChapter;
            else
                PublicStaticStatus.ClearedChapter++; // TestArea and older scenes without a setting.

            Debug.Log(PublicStaticStatus.ClearedChapter + "‚ÉˆÚ‚è‚Ü‚·");

            StartCoroutine(GoalCoroutine());
        }
    }
    IEnumerator GoalCoroutine()
    {
        gameModeController.ChangeGameMode(GameModeController_ActionScene.GameMode.Event,true);

        float constFloat = 2f;
        fadeAnimator.speed = 1/constFloat;
        fadeAnimator.SetTrigger("FadeOut");

        yield return new WaitForSeconds(constFloat);

        Debug.Log(PublicStaticStatus.ClearedChapter + "adfad");
        SceneManager.LoadScene("StillScene01");
    }
}
