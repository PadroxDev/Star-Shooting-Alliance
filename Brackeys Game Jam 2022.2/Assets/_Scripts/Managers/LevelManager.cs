using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Padrox
{
    public class LevelManager : Singleton<LevelManager>
    {
        [SerializeField] private GameObject _loaderCanvas;
        [SerializeField] private Animator _animator;

        public async void LoadScene(string sceneName)
        {
            var scene = SceneManager.LoadSceneAsync(sceneName);
            scene.allowSceneActivation = false;

            _loaderCanvas.SetActive(true);

            _animator.SetTrigger("Enter");

            do
            {
                
            } while (scene.progress < 0.9f);

            await Task.Delay(10000);
            _animator.SetTrigger("Exit");

            await Task.Delay(1600);

            scene.allowSceneActivation = true;
            _loaderCanvas.SetActive(false);
        }
    }
}