using Padrox.Allies;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Threading.Tasks;

namespace Padrox
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private Transform slotsParent;

        [SerializeField]
        private List<Color> _rarityColors = new List<Color>();
        public Dictionary<Rarity, Color> RarityColors { get; private set; }

        [SerializeField] private GameObject _focusPanel;
        [SerializeField] private Image _viewportIcon;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _rarityText;
        [SerializeField] private TextMeshProUGUI _descriptionText;

        [SerializeField] private Image _equipButtonIcon;
        [SerializeField] private Color _equipColor;
        [SerializeField] private Color _unequipColor;

        public InventorySlot[] _slots;

        InventorySystem _inventorySystem;

        InventorySlot focus;

        protected void Awake()
        {
            AssembleRarityColors();

            _slots = slotsParent.GetComponentsInChildren<InventorySlot>();

            _inventorySystem = InventorySystem.Instance;
            _inventorySystem.OnAllyChangedCallback += UpdateUI;
        }

        private void Start()
        {
            InventorySystem.Instance.LoadInventorySave();
            UpdateEquippedUI();
        }

        private void UpdateUI()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (i < _inventorySystem.Inventory.Count)
                {
                    _slots[i].Init(this, _inventorySystem.Inventory[i]);
                }
                else
                {
                    _slots[i].ClearSlot();
                }
            }
        }

        public void SetFocus(InventorySlot slot)
        {
            focus = slot;
            _viewportIcon.sprite = focus.ally.sprite;
            _viewportIcon.enabled = true;
            _nameText.text = focus.ally.name;
            _rarityText.text = focus.ally.rarity.ToString();
            _rarityText.color = GetRarityColor(focus.ally.rarity);
            _descriptionText.text = focus.ally.description;
            UpdateEquipButton();
            _focusPanel.SetActive(true);
        }

        public void ResetFocus()
        {
            focus = null;
            _viewportIcon.sprite = null;
            _viewportIcon.enabled = false;
            _nameText.text = "";
            _rarityText.text = "";
            _rarityText.color = Color.white;
            _descriptionText.text = "";
            _focusPanel.SetActive(false);
        }

        private void AssembleRarityColors()
        {
            RarityColors = new Dictionary<Rarity, Color>();

            RarityColors[Rarity.Common] = _rarityColors[0];
            RarityColors[Rarity.Atypical] = _rarityColors[1];
            RarityColors[Rarity.Rare] = _rarityColors[2];
            RarityColors[Rarity.Epic] = _rarityColors[3];
            RarityColors[Rarity.Legendary] = _rarityColors[4];
        }

        public Color GetRarityColor(Rarity rarity)
        {
            return RarityColors[rarity];
        }

        public void EquipFocus()
        {
            if (focus.Equipped)
            {

                focus.Equipped = !_inventorySystem.UnequipAlly(focus.ally);
                UpdateEquipButton();
                focus.UpdateTick();
                return;
            }
            focus.Equipped = _inventorySystem.EquipAlly(focus.ally);
            focus.UpdateTick();
            UpdateEquipButton();
        }

        public void ClearEquippedUI()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i].Equipped = false;
                _slots[i].UpdateTick();
            }
        }

        public void UpdateEquippedUI()
        {
            List<Ally> toEquip = _inventorySystem.EquippedAllies.ToList();

            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].ally == null) break;
                if (toEquip.Contains(_slots[i].ally))
                {
                    toEquip.Remove(_slots[i].ally);
                    _slots[i].Equipped = true;
                    _slots[i].UpdateTick();
                }
            }
        }

        void UpdateEquipButton()
        {
            if (focus == null) return;
            _equipButtonIcon.color = focus.Equipped ? _unequipColor : _equipColor;
        }

        public void RemoveFocus()
        {
            if (focus == null) return;
            if (focus.Equipped)
            {
                _inventorySystem.UnequipAlly(focus.ally);
            }
            _inventorySystem.RemoveAlly(focus.ally);
            ResetFocus();
            ClearEquippedUI();
            UpdateEquippedUI();
        }
    }
}
