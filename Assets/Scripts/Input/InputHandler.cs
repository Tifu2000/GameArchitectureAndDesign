using UnityEngine;

internal class InputHandler : MonoBehaviour
{

    [SerializeField] private Player_Attack playerAttack;
    [SerializeField] private Player_Movement playerMovement;

    private void OnMoveLeftStart()
    {
        playerMovement.StartStopWalkLeft();
    }

    private void OnMoveLeftStop()
    {
        playerMovement.StartStopWalkLeft();
    }

    private void OnMoveRightStart()
    {
        playerMovement.StartStopWalkRight();
    }

    private void OnMoveRightStop()
    {
        playerMovement.StartStopWalkRight();
    }

    private void OnJump()
    {
        playerMovement.Jumping();
    }

    private void OnDash()
    {
        playerMovement.Dash();
    }

    private void OnAttackMelee()
    {
        playerAttack.Scimitar_Attack();
    }

    private void OnAttackRange()
    {
        Debug.Log("Range");
    }

    private void OnInteract()
    {
        Debug.Log("Interact");
    }

    private void OnMenu()
    {
        Debug.Log("Menu");
    }

}
