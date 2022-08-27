using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Padrox.Allies;

namespace Padrox
{
    public class PlayerData : Singleton<PlayerData>
    {
        public int Gold { get; private set; } = 0;

        public Action<int> OnGoldUpdate;

        private void Start()
        {
            OnGoldUpdate?.Invoke(Gold);
        }

        public void Add(int amount)
        {
            Gold += amount;
            OnGoldUpdate?.Invoke(Gold);
        }

        public bool Buy(int price)
        {
            if (Gold >= price)
            {
                Gold -= price;
                OnGoldUpdate.Invoke(Gold);
                return true;
            }
            return false;
        }

        private void Update()
        {
            if (Keyboard.current.spaceKey.isPressed)
            {
                Add(Mathf.RoundToInt(1000 * Time.deltaTime));
            }
        }

        public void Summon(ScriptableLootTable dropRates, int price)
        {
            if (!InventorySystem.Instance.HasSpace() || !Buy(price)) return;
            Rarity rarity = dropRates.Roll().lootObject;
            Ally ally = ResourceSystem.Instance.GetRandomAllyFromRarity(rarity);
            InventorySystem.Instance.AddAlly(ally);
        }
    }
}
