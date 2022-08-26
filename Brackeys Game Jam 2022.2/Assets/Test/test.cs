using Padrox.Allies;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class test : MonoBehaviour
    {
        public ScriptableLootTable LootTable;

        private void Start()
        {
            Rarity rarity = LootTable.Roll().lootObject;
            Ally ally = ResourceSystem.Instance.GetRandomAllyFromRarity(rarity);
        }
    }
}
