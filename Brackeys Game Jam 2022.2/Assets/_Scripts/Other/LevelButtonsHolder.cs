using UnityEngine;

namespace Padrox
{
    public class LevelButtonsHolder : MonoBehaviour
    {
        private void Start()
        {
            LevelManager.Instance.LockButtons();
        }
    }
}
