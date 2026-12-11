using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopUi : MonoBehaviour
{
    [Header("Giao diện và túi đồ")]
    public GameObject UiShop;
    public InventoryUi inventoryUi;

    [Header("8 ô hàng trong shop")]
    public Button[] shopButtons = new Button[8];
    public Image[] shopIcons = new Image[8];
    public List<InventoryUi.ItemSlotData> shopItems = new List<InventoryUi.ItemSlotData>();

    [Header("8 ô túi đồ hiển thị trong shop (nếu có)")]
    public Button[] invButtons = new Button[8];
    public Image[] invIcons = new Image[8];

    [Header("Nút mua và bán")]
    public Button buyButton;
    public Button sellButton;

    [Header("Màu ô đang chọn")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private InventoryUi.ItemSlotData[] shopSlots = new InventoryUi.ItemSlotData[8];
    private int selectedShop = -1;

    private void Awake()
    {
        for (int i = 0; i < shopSlots.Length && i < shopItems.Count; i++)
        {
            if (shopItems[i] != null && shopItems[i].icon != null)
                shopSlots[i] = shopItems[i];
        }

        for (int i = 0; i < shopButtons.Length; i++)
        {
            int index = i;
            if (shopButtons[i] != null)
                shopButtons[i].onClick.AddListener(() => SelectShop(index));
        }

        for (int i = 0; i < invButtons.Length; i++)
        {
            int index = i;
            // Nếu dùng chung nút với InventoryUi thì không gắn sự kiện lần nữa.
            if (invButtons[i] != null && !IsSharedButton(invButtons[i]))
                invButtons[i].onClick.AddListener(() => SelectInvForSell(index));
        }

        if (buyButton != null) buyButton.onClick.AddListener(OnBuyClick);
        if (sellButton != null) sellButton.onClick.AddListener(OnSellClick);

        CloseShop();
    }

    private void Start()
    {
        if (inventoryUi != null)
            inventoryUi.InventoryChanged += OnInventoryChanged;

        RefreshUI();
    }

    private void OnDestroy()
    {
        if (inventoryUi != null)
            inventoryUi.InventoryChanged -= OnInventoryChanged;
    }

    public void OpenShop()
    {
        selectedShop = -1;
        if (inventoryUi != null)
        {
            inventoryUi.CloseInventory();
            inventoryUi.ClearSelection();
        }

        if (UiShop != null) UiShop.SetActive(true);
        RefreshUI();
    }

    public void CloseShop()
    {
        if (UiShop != null) UiShop.SetActive(false);
    }

    public void OpenCharacterAndInventory()
    {
        CloseShop();
        if (inventoryUi != null) inventoryUi.OpenInventory();
    }

    public void SelectShop(int index)
    {
        if (index < 0 || index >= shopSlots.Length) return;
        if (inventoryUi != null) inventoryUi.ClearSelection();
        selectedShop = index;
        RefreshUI();
    }

    public void SelectInvForSell(int index)
    {
        if (inventoryUi != null) inventoryUi.SelectInv(index);
    }

    public void OnBuyClick()
    {
        if (inventoryUi == null || selectedShop == -1) return;

        InventoryUi.ItemSlotData item = shopSlots[selectedShop];
        if (!inventoryUi.TryAddItemToInventory(item)) return;

        // Shop vẫn giữ mặt hàng: có thể mua nhiều lần như script cũ.
        selectedShop = -1;
        RefreshUI();
    }

    public void OnSellClick()
    {
        if (inventoryUi == null) return;

        InventoryUi.ItemSlotData item = inventoryUi.RemoveItemFromInventory(inventoryUi.SelectedInv);
        if (item == null) return;

        int slot = Array.IndexOf(shopSlots, null);
        // Giữ hành vi cũ: nếu shop đầy, vật phẩm bán sẽ không hiện lại trong shop.
        if (slot != -1) shopSlots[slot] = item;

        selectedShop = -1;
        RefreshUI();
    }

    private void OnInventoryChanged()
    {
        // Chọn một ô túi đồ thì bỏ chọn mặt hàng trong shop.
        if (inventoryUi.SelectedInv != -1) selectedShop = -1;
        RefreshUI();
    }

    private void RefreshUI()
    {
        for (int i = 0; i < shopSlots.Length && i < shopIcons.Length; i++)
            ShowItem(shopIcons[i], shopSlots[i]);

        int selectedInv = -1;
        if (inventoryUi != null)
        {
            selectedInv = inventoryUi.SelectedInv;
            for (int i = 0; i < invIcons.Length; i++)
                ShowItem(invIcons[i], inventoryUi.GetInventoryItem(i));
        }

        for (int i = 0; i < shopButtons.Length; i++)
            Highlight(shopButtons[i], i == selectedShop);

        for (int i = 0; i < invButtons.Length; i++)
        {
            // Màu của nút dùng chung do InventoryUi quản lý.
            if (!IsSharedButton(invButtons[i]))
                Highlight(invButtons[i], i == selectedInv);
        }
    }

    private bool IsSharedButton(Button button)
    {
        return button != null && inventoryUi != null &&
               Array.IndexOf(inventoryUi.invButtons, button) != -1;
    }

    private void ShowItem(Image image, InventoryUi.ItemSlotData item)
    {
        if (image == null) return;
        image.sprite = item != null ? item.icon : null;
        image.enabled = image.sprite != null;
    }

    private void Highlight(Button button, bool selected)
    {
        if (button != null && button.targetGraphic != null)
            button.targetGraphic.color = selected ? selectedColor : normalColor;
    }
}
