using UnityEngine;
using UnityEngine.InputSystem;

// Gerekli bileşenleri otomatik ekle
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("Zıplama Ayarları")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private bool canDoubleJump = false;

    [Header("Zemin Kontrolü")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float horizontalInput;
    
    // Zıplama zamanlayıcıları
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool doubleJumpAvailable;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Rigidbody ayarları
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (groundCheck == null)
        {
            GameObject checkObj = new GameObject("GroundCheck");
            checkObj.transform.SetParent(transform);
            checkObj.transform.localPosition = new Vector3(0, -0.5f, 0); 
            groundCheck = checkObj.transform;
        }
    }

    void Update()
    {
        // Klavye kontrolü
        Keyboard keyboard = Keyboard.current;
        horizontalInput = 0f;

        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed) horizontalInput = -1f;
            if (keyboard.dKey.isPressed) horizontalInput = 1f;
            
            // Jump Buffer: Tuşa basıldığında sayacı başlat
            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }

            // Değişken Zıplama Yüksekliği: Tuş bırakılırsa zıplamayı kes
            if (keyboard.spaceKey.wasReleasedThisFrame && rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
                coyoteTimeCounter = 0f; // Havada tekrar zıplamayı engelle
            }
        }

        // Zemin kontrolü
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Coyote Time: Yerdeysek sayacı fulle, değilse azalt
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            doubleJumpAvailable = true;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Zıplama İşlemi
        // Buffer süresi dolmamışsa VE (Coyote süresi dolmamışsa VEYA Çift zıplama hakkı varsa)
        if (jumpBufferCounter > 0f)
        {
            if (coyoteTimeCounter > 0f)
            {
                Jump();
                jumpBufferCounter = 0f; // Zıplama gerçekleşti, buffer'ı sıfırla
            }
            else if (canDoubleJump && doubleJumpAvailable)
            {
                Jump();
                doubleJumpAvailable = false;
                jumpBufferCounter = 0f;
            }
        }
    }

    void FixedUpdate()
    {
        // Yatay hareket
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        coyoteTimeCounter = 0f; // Zıpladıktan sonra coyote time biter
        Debug.Log("Karakter zıpladı!");
    }

    // Editörde zemin kontrol dairesini görebilmek için
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}