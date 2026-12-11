using UnityEngine;

[CreateAssetMenu(fileName = "UILocalizationKeys", menuName = "Localization/UI Keys")]
public class UILocalizationKeys : ScriptableObject
{
    [Header("Panel Description")]
    public string hintTitle = "ui_hint";
    [Header("Panel Result")]
    public string resultTitle = "ui_result_title";
    public string restartButton = "ui_result_restart";
    public string mainMenuButton = "ui_result_main_menu";
}