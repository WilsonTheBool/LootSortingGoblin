using UnityEngine;
using TMPro;
using Assets.Scripts.UI;


public class InfoTextObject : MonoBehaviour
{
    
    public InfoTextShareData data;



    
    private GameObject currentSection;

    private int textFieldCount=0;
    private int sectionsCount=0;

    

    public virtual void Clear()
    {
        textFieldCount = 0;
        sectionsCount = 0;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            if(!transform.GetChild(i).CompareTag("IgnoreLayout"))
                Destroy(transform.GetChild(i).gameObject);
        }

        currentSection = null;
    }

    public bool IsEmpty()
    {
        return currentSection == null;
    }

    public void AddIconAndName(Sprite icon, string displayName)
    {
        if (currentSection == null) AddSection();

        Instantiate(data.IconAndName_prefab, currentSection.transform).SetUp(icon, displayName) ;
    }

    public void AddSection()
    {

        currentSection = Instantiate(data.emptySection_prefab, gameObject.transform);

        currentSection.name = "InfoSection_" + sectionsCount++;
        
    }

    public void Editor_AddTextField(string message, TextAlignmentOptions alignmentOptions = TextAlignmentOptions.TopLeft)
    {
        if (currentSection == null)
        {
            AddSection();
        }

        var text = Instantiate(data.regularText_prefab, currentSection.transform);

        text.name = "InfoTextField_" + textFieldCount++;

        if(message.Length > 0)
            text.text = message;

        text.alignment = alignmentOptions;
    }

    public void AddTextField(string textString, TextAlignmentOptions alignmentOptions = TextAlignmentOptions.TopLeft, bool isSmall = false)
    {
        if (currentSection == null)
        {
            AddSection();
        }

        TMP_Text text;

        if(!isSmall)
            text = Instantiate(data.regularText_prefab, currentSection.transform);
        else
            text = Instantiate(data.smallText_prefab, currentSection.transform);

        text.name = "InfoTextField_" + textFieldCount++;
        text.text = textString;

        text.alignment = alignmentOptions;
    }

    public void AddLineBreaker()
    {
        if (currentSection == null)
        {
            AddSection();
        }

        var line = Instantiate(data.LineBreaker_prefab, currentSection.transform);

        line.name = "InfoTextField_" + textFieldCount++;
    }

    public void AddLineBreaker(bool isSmall)
    {
        if (currentSection == null)
        {
            AddSection();
        }

        if (isSmall)
        {
            var line = Instantiate(data.LineBreaker_prefab, currentSection.transform);

            line.name = "InfoTextField_" + textFieldCount++;
        }
        else
        {
            var line = Instantiate(data.LineBreaker_Large_prefab, currentSection.transform);

            line.name = "InfoTextField_" + textFieldCount++;
        }

    }
}
