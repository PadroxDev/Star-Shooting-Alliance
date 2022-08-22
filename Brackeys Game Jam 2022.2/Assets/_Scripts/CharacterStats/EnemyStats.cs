using System.Collections;
using UnityEngine;

namespace Padrox.CharacterStats
{
    public class EnemyStats : CharStats
    {
        public override void Die()
        {
            Debug.Log("The player won!");
        }
    }
}