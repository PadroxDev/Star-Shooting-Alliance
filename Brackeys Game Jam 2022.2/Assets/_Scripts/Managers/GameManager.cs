using UnityEngine;

namespace Padrox
{
    public class GameManager : Singleton<GameManager>
    {
        /// <summary>
        /// Triggers the fight by loading the scene at the given fightIndex
        /// </summary>
        /// <param name="fightIndex"></param>
        public void TriggerFight(int fightIndex)
        {
            Debug.Log("Start the fight at index: " + fightIndex);
        }
    }
}
