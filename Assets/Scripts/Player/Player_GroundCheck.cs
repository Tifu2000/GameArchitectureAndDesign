using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_GroundCheck : MonoBehaviour
{
    private GameObject Player;
    private float disable;
    // Start is called before the first frame update
    void Start()
    {
        Player = gameObject.transform.parent.gameObject;
        disable = 0f;
    }

    void Update() {
        disable -= Time.deltaTime;
    }

    //Update the 'isGrounded' Variable for the Player
    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.collider.tag == "Ground" /*&& disable == 0f*/)
        {
            Player.GetComponent<Player_Movement>().player_isGrounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision) 
    {
        if (collision.collider.tag == "Ground" /*&& disable == 0f*/)
        {
            Player.GetComponent<Player_Movement>().player_isGrounded = false;
        }
    }

    //Give the option to disable this script from outside
    public void Disable(float duration) {
        disable = duration;
    }

}
