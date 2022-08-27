using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class PullButton : MonoBehaviour
    {
        public ScriptableLootTable DropRates;
        public int Cost = 100;

        public void Summon()
        {
            PlayerData.Instance.Summon(DropRates, Cost);
        }
    }
}
