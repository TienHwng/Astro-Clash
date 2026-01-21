using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(TitleAttribute))]
public class TitleDrawer : DecoratorDrawer
{
    private const float TopSpacing = 10f;
    private const float TitleHeight = 20f;
    private const float LineHeight = 1f;
    private const float BottomSpacing = 6f;

    public override void OnGUI(Rect position)
    {
        TitleAttribute titleAttr = (TitleAttribute)attribute;

        float y = position.y + TopSpacing;

        // Title text
        Rect titleRect = new Rect(position.x, y, position.width, TitleHeight);
        EditorGUI.LabelField(titleRect, titleAttr.title, EditorStyles.boldLabel);

        // Line
        Rect lineRect = new Rect(
            position.x,
            y + TitleHeight + 2,
            position.width,
            LineHeight
        );
        EditorGUI.DrawRect(lineRect, new Color(0.4f, 0.4f, 0.4f, 1f));
    }

    public override float GetHeight()
    {
        return TopSpacing + TitleHeight + LineHeight + BottomSpacing;
    }
}
