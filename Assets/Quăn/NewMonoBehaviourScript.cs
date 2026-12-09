using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterInventoryUI : MonoBehaviour
{
    [Serializable]
    public class ItemData
    {
        public string itemId;
        public string itemName;
        public Sprite icon;
        public float dpsBonus;
    }

    [Serializable]
    public class EquipmentSlotUI
    {
        public Button slotButton;
        public Image iconImage;
        public TMP_Text dpsText;
        [HideInInspector] public ItemData equippedItem;
    }

    [Header("Character Info")]
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Slider hpSlider;      // Thanh đỏ
    [SerializeField] private Slider manaSlider;    // Thanh xanh dương
    [SerializeField] private Slider energySlider;  // Thanh vàng

    [Header("Equipped Slots (4 ô bên trái dưới)")]
    [SerializeField] private List<EquipmentSlotUI> equipSlots = new List<EquipmentSlotUI>();

    [Header("Inventory Grid (8 ô bên phải)")]
    [SerializeField] private List<Button> inventorySlotButtons = new List<Button>();
    [SerializeField] private List<Image> inventorySlotIcons = new List<Image>();

    [Header("Action Buttons")]
    [SerializeField] private Button equipButton;
    [SerializeField] private Button unequipButton;

    private readonly List<ItemData> inventoryItems = new List<ItemData>();
    private int selectedInventoryIndex = -1;
    private int selectedEquipIndex = -1;

    private void Start()
    {
        if (characterNameText != null)
            characterNameText.text = "HERO MAGIC";

        if (equipButton != null)
            equipButton.onClick.AddListener(EquipSelectedItem);

        if (unequipButton != null)
            unequipButton.onClick.AddListener(UnequipSelectedItem);

        for (int i = 0; i < inventorySlotButtons.Count; i++)
        {
            int index = i;
            if (inventorySlotButtons[i] != null)
                inventorySlotButtons[i].onClick.AddListener(() => SelectInventorySlot(index));
        }

        for (int i = 0; i < equipSlots.Count; i++)
        {
            int index = i;
            if (equipSlots[i].slotButton != null)
                equipSlots[i].slotButton.onClick.AddListener(() => SelectEquipSlot(index));
        }

        SetStats(0.7f, 0.6f, 0.5f);
        RefreshAllUI();
    }

    public void SetStats(float hp01, float mana01, float energy01)
    {
        if (hpSlider != null) hpSlider.value = Mathf.Clamp01(hp01);
        if (manaSlider != null) manaSlider.value = Mathf.Clamp01(mana01);
        if (energySlider != null) energySlider.value = Mathf.Clamp01(energy01);
    }

    public void SetInventory(List<ItemData> items)
    {
        inventoryItems.Clear();
        if (items != null)
            inventoryItems.AddRange(items);

        selectedInventoryIndex = -1;
        RefreshInventoryUI();
    }

    private void SelectInventorySlot(int index)
    {
        selectedInventoryIndex = index;
        selectedEquipIndex = -1;
    }

    private void SelectEquipSlot(int index)
    {
        selectedEquipIndex = index;
        selectedInventoryIndex = -1;
    }

    private void EquipSelectedItem()
    {
        if (selectedInventoryIndex < 0 || selectedInventoryIndex >= inventoryItems.Count) return;

        int targetEquipIdx = selectedEquipIndex >= 0 ? selectedEquipIndex : FindEmptyEquipSlot();
        if (targetEquipIdx < 0 || targetEquipIdx >= equipSlots.Count) return;

        ItemData itemToEquip = inventoryItems[selectedInventoryIndex];
        ItemData previousEquipped = equipSlots[targetEquipIdx].equippedItem;

        equipSlots[targetEquipIdx].equippedItem = itemToEquip;
        inventoryItems.RemoveAt(selectedInventoryIndex);

        if (previousEquipped != null)
            inventoryItems.Add(previousEquipped);

        selectedInventoryIndex = -1;
        RefreshAllUI();
    }

    private void UnequipSelectedItem()
    {
        if (selectedEquipIndex < 0 || selectedEquipIndex >= equipSlots.Count) return;

        ItemData itemToUnequip = equipSlots[selectedEquipIndex].equippedItem;
        if (itemToUnequip == null) return;
        if (inventoryItems.Count >= inventorySlotButtons.Count) return;

        equipSlots[selectedEquipIndex].equippedItem = null;
        inventoryItems.Add(itemToUnequip);

        selectedEquipIndex = -1;
        RefreshAllUI();
    }

    private int FindEmptyEquipSlot()
    {
        for (int i = 0; i < equipSlots.Count; i++)
        {
            if (equipSlots[i].equippedItem == null)
                return i;
        }
        return 0;
    }

    private void RefreshAllUI()
    {
        RefreshInventoryUI();
        RefreshEquipUI();
    }

    private void RefreshInventoryUI()
    {
        for (int i = 0; i < inventorySlotIcons.Count; i++)
        {
            bool hasItem = i < inventoryItems.Count && inventoryItems[i] != null;
            if (inventorySlotIcons[i] != null)
            {
                inventorySlotIcons[i].enabled = hasItem;
                if (hasItem)
                    inventorySlotIcons[i].sprite = inventoryItems[i].icon;
            }
        }
    }

    private void RefreshEquipUI()
    {
        for (int i = 0; i < equipSlots.Count; i++)
        {
            ItemData item = equipSlots[i].equippedItem;
            bool hasItem = item != null;

            if (equipSlots[i].iconImage != null)
            {
                equipSlots[i].iconImage.enabled = hasItem;
                if (hasItem) equipSlots[i].iconImage.sprite = item.icon;
            }

            if (equipSlots[i].dpsText != null)
            {
                float dpsValue = hasItem ? item.dpsBonus : 100f;
                equipSlots[i].dpsText.text = $"DPS: {dpsValue:0}";
            }
        }
    }
}