using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Padrox.Allies;
using Padrox.CharacterStats;

namespace Padrox
{
    /// <summary>
    /// One repository for all scriptable objects. Create your query methods here to keep your business logic clean.
    /// I make this a MonoBehaviour as sometimes I add some debug/development references in the editor.
    /// If you don't feel free to make this a standard class
    /// </summary>
    public class ResourceSystem : Singleton<ResourceSystem>
    {
        public List<Ally> Allies { get; private set; }
        private Dictionary<Rarity, List<Ally>> _alliesPerRarity;

        protected override void Awake()
        {
            base.Awake();
            AssembleResources();
        }

        private void AssembleResources()
        {
            Allies = Resources.LoadAll<Ally>("Allies").ToList();
            _alliesPerRarity = Allies.GroupBy(a => a.rarity).ToDictionary(x => x.Key, x => x.ToList());
        }

        public Ally GetRandomAllyFromRarity(Rarity rarity) => _alliesPerRarity[rarity][Random.Range(0, _alliesPerRarity[rarity].Count)];
        public Ally GetRandomAlly() => Allies[Random.Range(0, Allies.Count)];
    }
}
