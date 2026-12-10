using UnityEngine;

public class ShopUi : MonoBehaviour
{
    public GameObject UiShop;
    void Start()
    {
        UiShop.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenShop()
    {
        UiShop.SetActive(true);
    }

    public void CloseShop()
    {
        UiShop.SetActive(false);
    }
}
