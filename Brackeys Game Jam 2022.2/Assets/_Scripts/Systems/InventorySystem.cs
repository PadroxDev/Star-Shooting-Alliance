using System.Collections.Generic;
using UnityEngine;
using Padrox.Allies;
using Padrox.CharacterStats;
using Padrox.Gifts;

namespace Padrox
{
    [DefaultExecutionOrder(-1)]
    public class InventorySystem : Singleton<InventorySystem>
    {
        [SerializeField]
        private int _maxSlots = 5;

        public List<Ally> Inventory { get; private set; }

        public Ally[] EquippedAllies { get; private set; }

        public Ally Roberto;

        protected override void Awake()
        {
            base.Awake();
            Inventory = new List<Ally>();
            EquippedAllies = new Ally[_maxSlots];

            AddAlly(Roberto);
            EquipAlly(Roberto, 0);
        }

        private void AddAlly(Ally ally)
        {
            Inventory.Add(ally);
        }

        private void RemoveAlly(Ally ally)
        {
            Inventory.Remove(ally);
        }

        private void EquipAlly(Ally ally, int index)
        {
            EquippedAllies[index] = ally;
        }

        private void UnequipAlly(int index)
        {
            EquippedAllies[index] = null;
        }

        public bool ActiveGiftsFromEquippedAllies(GiftsHolder holder)
        {
            for (int i = 0; i < _maxSlots; i++)
            {
                Ally ally = EquippedAllies[i];
                if (ally != null)
                {
                    holder.AddActiveGift(ally.activeGift, i);
                    foreach (PassiveGift passiveGift in ally.passiveGifts)
                    {
                        holder.AddPassiveGift(passiveGift);
                    }
                }
            }
            return true;
        }
    }
}
