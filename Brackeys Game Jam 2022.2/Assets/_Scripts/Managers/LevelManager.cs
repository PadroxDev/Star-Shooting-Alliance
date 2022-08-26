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
            _animator.SetBool("isLoading", true);

            do
            {
                
            } while (scene.progress < 0.9f);

            await Task.Delay(2000);

            _animator.SetBool("isLoading", false);
            scene.allowSceneActivation = true;

            await Task.Delay(2000);
            _loaderCanvas.SetActive(false);
        }
    }
}