using System.Collections;
using UnityEngine;

public class MiniProjectController : MonoBehaviour
{
    private Animator anim;
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Attack Prefabs")]
    [SerializeField] private GameObject bulletPrefab1;
    [SerializeField] private GameObject bulletPrefab2;
    [SerializeField] private GameObject meteorPrefab;

    [Header("Attack Settings")]
    [SerializeField] private Vector3 bulletOffset = new Vector3(0.5f, 0, 0);
    [SerializeField] private float attackDelay = 0.5f;

    private int speedHash;
    private int attackHash;
    private float lastSpeed;
    private bool isAttacking = false;

    // 1: Bullet 1, 2: Bullet 2, 3: Meteor
    private int currentAttackType = 1;

    void Awake()
    {
        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        HandleInput();
        HandleMovement();

        if (Input.GetKeyDown(KeyCode.Space) && !isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private void HandleInput()
    {
        // Đổi đòn đánh bằng phím 1, 2, 3
        if (Input.GetKeyDown(KeyCode.Alpha1)) currentAttackType = 1;
        if (Input.GetKeyDown(KeyCode.Alpha2)) currentAttackType = 2;
        if (Input.GetKeyDown(KeyCode.Alpha3)) currentAttackType = 3;
    }

    private void HandleMovement()
    {
        if (isAttacking) return; // Không cho di chuyển khi đang tung chiêu (tùy chọn)

        float moveInput = Input.GetAxis("Horizontal");
        float targetSpeed = Mathf.Abs(moveInput);

        transform.Translate(Vector2.right * moveInput * moveSpeed * Time.deltaTime);

        if (!Mathf.Approximately(lastSpeed, targetSpeed))
        {
            anim.SetFloat(speedHash, targetSpeed);
            lastSpeed = targetSpeed;
        }

        if (moveInput > 0.1f) transform.localScale = Vector3.one;
        else if (moveInput < -0.1f) transform.localScale = new Vector3(-1, 1, 1);
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        anim.SetTrigger(attackHash);

        yield return new WaitForSeconds(attackDelay);

        switch (currentAttackType)
        {
            case 1: SpawnProjectile(bulletPrefab1); break;
            case 2: SpawnProjectile(bulletPrefab2); break;
            case 3: SpawnMeteor(); break;
        }

        isAttacking = false;
    }

    private void SpawnProjectile(GameObject prefab)
    {
        float direction = transform.localScale.x;
        Vector3 spawnPos = transform.position + new Vector3(bulletOffset.x * direction, bulletOffset.y, bulletOffset.z);
        GameObject projectile = Instantiate(prefab, spawnPos, Quaternion.identity);

        if (direction < 0) projectile.transform.rotation = Quaternion.Euler(0, 180, 0);
    }

    private void SpawnMeteor()
    {
        // Lấy vị trí chuột trong thế giới game
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // Vị trí xuất hiện thiên thạch (ở trên cao và lệch sang bên)
        Vector3 spawnPos = mousePos + new Vector3(-5f, 8f, 0);

        GameObject meteorGO = Instantiate(meteorPrefab, spawnPos, Quaternion.identity);
        Meteor meteorScript = meteorGO.GetComponent<Meteor>();
        if (meteorScript != null)
        {
            meteorScript.SetTarget(mousePos);
        }
    }
}