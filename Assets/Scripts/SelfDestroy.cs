using UnityEngine;
public class SelfDestroy : MonoBehaviour
{
    // Hàm này sẽ được gọi từ Animation Event
    public void DestroyObject()
    {
        Destroy(gameObject);
    }
}