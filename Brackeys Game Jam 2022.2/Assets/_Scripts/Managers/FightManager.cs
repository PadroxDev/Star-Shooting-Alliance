using System.Threading.Tasks;
using UnityEngine;
using Padrox.CharacterStats;
using UnityEngine.InputSystem;
using Padrox.Gifts;
using Cinemachine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace Padrox
{
    public class FightManager : Singleton<FightManager>
    {
        [SerializeField] private float GravityScale = 1f;
        [SerializeField] private int CompletionReward = 25;

        [SerializeField] private TextMeshProUGUI _resultText;
        [SerializeField] private Color wonColor;
        [SerializeField] private Color lostColor;

        [Header("Player & Enemy Prefabs"), SerializeField]
        private PlayerStats _playerPrefab;
        [SerializeField]
        private EnemyStats _enemyPrefab;

        [SerializeField]
        private Image _enemyHealthbarIcon;

        [SerializeField]
        private CinemachineVirtualCamera _virtualCamera;

        private PlayerStats _playerStats;
        private Rigidbody2D _playerRb;
        private BrainComponent _playerBrain;
        private GiftsHolder _playerGifts;
        private EnemyStats _enemyStats;
        private EnemyAI _enemyAI;

        public bool GameRunning { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            GameRunning = true;

            var playerSpawn = GameObject.FindGameObjectWithTag("PlayerSpawn");
            if (playerSpawn == null) Debug.LogError("No player spawn found");
            var enemySpawn = GameObject.FindGameObjectWithTag("EnemySpawn");
            if (enemySpawn == null) Debug.LogError("No enemy spawn found");

            var playerSpawned = Instantiate(_playerPrefab, playerSpawn.transform.position, Quaternion.identity, transform);
            var enemySpawned = Instantiate(_enemyPrefab, enemySpawn.transform.position, Quaternion.identity, transform);

            HealthBar playerHealthbar = GameObject.Find("PlayerHealthbar").GetComponent<HealthBar>();
            HealthBar enemyHealthbar = GameObject.Find("EnemyHealthbar").GetComponent<HealthBar>();

            _virtualCamera.Follow = playerSpawned.transform;

            _playerStats = playerSpawned.GetComponent<PlayerStats>();
            _playerRb = playerSpawned.GetComponent<Rigidbody2D>();
            _playerBrain = playerSpawned.GetComponent<BrainComponent>();
            _playerGifts = playerSpawned.GetComponent<GiftsHolder>();

            
            InventorySystem.Instance.ActiveGiftsFromEquippedAllies(_playerGifts);
            _playerGifts.TriggerPassiveGifts();
            _playerStats.Init(playerHealthbar);
            _playerBrain.SetEnemy(enemySpawned.transform);
            _playerRb.gravityScale = GravityScale * (1 - Mathf.Clamp01(_playerStats.GravityResistance.Value));

            _enemyStats = enemySpawned.GetComponent<EnemyStats>();
            _enemyAI = enemySpawned.GetComponent<EnemyAI>();

            _enemyStats.Init(enemyHealthbar);
            _enemyAI.SetTarget(playerSpawned.transform);

            _enemyHealthbarIcon.sprite = enemySpawned.GetComponent<SpriteRenderer>().sprite;
        }

        private void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            {
                _playerRb.AddForce(Vector2.down * 30, ForceMode2D.Impulse);
            }
        }

        private void DeactivatePassiveGifts()
        {
            _playerGifts.DeactivatePassiveGifts();
        }

        private void ShowResultText(string text)
        {
            _resultText.enabled = true;
            _resultText.text = text;
            _resultText.color = text == "You won!" ? wonColor : lostColor;
            
        }

        public async void Win()
        {
            int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;
            bool firstCompletion = PlayerPrefs.GetInt("LevelReached", 0) < nextLevelIndex; // Is it the first time completed?
            if (firstCompletion)
            {
                CompletionReward = Mathf.RoundToInt(CompletionReward * 1.5f); // More money if it is the first time completed
                PlayerPrefs.SetInt("LevelReached", nextLevelIndex); // Enable the next level
            }
            PlayerData.Instance.Add(CompletionReward); // Give money
            DeactivatePassiveGifts();
            GameRunning = false;
            ShowResultText("You won!");
            await Task.Delay(5000);
            LevelManager.Instance.LoadScene("Menu");
        }

        public async void Lost()
        {
            DeactivatePassiveGifts();
            GameRunning = false;
            ShowResultText("You lost!");
            await Task.Delay(5000);
            LevelManager.Instance.LoadScene("Menu"); // Go back to the menu
        }
    }
}
