using UnityEngine;

public class KeyConfigReflector_TV : MonoBehaviour
{
    private enum DisplayMode { SwapABXY, SeaSkillMovement, SeaSkillPower }

    [SerializeField] private DisplayMode displayMode;
    [SerializeField] private SpriteRenderer originalDisplay;
    [SerializeField] private GameObject alternateDisplay;
    [SerializeField] private bool useAlternateWhenSwapped;

    [SerializeField] private GameObject triangleAdvanced;
    [SerializeField] private GameObject squareAdvanced;

    private void OnEnable()
    {
        PublicStaticStatus.ChangeKeyConfig += ApplyKeyConfig;
        ApplyKeyConfig();
    }

    private void OnDisable()
    {
        PublicStaticStatus.ChangeKeyConfig -= ApplyKeyConfig;
    }

    private void ApplyKeyConfig()
    {
        // Area1_202612 の左から2番目のTV（角パワー案内）専用。
        // 前半は SwapABXY で△・□、後半は角パワーの簡単操作・上級操作で切り替える。
        if (displayMode == DisplayMode.SeaSkillPower)
        {
            bool triangle = PublicStaticStatus.SwapABXY;
            bool easy = PublicStaticStatus.EasyUtyuSkill_Config;

            // 本体は△・簡単。ほかの3通りは子プレハブを使用する。
            bool showOriginal = triangle && easy;
            originalDisplay.forceRenderingOff = !showOriginal;
            var originalAnimator = originalDisplay.GetComponent<Animator>();
            if (originalAnimator.enabled != showOriginal)
            {
                originalAnimator.enabled = showOriginal;
                if (showOriginal) originalAnimator.Rebind();
            }
            alternateDisplay.SetActive(!triangle && easy);
            triangleAdvanced.SetActive(triangle && !easy);
            squareAdvanced.SetActive(!triangle && !easy);
            return;
        }

        bool showAlternate = displayMode == DisplayMode.SeaSkillMovement
            ? !PublicStaticStatus.EasyUtyuSkill_Config
            : PublicStaticStatus.SwapABXY == useAlternateWhenSwapped;
        originalDisplay.forceRenderingOff = showAlternate;
        alternateDisplay.SetActive(showAlternate);
    }
}
