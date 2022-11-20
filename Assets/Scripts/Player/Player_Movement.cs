using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] float player_speed = 4.0f;
    [SerializeField] float player_jumpForce = 7.5f;
    [SerializeField] float player_dashForce = 20.0f;

    //private IEnumerator dashTime;
    private Player_GroundCheck player_GroundCheck;
    private Rigidbody2D player_RigidBody;
    private TrailRenderer player_trailRenderer;
    private float player_facingDirection = 1;
    private float player_dashDuration = 0.5f;
    private float player_dashCurrentTime;
    public bool player_isGrounded = true;
    private bool player_isDashing = false;
    private bool player_canDash = true;
    private Vector2 player_dashDir;
    // Start is called before the first frame update
    void Start()
    {
        player_RigidBody = GetComponent<Rigidbody2D>();
        player_GroundCheck = gameObject.GetComponentInChildren<Player_GroundCheck>();
        player_trailRenderer = GetComponent<TrailRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        //Get Input (Returns either 1 or -1 depending on the direction)
        float inputX = Input.GetAxis("Horizontal");

        //Flip the Asset depending on the direction
        if (inputX > 0)
        {
            GetComponent<SpriteRenderer>().flipX = false;
            player_facingDirection = 1;
        }

        else if (inputX < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
            player_facingDirection = -1;
        }

        //Player Movement Left or Right
        player_RigidBody.velocity = new Vector2(inputX * player_speed, player_RigidBody.velocity.y);

        //Player Jumping
        if (Input.GetKeyDown("space") && player_isGrounded)
        {
            player_isGrounded = false;
            player_RigidBody.velocity = new Vector2(player_RigidBody.velocity.x, player_jumpForce);
            //Prevent jumping again right away
            player_GroundCheck.Disable(0.2f);
        }

        //Dash
        if (Input.GetKeyDown("left shift") && player_canDash)
        {
            player_isDashing = true;
            player_canDash = false;
            player_trailRenderer.emitting = true;
            //Set the Dash Direction to the Direction the Player is facing
            player_dashDir = new Vector2(inputX, Input.GetAxisRaw("Vertical"));
            if (player_dashDir == Vector2.zero) {
                    player_dashDir = new Vector2(transform.localScale.x * player_facingDirection, 0);
            }
            StartCoroutine(StopDashing());
        }
        if (player_isDashing) 
        {
            player_RigidBody.velocity = player_dashDir.normalized * player_dashForce;
            return;
        }

        if (player_isGrounded)
        {
            player_canDash = true;
        }
    }

    private IEnumerator StopDashing() 
    {
        yield return new WaitForSeconds(player_dashDuration);
        player_trailRenderer.emitting = false;
        player_isDashing = false;
    }

}
