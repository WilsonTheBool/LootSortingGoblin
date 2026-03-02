using Assets.Scripts.UI;
using UnityEngine;

public class QuestInfoText : InfoTextObject
{
    [SerializeField] TMPro.TMP_Text questName;
    [SerializeField] TMPro.TMP_Text isActiveText;
    [SerializeField] TMPro.TMP_Text bodyText;

    [SerializeField] string ActiveString;
    [SerializeField] string NoActiveString;

    public void SetUp(string nameText, string bodyText, bool isActive)
    {
        questName.text = nameText;
        questName.color = data.GoldTextColor;

        if (isActive)
        {
            isActiveText.text = ActiveString;
            isActiveText.color = data.GoldTextColor;
        }
        else
        {
            isActiveText.text = NoActiveString;
            isActiveText.color = data.GrayTextColor;
        }

        this.bodyText.text = bodyText;
        this.bodyText.color = data.RegularColor;
        
    }
}
