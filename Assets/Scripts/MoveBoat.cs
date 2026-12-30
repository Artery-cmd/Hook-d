using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBoat : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float thrust = 10f;
    [SerializeField] private float waterDrag = 3f;
    [SerializeField] private float maxSpeed = 5f;
    private float facingDir = 1; // 1 for right, -1 for left

    [Header("Bobbing Effect")]
    [SerializeField] private float bobHeight = 0.05f;
    [SerializeField] private float bobSpeed = 2f;
    private float baseHeight;

    // Camera Boundary Variables
    private Camera mainCamera;
    private float screenBoundsX;
    private float objectWidth;

    private Vector2 moveDirection;
    [HideInInspector] public Rigidbody2D rb;
    public InputAction moveControls;

    void OnEnable()
    {
        moveControls.Enable();
    }

    void Awake()
    {
      
        rb = GetComponent<Rigidbody2D>();
        baseHeight = transform.position.y;
        rb.linearDamping = waterDrag;
        mainCamera = Camera.main;

        // Boundary Setup
        Vector3 screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 0, Mathf.Abs(mainCamera.transform.position.z)));
        screenBoundsX = screenBounds.x;

        // Get object width
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            objectWidth = spriteRenderer.bounds.extents.x;
        }

    }

    void OnDisable()
    {
        moveControls.Disable();
    }
    
    void Update()
    {
        // Read movement input
        if (Time.timeScale == 0) return; // Skip input if game is paused
        moveDirection = moveControls.ReadValue<Vector2>();
        if (moveDirection.x != 0)
        {
            facingDir = Mathf.Sign(moveDirection.x); // Track facing direction
        }      
        // Flip the sprite based on facing direction
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facingDir; 
        transform.localScale = scale;
    }
    void FixedUpdate()
    {
        // Apply thrust based on input
        rb.AddForce(moveDirection * thrust, ForceMode2D.Force); 

        // Clamp speed to maxSpeed  
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxSpeed);
       
        //Bobbing Effect
        float bobAmount = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector2(transform.position.x, baseHeight + bobAmount);
    }
      void LateUpdate()
    {
        Vector3 pos = transform.position;

        // Clamp only X position
        pos.x = Mathf.Clamp(pos.x, -screenBoundsX + objectWidth, screenBoundsX - objectWidth);
        
        transform.position = pos;
    }
}
