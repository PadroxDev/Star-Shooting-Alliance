using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Padrox.CharacterStats;
using UnityEngine.InputSystem;
using Padrox.Gifts;
using Cinemachine;
using UnityEngine.UI;

namespace Padrox
{
    public class FightManager : Singleton<FightManager>
    {
        [SerializeField] private float GravityScale = 1f;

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

            _playerStats.Init(playerHealthbar);
            InventorySystem.Instance.ActiveGiftsFromEquippedAllies(_playerGifts);
            _playerGifts.TriggerPassiveGifts();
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

        public void Win()
        {
            PlayerData.Instance.Add(300);
            DeactivatePassiveGifts();
            GameRunning = false;
        }

        public void Lost()
        {
            DeactivatePassiveGifts();
            GameRunning = false;
        }
    }
}
