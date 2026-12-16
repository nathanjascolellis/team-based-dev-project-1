using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
     //My Components
    public Rigidbody2D RB;
    public Collider2D Coll; //My main collider
    public Collider2D Nose; //My 'did I walk into a wall' collider

    //My personal stats
    public float Speed = 2;
    public float Gravity = 3;
    public int damage;
    
    public PlayerScripty2 PlayerControllerScript;
    
    //Move da enemy
    public Transform [] patrolPoints;
    public float moveSpeed = 3;
    public int patrolDestination;

    //Variables I use to track my state
    public bool OnGround = false;
    public bool FacingLeft = false;

    void Start()
    {
        damage = 5; 
    }

    void Update()
    {
        
        //I'll use this variable to track the movement I want
        //By default, I move like I moved last frame
        Vector2 vel = RB.linearVelocity;

        //If I'm facing right, move right. . .
        if (!FacingLeft)
        {
            vel.x = Speed;
        }
        else //Otherwise, move left
        {
            vel.x = -Speed;
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;

        //If I fall off the bottom of the screen, self destruct
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
        EnemyMovement(); 

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            //Debug.Log("hit player");
            if(transform.position.y + 1 < collision.gameObject.transform.position.y)
             //if(transform.position.y < collision.gameObject.transform.position.y)
            {
                PlayerControllerScript.TakeDamage(damage);
            }
            else if (transform.position.x < collision.gameObject.transform.position.x)
            {
                PlayerControllerScript.TakeDamage(damage);
            }
        }
        
    }

    //Toggle me to turn around
    public void TurnAround()
    {
        //Make FacingLeft be the opposite of what it was
        FacingLeft = !FacingLeft;
        //Use my FacingLeft variable to turn my whole body around
        if (FacingLeft)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }
 
    
    private void EnemyMovement()
    {
        if (patrolDestination ==0)
        {
            transform.position = Vector3.MoveTowards(transform.position, patrolPoints[0].position, moveSpeed * Time.deltaTime);
           
            if (Vector3.Distance(transform.position, patrolPoints[0].position) < 0.5)
            {
                patrolDestination = 1;
            }
        }

        if (patrolDestination == 1)
        {
            transform.position = Vector3.MoveTowards(transform.position, patrolPoints[1].position, moveSpeed * Time.deltaTime);
           
            if (Vector3.Distance(transform.position, patrolPoints[1].position) < 0.5)
            {
                patrolDestination = 0;
            }
            // Debug.Log("change direction");
        }
    }
    
}
