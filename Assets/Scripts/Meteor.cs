using UnityEngine;

public class Meteor : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float timeToLive = 5f; // Tự xóa sau 5s nếu bị lỗi không chạm mục tiêu

    private Vector3 targetPosition;
    private bool hasExploded = false;

    void Start()
    {
        // Đảm bảo object không tồn tại vĩnh viễn trong Scene
        Destroy(gameObject, timeToLive);
    }

    public void SetTarget(Vector3 target)
    {
        targetPosition = target;
        Vector3 direction = (targetPosition - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f && !hasExploded)
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;
        if (explosionPrefab != null)
        {
            // Tạo vụ nổ
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);

            // XÓA VỤ NỔ: Sau khi chạy xong animation (giả sử animation dài 1 giây)
            Destroy(explosion, 1.0f);
        }
        // XÓA THIÊN THẠCH: Ngay sau khi nổ
        Destroy(gameObject);
    }
}