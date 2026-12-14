using JetBrains.Annotations;
using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class movment : MonoBehaviour
{
    // movent
    public PlayerInputActions inputActions;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private GameObject camara;
    [SerializeField] public bool slag = false;
    

    // UI och player stats
    [SerializeField] public float health = 100f;
    [SerializeField] private GameObject healthBar;
    private Vector3 healthBarPos;
    [SerializeField] private GameObject inventry;
    
    //progekttiol
    [SerializeField] private GameObject progetileOrigen;
    [SerializeField] private GameObject Magicball;
    [SerializeField] private GameObject fireball;


    // animetor
    [SerializeField] public Animator animator;

    // Fysik
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        healthBarPos = healthBar.transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
    
    
   
    private void Update()
    {
        // WADS movent (Sparar värdet för FixedUpdate)
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        // musposition så man kan tita åt alla holl
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 mouseInput = new Vector3(mouseScreenPos.x, mouseScreenPos.y, -Camera.main.transform.position.z);

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseInput);
        mouseWorldPos.z = 0f;

        // Räkna ut riktningen från spelaren till musen
         Vector2 direction = mouseWorldPos - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90);


        camara.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -10f);
        // gör att kamramran inte snrar
        camara.transform.rotation = Quaternion.identity;


        healthBar.TryGetComponent<RectTransform>(out RectTransform rectTransform);

        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, health * 5f);
        healthBar.transform.position = healthBarPos + new Vector3(-250f + health * 2.5f, 0f, 0f);


        // attacker kontroler
        if (inputActions.Player.magiskeatakr.triggered && (inputActions.Player.block.IsPressed() == false))
        {
            float magikattack = inputActions.Player.magiskeatakr.ReadValue<float>();

            if (magikattack < 0)
            {
                //magick
                //colldown
                Debug.Log("Q trycktes!");
                //animator.Play("kasta", 0, 0f);
                playeratakskript.magickattak(Magicball, progetileOrigen);
            }

            if (magikattack > 0)
            {
                // faierbal
                // colldown
                Debug.Log("E trycktes!");
                playeratakskript.fireBallattak(fireball,progetileOrigen);
            }
        }
        

        if (inputActions.Player.Attack.triggered && (inputActions.Player.block.IsPressed() == false))
        {
            slag = true;
            playeratakskript.Attack();
        }
        if (inputActions.Player.block.IsPressed())
        {
            animator.SetBool("isBlockin", true);
            playeratakskript.isBlocing = true;
        }
        else
        {
            animator.SetBool("Blockattak", false);
            animator.SetBool("isBlockin", false);
            playeratakskript.isBlocing = false;
            
        }

        Collider2D musehit = Physics2D.OverlapPoint(mouseWorldPos);

        if (musehit != null) {

            if ((musehit.tag == "chest")&&inputActions.Player.intrakt.IsPressed())
            {
                Debug.Log("mosehitchest");
                sorwdkreater sorwdkreater = musehit.GetComponent<sorwdkreater>();
                sorwdkreater.sordcreter();

            }
            if (musehit.tag == "equipables")
            {
                if (inputActions.Player.intrakt.IsPressed())
                {
                    GameObject pickup = musehit.gameObject;
                    inventoryskript inventoryskript = inventry.GetComponent<inventoryskript>();
                    inventoryskript.AddItem(pickup);
                }
            }
        }

    }

    private void FixedUpdate()
    {
        
        
            // Omvandlar WASD-inputen baserat på vart spelaren pekar!

            Vector2 moveDirection = (transform.up * moveInput.y) + (transform.right * moveInput.x);

            // Sätter fysikhastigheten i spelarens lokala riktning
            rb.linearVelocity = moveDirection * moveSpeed;
            
            
            if (slag != true)
            {
            if (rb.linearVelocity.magnitude > 0)
            {
                animator.SetBool("går", true);
            }
            else
            {
                animator.SetBool("går", false);
            }
            }
        else
        {
            animator.SetBool("går", false);
            //animator.Play("attack", 0, 0f);
            animator.Update(0f);
            
        }
            
            
       
        
    }
}

