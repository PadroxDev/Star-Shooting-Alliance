using UnityEditor;

namespace Padrox
{
    [CustomEditor(typeof(ScriptableLootTable))]
    public class LootTableEditor : Editor
    {
        ScriptableLootTable lootTable;

        public void OnEnable()
        {
            lootTable = target as ScriptableLootTable;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            serializedObject.Update();
            lootTable.UpdateTotalWeight();
            if (lootTable.totalWeight % 10 != 0)
            {
                EditorGUILayout.HelpBox("It easier to have a total weight multiplier of 10", MessageType.Warning);
                EditorGUILayout.Space();
            }
            EditorGUILayout.LabelField("Total Weight : " + lootTable.totalWeight.ToString(), EditorStyles.boldLabel);
            serializedObject.ApplyModifiedProperties();
        }
    }
}