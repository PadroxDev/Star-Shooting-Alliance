using UnityEngine;
using Padrox.Gifts;

namespace Padrox.Allies
{
    public enum Rarity
    {
        Common,
        Atypical,
        Rare,
        Epic,
        Legendary,
    }

    [CreateAssetMenu(fileName = "New Ally", menuName = "Allies/Default")]
    public class Ally : ScriptableObject
    {
        public new string name;
        public string description;
        public Gift activeGift;
        public PassiveGift[] passiveGifts = new PassiveGift[2];
        public Sprite sprite;
        public Rarity rarity;
    }
}