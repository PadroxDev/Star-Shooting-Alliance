using UnityEngine;

namespace Padrox.Gifts
{
    public class Gift : ScriptableObject
    {
        public new string name;
        public float cooldownTime;
        public float activeTime;

        public virtual void Activate(GameObject parent) { }
        public virtual void BeginCooldown(GameObject parent) { }
    }
}
