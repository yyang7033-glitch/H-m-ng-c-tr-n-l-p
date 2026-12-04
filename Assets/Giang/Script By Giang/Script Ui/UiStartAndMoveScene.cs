using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UiStartAndMoveScene : MonoBehaviour
{
    public GameObject UiArrow;
    public int CountDownTime = 10;
    public Slider SliderCountDown;


    [Header("Hiệu ứng lên xuống của mũi tên")]
    public float moveDistance = 15f; // Biên độ lên xuống
    public float moveSpeed = 4f;     // Tốc độ lên xuống
    public Transform NextMap;

    public CameraFollow cameraFollow;

    private float currentTime;
    private Vector3 arrowStartPos;


    void Start()
    {
        currentTime = CountDownTime;

        // Lưu lại vị trí ban đầu của mũi tên
        if (UiArrow != null)
        {
            arrowStartPos = UiArrow.transform.localPosition;
        }
    }

    void Update()
    {
        // Chỉ chạy khi UiArrow đã được gán VÀ đang được bật
        if (UiArrow != null && UiArrow.activeInHierarchy)
        {
            // Tạo chuyển động lên xuống mượt mà quanh vị trí ban đầu
            float offsetY = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
            UiArrow.transform.localPosition = new Vector3(arrowStartPos.x, arrowStartPos.y + offsetY, arrowStartPos.z);

            // Chạy thanh đếm ngược
            SliderCountDown.gameObject.SetActive(true);
            currentTime -= Time.deltaTime;
            SliderCountDown.value = currentTime / CountDownTime;

            if (currentTime <= 0)
            {
                cameraFollow.target.position = NextMap.position;
            }
        }
        else
        {
            // Trả mũi tên về vị trí ban đầu khi bị tắt
            if (UiArrow != null)
            {
                UiArrow.transform.localPosition = arrowStartPos;
            }

            SliderCountDown.gameObject.SetActive(false);
            currentTime = CountDownTime;
        }
    }
}