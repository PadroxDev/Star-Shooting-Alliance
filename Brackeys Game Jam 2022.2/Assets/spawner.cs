using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using UnityEngine;

namespace Padrox
{
    [ExecuteInEditMode]
    public class spawner : MonoBehaviour
    {
        public GameObject toSpawn;

        private void Start()
        {
            for (int i = 1; i < 61; i++)
            {
                Instantiate(toSpawn, transform).name = "InventorySlot " + i;
            }
        }
    }
}
