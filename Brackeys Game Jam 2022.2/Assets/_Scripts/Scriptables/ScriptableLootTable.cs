using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Padrox.Allies;

namespace Padrox
{
    [CreateAssetMenu(fileName = "New LootTable", menuName = "LootTable")]
    public class ScriptableLootTable : ScriptableObject
    {
        [Tooltip("This is the list that contains all possible loots with their weight")]
        public List<LootObject> lootObjects;

        [HideInInspector] public int totalWeight;

        public void UpdateTotalWeight()
        {
            if (lootObjects != null && lootObjects.Count > 0)
                totalWeight = lootObjects.Sum(lootObject => lootObject.weight);
        }

        public LootObject Roll()
        {
            int randomNumber = Random.Range(0, totalWeight)+1; // Between 0 - (totalWeight - 1) + 1

            foreach(var lootObject in lootObjects)
            {
                int weight = lootObject.weight;

                if (randomNumber <= weight)
                {
                    return lootObject; // Award
                }
                randomNumber -= weight;
            }
            return lootObjects[0];
        }

        public LootObject[] MultiRolls(int rolls)
        {
            LootObject[] loots = new LootObject[rolls];

            for (int i = 0; i < rolls; i++)
            {
                loots[i] = Roll();
            }

            return loots;
        }
    }

    [System.Serializable]
    public struct LootObject
    {
        public Rarity lootObject;
        public int weight;
    }
}