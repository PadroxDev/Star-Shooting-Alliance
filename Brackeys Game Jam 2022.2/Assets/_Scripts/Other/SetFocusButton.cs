using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class SetFocusButton : MonoBehaviour
    {
        public void SetFocus(InventorySlot slot)
        {
            InventoryUI.Instance.SetFocus(slot);
        }
    }
}
