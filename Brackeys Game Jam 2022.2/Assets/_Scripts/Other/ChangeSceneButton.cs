using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Padrox
{
    public class ChangeSceneButton : MonoBehaviour
    {
        public void ChangeScene(string sceneName)
        {
            LevelManager.Instance.LoadScene(sceneName);
        }
    }
}