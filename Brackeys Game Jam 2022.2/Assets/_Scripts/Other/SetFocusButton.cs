using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public class SetFocusButton : MonoBehaviour
    {
        [SerializeField] private InventoryUI _inventoryUI;

        public void SetFocus(InventorySlot slot)
        {
            _inventoryUI.SetFocus(slot);
        }
    }
}
