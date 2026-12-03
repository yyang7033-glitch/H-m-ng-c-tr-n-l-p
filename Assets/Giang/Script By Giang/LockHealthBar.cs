using UnityEngine;

public class LockHealthBar : MonoBehaviour
{
    private Vector3 offset;
    private Vector3 startScale;

    void Start()
    {
        // Lưu kích thước gốc của thanh máu
        startScale = transform.localScale;

        // Lưu khoảng cách ban đầu từ kẻ địch tới thanh máu (ví dụ: ở trên đầu)
        if (transform.parent != null)
        {
            offset = transform.position - transform.parent.position;
        }
    }

    // Dùng LateUpdate để chạy SAU khi kẻ địch đã di chuyển, xoay hoặc lật xong
    void LateUpdate()
    {
        if (transform.parent == null) return;

        // 1. Giữ nguyên vị trí tương đối trên đầu kẻ địch kể cả khi kẻ địch bị xoay
        transform.position = transform.parent.position + offset;

        // 2. Khóa góc xoay về 0 để thanh máu luôn nằm ngang
        transform.rotation = Quaternion.identity;

        // 3. Chống lật ngược khi kẻ địch lật bằng cách đổi scale X sang số âm
        Vector3 newScale = startScale;
        if (transform.parent.lossyScale.x < 0)
        {
            newScale.x = -Mathf.Abs(startScale.x); // Âm nhân âm = dương (không bị lật)
        }
        else
        {
            newScale.x = Mathf.Abs(startScale.x);
        }

        transform.localScale = newScale;
    }
}