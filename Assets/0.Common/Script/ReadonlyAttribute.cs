using UnityEditor;
using UnityEngine;

/// <summary>
/// Attribute이름을 Readonly로 지정한다 뒤에 Attribute를 생략해도 무관함
/// </summary>
public class ReadonlyAttribute : PropertyAttribute
{
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(ReadonlyAttribute))]
public class ReadOnlyDraw:PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, label, true);
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        bool PreviousGUIState = GUI.enabled;
        GUI.enabled = false;

        EditorGUI.PropertyField(position, property, label, true);

        GUI.enabled = PreviousGUIState;
    }
}
#endif
