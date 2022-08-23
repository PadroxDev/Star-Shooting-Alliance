using UnityEngine;

namespace Padrox.Gifts
{
    public class PassiveGift : ScriptableObject
    {
        public new string name;

        public virtual void Activate(GameObject parent) { }
    }
}
