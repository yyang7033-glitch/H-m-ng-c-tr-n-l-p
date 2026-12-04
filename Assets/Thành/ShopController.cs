using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopController : MonoBehaviour
{
    [Header("2 khung & nút chuyển qua lại")]
    public GameObject shopPanel;
    public GameObject characterInventoryPanel;
    public Button openShopButton;
    public Button backToCharacterButton;

    [Header("8 ô hàng & Icon trong sHOP")]
    public Button[] shopButtons = new Button[8];
    public Image[] shopIcons = new Image[8];
    public List<CharacterInventorySimple.ItemSlotData> shopItems = new List<CharacterInventorySimple.ItemSlotData>();

    [Header("Nút MUA & BAN")]
    public Button buyButton;
    public Button sellButton;

    [Header("Nối sang CharacterInventorySimple")]
    public CharacterInventorySimple characterInventory;
    public Button[] invButtons = new Button[8];
    public Image[] invIcons = new Image[8];

    [Header("Màu đánh dấu ô đang chọn")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private CharacterInventorySimple.ItemSlotData[] _shopSlots = new CharacterInventorySimple.ItemSlotData[8];
    private int _selectedShop = -1;
    private int _selectedInv = -1;

    private void Start()
    {
        for (int i = 0; i < shopButtons.Length; i++)
        {
            if (i < shopItems.Count && shopItems[i] != null && shopItems[i].icon != null)
            {
                _shopSlots[i] = shopItems[i];
            }

            int idx = i;
            if (shopButtons[i] != null)
            {
                shopButtons[i].onClick.AddListener(() => SelectShop(idx));
            }
        }

        for (int i = 0; i < invButtons.Length; i++)
        {
            int idx = i;
            if (invButtons[i] != null)
            {
                invButtons[i].onClick.AddListener(() => SelectInvForSell(idx));
            }
        }

        if (openShopButton != null) openShopButton.onClick.AddListener(OpenShop);
        if (backToCharacterButton != null) backToCharacterButton.onClick.AddListener(OpenCharacterAndInventory);
        if (buyButton != null) buyButton.onClick.AddListener(OnBuyClick);
        if (sellButton != null) sellButton.onClick.AddListener(OnSellClick);

        RefreshShopUI();
    }

    public void OpenShop()
    {
        if (shopPanel != null) shopPanel.SetActive(true);
        if (characterInventoryPanel != null) characterInventoryPanel.SetActive(false);
        RefreshShopUI();
    }

    public void OpenCharacterAndInventory()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (characterInventoryPanel != null) characterInventoryPanel.SetActive(true);
    }

    public void SelectShop(int index)
    {
        _selectedShop = index;
        _selectedInv = -1;
        RefreshHighlight();
    }

    public void SelectInvForSell(int index)
    {
        _selectedInv = index;
        _selectedShop = -1;
        RefreshHighlight();
    }

    public void OnBuyClick()
    {
        if (_selectedShop < 0 || _shopSlots[_selectedShop] == null) return;
        if (characterInventory == null) return;

        bool added = characterInventory.TryAddItemToInventory(_shopSlots[_selectedShop]);
        if (!added) return;

        _selectedShop = -1;
        RefreshShopUI();
    }

    public void OnSellClick()
    {
        if (_selectedInv < 0 || characterInventory == null) return;

        var soldItem = characterInventory.RemoveItemFromInventory(_selectedInv);
        if (soldItem == null) return;

        int emptyShop = -1;
        for (int i = 0; i < _shopSlots.Length; i++)
        {
            if (_shopSlots[i] == null)
            {
                emptyShop = i;
                break;
            }
        }

        if (emptyShop != -1)
        {
            _shopSlots[emptyShop] = soldItem;
        }

        _selectedInv = -1;
        RefreshShopUI();
    }

    private void RefreshShopUI()
    {
        for (int i = 0; i < shopIcons.Length; i++)
        {
            if (shopIcons[i] == null) continue;
            bool hasItem = _shopSlots[i] != null && _shopSlots[i].icon != null;
            shopIcons[i].sprite = hasItem ? _shopSlots[i].icon : null;
            shopIcons[i].enabled = hasItem;
        }

        RefreshHighlight();
    }

    private void RefreshHighlight()
    {
        for (int i = 0; i < shopButtons.Length; i++)
        {
            if (shopButtons[i] != null && shopButtons[i].targetGraphic != null)
            {
                shopButtons[i].targetGraphic.color = (i == _selectedShop) ? selectedColor : normalColor;
            }
        }

        for (int i = 0; i < invButtons.Length; i++)
        {
            if (invButtons[i] != null && invButtons[i].targetGraphic != null)
            {
                invButtons[i].targetGraphic.color = (i == _selectedInv) ? selectedColor : normalColor;
            }
        }
    }
}