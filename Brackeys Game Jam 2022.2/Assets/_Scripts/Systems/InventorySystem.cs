using System;
using System.Collections.Generic;
using UnityEngine;
using Padrox.Allies;
using Padrox.Gifts;
using System.Linq;
using Padrox.Database;

namespace Padrox
{
    [DefaultExecutionOrder(-1)]
    public class InventorySystem : Singleton<InventorySystem>
    {
        public int MaxSlots { get; private set; } = 60;

        public List<Ally> Inventory { get; private set; } = new List<Ally>();

        public Ally[] EquippedAllies { get; private set; } = new Ally[5];

        public Action OnAllyChangedCallback;

        [SerializeField] private string inventoryFilename;
        [SerializeField] private string equippedFilename;

        public void LoadInventorySave()
        {
            Inventory = FileHandler.ReadFromJSON<Ally>(inventoryFilename);
            List<Ally> equippedAllies = FileHandler.ReadFromJSON<Ally>(equippedFilename);
            EquippedAllies = new Ally[5];
            for (int i = 0; i < 5; i++)
            {
                if (equippedAllies.Count > i)
                {
                    EquippedAllies[i] = equippedAllies[i];
                }
            }
            Inventory.RemoveAll(x => x == null);
            OnAllyChangedCallback?.Invoke();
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
            if (EquippedAllies.Contains(ally)) return false;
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
            for (int i = 0; i < 5; i++)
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

        protected override void OnApplicationQuit()
        {
            FileHandler.SaveToJSON<Ally>(Inventory, inventoryFilename);
            FileHandler.SaveToJSON<Ally>(EquippedAllies.ToList(), equippedFilename);
        }
    }
}
