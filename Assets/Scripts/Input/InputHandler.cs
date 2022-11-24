using UnityEngine;

internal class InputHandler : MonoBehaviour
{

    private void OnMoveLeft()
    {
        Debug.Log("Left");
    }

    private void OnMoveRight()
    {
        Debug.Log("Right");
    }

    private void OnJump()
    {
        Debug.Log("Jump");
    }

    private void OnDash()
    {
        Debug.Log("Dash");
    }

    private void OnAttackMelee()
    {
        Debug.Log("Melee");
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
