using System.Collections;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] float player_speed = 4.0f;
    [SerializeField] float player_jumpForce = 3.5f;
    [SerializeField] float player_dashForce = 20.0f;
    [SerializeField] Transform attackPoint;

    private Rigidbody2D player_RigidBody;
    private TrailRenderer player_trailRenderer;
    private float player_facingDirection = 1;
    private float player_dashDuration = 1.0f;
    public bool player_isGrounded = true;
    private bool player_isDashing = false;
    private bool player_canDash = true;
    private Vector2 player_dashDir;
    private bool isWalkingLeft;
    private bool isWalkingRight;
    private SpriteRenderer spriteRenderer;
    private WaitForSeconds wait2Seconds = new(2.0f);

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        player_RigidBody = GetComponent<Rigidbody2D>();
        player_trailRenderer = GetComponent<TrailRenderer>();
    }

    private void FixedUpdate()
    {
        if (isWalkingLeft)
        {
            WalkLeft();
        }
        if (isWalkingRight)
        {
            WalkRight();
        }
    }

    private IEnumerator StopDashing()
    {
        yield return wait2Seconds;
        player_trailRenderer.emitting = false;
        player_isDashing = false;
        player_canDash = true;
    }

    public void Jumping()
    {
        if (player_isGrounded)
        {
            player_RigidBody.AddForce(Vector2.up * player_jumpForce, ForceMode2D.Impulse);
        }
    }

    public void StartStopWalkLeft()
    {
        isWalkingLeft = !isWalkingLeft;
    }

    private void WalkLeft()
    {
        player_RigidBody.velocity = new Vector2(-1 * player_speed, player_RigidBody.velocity.y);
        spriteRenderer.flipX = true;
        //Move the weapon Hitbox around with the player
        if (player_facingDirection == 1) {
            attackPoint.transform.position -= new Vector3(1, 0, 0);
        }
        player_facingDirection = -1;

    }

    public void StartStopWalkRight()
    {
        isWalkingRight = !isWalkingRight;
    }

    private void WalkRight()
    {
        player_RigidBody.velocity = new Vector2(player_speed, player_RigidBody.velocity.y);
        spriteRenderer.flipX = false;
        //Move the weapon Hitbox around with the player
        if (player_facingDirection == -1)
        {
            attackPoint.transform.position += new Vector3(1, 0, 0);
        }
        player_facingDirection = 1;
    }

    public void Dash()
    {
        if (player_canDash)
        {
            player_isDashing = true;
            player_canDash = false;
            player_trailRenderer.emitting = true;
            //Set the Dash Direction to the Direction the Player is facing
            player_dashDir = new Vector2(player_facingDirection, Input.GetAxisRaw("Vertical"));
            if (player_dashDir == Vector2.zero)
            {
                player_dashDir = new Vector2(transform.localScale.x * player_facingDirection, 0);
            }
            player_RigidBody.velocity = player_dashDir.normalized * player_dashForce;
            StartCoroutine(StopDashing());
        }
    }

}
