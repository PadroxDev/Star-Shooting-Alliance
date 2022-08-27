using System.Collections.Generic;
using UnityEngine;
using Padrox.Allies;
using Padrox.CharacterStats;
using Padrox.Gifts;
using System;

namespace Padrox
{
    [DefaultExecutionOrder(-1)]
    public class InventorySystem : Singleton<InventorySystem>
    {
        public int MaxSlots { get; private set; } = 60;

        public List<Ally> Inventory { get; private set; }

        public Ally[] EquippedAllies { get; private set; }

        public Action OnAllyChangedCallback;

        protected override void Awake()
        {
            base.Awake();
            Inventory = new List<Ally>();
            EquippedAllies = new Ally[5];
        }

        public bool AddAlly(Ally ally)
        {
            if (Inventory.Count >= MaxSlots) return false;
            Inventory.Add(ally);
            OnAllyChangedCallback?.Invoke();
            return true;
        }

        public bool RemoveAlly(Ally ally)
        {
            if (Inventory.Remove(ally))
            {
                OnAllyChangedCallback?.Invoke();
                return true;
            }
            return false;
        }

        public void EquipAlly(Ally ally, int index)
        {
            EquippedAllies[index] = ally;
        }

        public bool EquipAlly(Ally ally)
        {
            for (int i = 0; i < 5; i++)
            {
                if (EquippedAllies[i] == null)
                {
                    EquipAlly(ally, i);
                    return true;
                }
            }
            return false;
        }

        public bool UnequipAlly(Ally ally)
        {
            for (int i = 0; i < 5; i++)
            {
                if (EquippedAllies[i] == ally)
                {
                    EquippedAllies[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void UnequipAlly(int index)
        {
            if (EquippedAllies[index] == null) return;
            EquippedAllies[index] = null;
        }

        public bool HasSpace()
        {
            return Inventory.Count < MaxSlots;
        }

        public bool ActiveGiftsFromEquippedAllies(GiftsHolder holder)
        {
            for (int i = 0; i < MaxSlots; i++)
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
