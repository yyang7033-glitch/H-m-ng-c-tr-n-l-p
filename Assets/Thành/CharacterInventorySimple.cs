using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterInventorySimple : MonoBehaviour
{
    [System.Serializable]
    public class ItemSlotData
    {
        public string itemName;
        public Sprite icon;
        public int dps = 100;
        public float healthBonus = 0f;
        public float mpBonus = 0f;
    }

    [Header("8 ô trong INVENTORY > ... > Content")]
    public Button[] invButtons = new Button[8];
    public Image[] invIcons = new Image[8];
    public List<ItemSlotData> startItems = new List<ItemSlotData>();

    [Header("4 ô trong CHARACTER INFO > DUOI > EQUIDE")]
    public Button[] eqButtons = new Button[4];
    public Image[] eqIcons = new Image[4];

    [Header("4 dòng Text (TMP) trong DUOI > STATS")]
    public TMP_Text[] dpsTexts = new TMP_Text[4];

    [Header("Thanh chỉ số trong TREN > STATS CHARACTER (tùy chọn)")]
    public Slider healthSlider;
    public Slider mpSlider;

    [Header("Nút bấm EQUIP & UNEQUIP")]
    public Button equipButton;
    public Button unequipButton;

    [Header("Màu đánh dấu ô đang chọn")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private ItemSlotData[] _invData = new ItemSlotData[8];
    private ItemSlotData[] _eqData = new ItemSlotData[4];
    private int _selectedInv = -1;
    private int _selectedEq = -1;

    private void Start()

    {

        // Nạp đồ ban đầu vào các ô túi đồ
        for (int i = 0; i < invButtons.Length; i++)
        {
            if (i < startItems.Count && startItems[i] != null && startItems[i].icon != null)
            {
                _invData[i] = startItems[i];
            }

            int index = i;
            if (invButtons[i] != null)
            {
                invButtons[i].onClick.AddListener(() => SelectInv(index));
            }
        }

        // Gắn sự kiện click cho 4 ô trang bị
        for (int i = 0; i < eqButtons.Length; i++)
        {
            int index = i;
            if (eqButtons[i] != null)
            {
                eqButtons[i].onClick.AddListener(() => SelectEq(index));
            }
        }

        if (equipButton != null) equipButton.onClick.AddListener(OnEquipClick);
        if (unequipButton != null) unequipButton.onClick.AddListener(OnUnequipClick);

        UpdateView();
    }

    public void SelectInv(int index)
    {
        _selectedInv = index;
        _selectedEq = -1;
        UpdateHighlight();
    }

    public void SelectEq(int index)
    {
        _selectedEq = index;
        _selectedInv = -1;
        UpdateHighlight();
    }

    public void OnEquipClick()
    {
        if (_selectedInv < 0 || _invData[_selectedInv] == null) return;

        int targetSlot = -1;
        for (int i = 0; i < _eqData.Length; i++)
        {
            if (_eqData[i] == null)
            {
                targetSlot = i;
                break;
            }
        }

        // Nếu 4 ô trang bị đã đầy thì đổi với ô trang bị đầu tiên
        if (targetSlot == -1)
        {
            targetSlot = 0;
            ItemSlotData oldItem = _eqData[targetSlot];
            _eqData[targetSlot] = _invData[_selectedInv];
            _invData[_selectedInv] = oldItem;
        }
        else
        {
            _eqData[targetSlot] = _invData[_selectedInv];
            _invData[_selectedInv] = null;
        }

        _selectedInv = -1;
        _selectedEq = targetSlot;
        UpdateView();
    }

    public void OnUnequipClick()
    {
        if (_selectedEq < 0 || _eqData[_selectedEq] == null) return;

        int emptyInv = -1;
        for (int i = 0; i < _invData.Length; i++)
        {
            if (_invData[i] == null)
            {
                emptyInv = i;
                break;
            }
        }

        if (emptyInv == -1) return; // Túi đồ đầy thì không tháo

        _invData[emptyInv] = _eqData[_selectedEq];
        _eqData[_selectedEq] = null;
        _selectedEq = -1;
        UpdateView();
    }

    private void UpdateView()
    {
        float totalHp = 0f;
        float totalMp = 0f;

        for (int i = 0; i < invIcons.Length; i++)
        {
            if (invIcons[i] == null) continue;
            bool hasItem = _invData[i] != null && _invData[i].icon != null;
            invIcons[i].sprite = hasItem ? _invData[i].icon : null;
            invIcons[i].enabled = hasItem;
        }

        for (int i = 0; i < eqIcons.Length; i++)
        {
            ItemSlotData item = _eqData[i];
            bool hasItem = item != null && item.icon != null;

            if (eqIcons[i] != null)
            {
                eqIcons[i].sprite = hasItem ? item.icon : null;
                eqIcons[i].enabled = hasItem;
            }

            if (i < dpsTexts.Length && dpsTexts[i] != null)
            {
                dpsTexts[i].text = hasItem ? $"DPS: {item.dps}" : "DPS: 0";
            }

            if (hasItem)
            {
                totalHp += item.healthBonus;
                totalMp += item.mpBonus;
            }
        }

        if (healthSlider != null) healthSlider.value = Mathf.Clamp01(totalHp);
        if (mpSlider != null) mpSlider.value = Mathf.Clamp01(totalMp);

        UpdateHighlight();
    }

    private void UpdateHighlight()
    {
        for (int i = 0; i < invButtons.Length; i++)
        {
            if (invButtons[i] != null && invButtons[i].targetGraphic != null)
            {
                invButtons[i].targetGraphic.color = (i == _selectedInv) ? selectedColor : normalColor;
            }
        }

        for (int i = 0; i < eqButtons.Length; i++)
        {
            if (eqButtons[i] != null && eqButtons[i].targetGraphic != null)
            {
                eqButtons[i].targetGraphic.color = (i == _selectedEq) ? selectedColor : normalColor;
            }
        }
    }
    public bool TryAddItemToInventory(ItemSlotData item)
    {
        if (item == null) return false;

        for (int i = 0; i < _invData.Length; i++)
        {
            if (_invData[i] == null)
            {
                _invData[i] = item;
                UpdateView();
                return true;
            }
        }

        return false;
    }

    public ItemSlotData RemoveItemFromInventory(int index)
    {
        if (index < 0 || index >= _invData.Length || _invData[index] == null) return null;

        ItemSlotData removed = _invData[index];
        _invData[index] = null;
        if (_selectedInv == index) _selectedInv = -1;
        UpdateView();
        return removed;
    }
}