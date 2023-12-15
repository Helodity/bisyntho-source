using UnityEditor;
using UnityEditor.UI;

[CustomEditor(typeof(MultiTintButton), true)]
public class MultiTintButtonEditor : ButtonEditor
{
    SerializedProperty m_tintObjects;

    protected override void OnEnable() {
        base.OnEnable();
        m_tintObjects = serializedObject.FindProperty("ExtraTints");
    }

    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        EditorGUILayout.Space();

        serializedObject.Update();
        EditorGUILayout.PropertyField(m_tintObjects);
        serializedObject.ApplyModifiedProperties();
    }
}
