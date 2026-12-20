using UnityEngine;

[CreateAssetMenu(fileName = "UILocalizationKeys", menuName = "Localization/UI Keys")]
public class UILocalizationKeys : ScriptableObject
{
    [Header("Main Menu")]
    public string mainTitle = "ui_main_title";
    public string soundToggle = "ui_sound";
    public string musicToggle = "ui_music";

    [Header("Panel Description (Hint)")]
    public string hintTitle = "ui_hint";

    [Header("Panel Result")]
    public string resultTitle = "ui_result_title";
    public string restartButton = "ui_result_restart";
    public string mainMenuButton = "ui_result_main_menu";
    public string winMessage = "ui_result_win_message";
    public string loseMessage = "ui_result_lose_message";
}