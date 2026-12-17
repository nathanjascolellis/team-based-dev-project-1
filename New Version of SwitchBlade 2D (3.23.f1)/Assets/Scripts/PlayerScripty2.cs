using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScripty2 : MonoBehaviour
{
    Vector2 moveInput;
    Rigidbody2D playerRB;
    public GameObject WoodBlade; 
    public Rigidbody2D playerBody;
    Collider2D crash;
    string playerState;
    public float jumpForce = 10;
    public bool isJumping = false;
    public float Jumpy = 1;
    public int maxHealth = 20;
    public int currentHealth;
    public HealthBar HealthBarScript;
    public bool flippedLeft; //keeps track of which way our sprite is currently facing
    public bool facingLeft; //keeps track of which way our sprite should be face facing

    public float Speed = 4;

    //Variables I use to track my state
    public bool OnGround = false;

    public bool FacingLeft = false;

    //If this is over 0, I'm stunned and can't move
    public float Stunned = 0;
    public woodslash woodswordattack;
    public Transform woodensword;
    public pizzaslash pizzabladeattack;
    public Transform pizzacutter;
    public Daggerstab daggerattack;
    public Transform daggerknife;
    public Gunshoots bladeshot;

    public Transform bladegun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // establish variables
        playerRB = GetComponent<Rigidbody2D>();
        //   jumpForce = new Vector2(0f, 6.5f);
    }

    public bool CanJump()
    {
        return OnGround;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        Jump();
        Blades();
    }
    public void Blades()
    {
    if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("Blade came.");
            Instantiate(woodswordattack, woodensword.position, transform.rotation);
        }

        if (Input.GetKey(KeyCode.R))
        {
            Instantiate(pizzabladeattack, pizzacutter.position, transform.rotation);
        }

        if (Input.GetKey(KeyCode.E))
        {
            Instantiate(daggerattack, daggerknife.position, transform.rotation);
        }

        if (Input.GetKey(KeyCode.Q))
        {
            Instantiate(bladeshot, bladegun.position, transform.rotation);
        }
    }


    

    public void Jump()
    {
        if (!isJumping && Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log("jump called");
            playerBody.AddForce(new Vector3(0, jumpForce, 0), ForceMode2D.Impulse);
            isJumping = true;
        }

        if (!isJumping && Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("jump called");
            playerBody.AddForce(new Vector3(0,  jumpForce, 0), ForceMode2D.Impulse);
            isJumping = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag  == "Platform")
        {
            if (transform.position.y <= collision.gameObject.transform.position.y)
            {
                Debug.Log("too far down!");
            }

            else
            {
                isJumping = false;
            }
            
        }
        if(collision.gameObject.tag == "Wall")
        {
            isJumping = false;
        }
        if(collision.gameObject.tag == "Lava")
        {
            // Debug.Log("lava hit");
            TakeDamage(200);
            isJumping = false;
        }
    }
    private void MovePlayer()
    {
        Vector3 vel = new Vector3(0, playerBody.linearVelocity.y);
	
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            vel.x -= Speed; //*Time.deltaTime;
            //facingLeft = false;
           // Flip(facingLeft);
        }
        else if(Input.GetKey(KeyCode.RightArrow))
        {
            vel.x +=  Speed; //* Time.deltaTime;
           // facingLeft = true;
            //Flip(facingLeft);
        }

        playerBody.linearVelocity = vel;
        //transform.position = newPos;
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        HealthBarScript.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            SceneManager.LoadScene("DiedScene");
        }
         Debug.Log("take damage");
    } 
    void Flip (bool facingLeft)
    {
        //Debug.Log("Flip() called. facingRight = " + facingRight);
        if (facingLeft && !flippedLeft) //if player is facing Left but flipped Right (NOT flipped Left)...
        {

            transform.Rotate(0, -180, 0);//flip the whole sprite and it's childed Launch point                              
            flippedLeft = true; //flippedLeft = true
        }
        if (!facingLeft && flippedLeft) //if player is facing right (NOT facing Left) but flipped Left...
        {

            transform.Rotate(0, -180, 0);//flip the whole sprite and it's childed Launch point 
            flippedLeft = false; //flippedLeft = false
        }
    }

}