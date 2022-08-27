using UnityEngine;
using UnityEditor;

namespace Padrox
{
    public class Developer
    {
        [MenuItem("Developer/Clear Saves")]
        public static void ClearSaves()
        {
            PlayerPrefs.DeleteAll();

            Debug.Log("All saves have been cleared");
        }
    }
}
