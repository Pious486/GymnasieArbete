using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 1f;

    private PlayerControls playerControls;
    private Vector2 movement;
    private Rigidbody2D rb;

    private Animator MyAnimator;
    private SpriteRenderer MySpriteRenderer;

    private void Awake()
    {
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
        MyAnimator = GetComponent<Animator>();
        MySpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void Update()
    {
        PlayerInput();

        if (movement != Vector2.zero)
        {
            MyAnimator.SetFloat("moveX", movement.x);
            MyAnimator.SetFloat("moveY", movement.y);
        } //om vi inte hade haft if satsen så hade vi inte sparat vilket håll spelaren rörde sig åt när den stannade, vilket hade gjort att animationen inte hade varit korrekt.

        MyAnimator.SetFloat("speed", movement.magnitude);
    }

    private void FixedUpdate()
    {
        AdjustPlayerFacingDirection();
        Move();

    }

    private void PlayerInput()
    {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();


       

    }

    private void Move()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
       
    }

    private void AdjustPlayerFacingDirection()

    {
        Vector3 mousePos = Input.mousePosition;
        Vector3 playerScreenPoint=Camera.main.WorldToScreenPoint(transform.position);

        if(mousePos.x < playerScreenPoint.x)
        {
            MySpriteRenderer.flipX = true;
        }
        else
        {
            MySpriteRenderer.flipX = false;
        }

    }

    

   
    


}
