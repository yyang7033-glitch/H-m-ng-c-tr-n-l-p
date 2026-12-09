using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                             // Kéo nhân vật (Character) vào đây
    public float smoothSpeed = 5f;                       // Tốc độ bám theo (số càng lớn càng bám sát)
    public Vector3 offset = new Vector3(0f, 0f, -10f);   // Giữ trục Z = -10 để camera 2D nhìn thấy nhân vật

    // Dùng LateUpdate để camera di chuyển SAU khi nhân vật đã di chuyển xong
    void LateUpdate()
    {
        if (target == null) return;

        // Vị trí mục tiêu mà camera cần đi tới
        Vector3 desiredPosition = target.position + offset;

        // Di chuyển mượt mà từ vị trí hiện tại tới vị trí mục tiêu
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}