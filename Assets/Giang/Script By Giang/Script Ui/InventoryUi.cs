using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUi : MonoBehaviour
{
    // Dữ liệu chung của một vật phẩm trong túi đồ, trang bị và shop.
    [Serializable]
    public class ItemSlotData
    {
        public string itemName;
        public Sprite icon;
        public int dps = 100;
        public float healthBonus;
        public float mpBonus;
    }

    [Header("Giao diện")]
    public GameObject UiInventory;
    public GameObject UiButtonOpenUi;
    public CameraFollow cameraFollow;
    public ShopUi shopUi;

    [Header("8 ô túi đồ")]
    public Button[] invButtons = new Button[8];
    public Image[] invIcons = new Image[8];
    public List<ItemSlotData> startItems = new List<ItemSlotData>();

    [Header("4 ô trang bị")]
    public Button[] eqButtons = new Button[4];
    public Image[] eqIcons = new Image[4];
    public TMP_Text[] dpsTexts = new TMP_Text[4];
    public Slider healthSlider;
    public Slider mpSlider;
    public Button equipButton;
    public Button unequipButton;

    [Header("Màu ô đang chọn")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private ItemSlotData[] inventoryItems = new ItemSlotData[8];
    private ItemSlotData[] equippedItems = new ItemSlotData[4];
    private int selectedInv = -1;
    private int selectedEq = -1;

    // Shop chỉ đọc ô đang chọn, không tự giữ một bản sao túi đồ.
    public int SelectedInv { get { return selectedInv; } }

    // Báo cho ShopUi khi túi đồ hoặc ô đang chọn thay đổi.
    public event Action InventoryChanged;

    private void Awake()
    {
        for (int i = 0; i < inventoryItems.Length && i < startItems.Count; i++)
        {
            if (startItems[i] != null && startItems[i].icon != null)
                inventoryItems[i] = startItems[i];
        }

        for (int i = 0; i < invButtons.Length; i++)
        {
            int index = i;
            if (invButtons[i] != null)
                invButtons[i].onClick.AddListener(() => SelectInv(index));
        }

        for (int i = 0; i < eqButtons.Length; i++)
        {
            int index = i;
            if (eqButtons[i] != null)
                eqButtons[i].onClick.AddListener(() => SelectEq(index));
        }

        if (equipButton != null) equipButton.onClick.AddListener(OnEquipClick);
        if (unequipButton != null) unequipButton.onClick.AddListener(OnUnequipClick);

        RefreshUI();
        CloseInventory();
    }

    private void Update()
    {
        // Giữ chức năng hiện nút khi camera đã có nhân vật để theo dõi.
        if (UiButtonOpenUi != null)
        {
            bool showButton = cameraFollow != null && cameraFollow.target != null;
            if (UiButtonOpenUi.activeSelf != showButton)
                UiButtonOpenUi.SetActive(showButton);
        }
    }

    public void OpenInventory()
    {
        if (shopUi != null) shopUi.CloseShop();
        if (UiInventory != null) UiInventory.SetActive(true);
    }

    public void CloseInventory()
    {
        if (UiInventory != null) UiInventory.SetActive(false);
    }

    public void SelectInv(int index)
    {
        if (index < 0 || index >= inventoryItems.Length) return;
        selectedInv = index;
        selectedEq = -1;
        RefreshUI();
    }

    public void SelectEq(int index)
    {
        if (index < 0 || index >= equippedItems.Length) return;
        selectedEq = index;
        selectedInv = -1;
        RefreshUI();
    }

    public void ClearSelection()
    {
        selectedInv = -1;
        selectedEq = -1;
        RefreshUI();
    }

    public void OnEquipClick()
    {
        ItemSlotData item = GetInventoryItem(selectedInv);
        if (item == null) return;

        int slot = Array.IndexOf(equippedItems, null);
        // Nếu đã đầy 4 ô trang bị, đổi với ô đầu tiên.
        if (slot == -1) slot = 0;

        inventoryItems[selectedInv] = equippedItems[slot];
        equippedItems[slot] = item;
        selectedInv = -1;
        selectedEq = slot;
        RefreshUI();
    }

    public void OnUnequipClick()
    {
        if (selectedEq == -1 || equippedItems[selectedEq] == null) return;

        int slot = Array.IndexOf(inventoryItems, null);
        if (slot == -1) return; // Túi đồ đầy, không tháo được.

        inventoryItems[slot] = equippedItems[selectedEq];
        equippedItems[selectedEq] = null;
        selectedEq = -1;
        RefreshUI();
    }

    // Các hàm dùng chung cho shop hoặc hệ thống nhặt vật phẩm.
    public ItemSlotData GetInventoryItem(int index)
    {
        if (index < 0 || index >= inventoryItems.Length) return null;
        return inventoryItems[index];
    }

    public bool TryAddItemToInventory(ItemSlotData item)
    {
        if (item == null || item.icon == null) return false;

        int slot = Array.IndexOf(inventoryItems, null);
        if (slot == -1) return false;

        inventoryItems[slot] = item;
        RefreshUI();
        return true;
    }

    public ItemSlotData RemoveItemFromInventory(int index)
    {
        ItemSlotData item = GetInventoryItem(index);
        if (item == null) return null;

        inventoryItems[index] = null;
        if (selectedInv == index) selectedInv = -1;
        RefreshUI();
        return item;
    }

    private void RefreshUI()
    {
        for (int i = 0; i < inventoryItems.Length && i < invIcons.Length; i++)
            ShowItem(invIcons[i], inventoryItems[i]);

        float totalHp = 0f;
        float totalMp = 0f;

        for (int i = 0; i < equippedItems.Length; i++)
        {
            ItemSlotData item = equippedItems[i];
            if (i < eqIcons.Length) ShowItem(eqIcons[i], item);

            if (i < dpsTexts.Length && dpsTexts[i] != null)
                dpsTexts[i].text = item != null ? "DPS: " + item.dps : "DPS: 0";

            if (item != null)
            {
                totalHp += item.healthBonus;
                totalMp += item.mpBonus;
            }
        }

        if (healthSlider != null) healthSlider.value = Mathf.Clamp01(totalHp);
        if (mpSlider != null) mpSlider.value = Mathf.Clamp01(totalMp);

        Highlight(invButtons, selectedInv);
        Highlight(eqButtons, selectedEq);

        if (InventoryChanged != null) InventoryChanged();
    }

    private void ShowItem(Image image, ItemSlotData item)
    {
        if (image == null) return;
        image.sprite = item != null ? item.icon : null;
        image.enabled = image.sprite != null;
    }

    private void Highlight(Button[] buttons, int selectedIndex)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null && buttons[i].targetGraphic != null)
                buttons[i].targetGraphic.color = i == selectedIndex ? selectedColor : normalColor;
        }
    }
}