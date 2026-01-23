using UnityEngine;

public class TitleAttribute : PropertyAttribute
{
    public string title;

    public TitleAttribute(string title)
    {
        this.title = title;
    }
}
