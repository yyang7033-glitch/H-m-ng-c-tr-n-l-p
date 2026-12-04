using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    public GameObject UiInventory;
    public GameObject UiButtonOpenUi;
    public CameraFollow cameraFollow;
    
    void Start()
    {
        UiInventory.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(cameraFollow.target != null)
        {
            UiButtonOpenUi.SetActive(true);
        }
        else
        {
            UiButtonOpenUi.SetActive(false);
        }
    }

    public void OpenInventory()
    {
        UiInventory.SetActive(true);
    }

    public void CloseInventory()
    {
        UiInventory.SetActive(false);
    }
}
