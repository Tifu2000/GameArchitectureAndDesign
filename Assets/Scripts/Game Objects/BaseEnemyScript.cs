using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemyScript : MonoBehaviour
{
    //intern
    private int hp;
    private Rigidbody2D rb;
    private GameObject player;
    private Vector2 movement;

    //stats
    public float speed = 4f;
    float rotationSpeed = 1f;
    public int points;
    public int health;
    public int vision = 15;

    //instantiate
    //public AudioClip expl;
    //public GameObject explosionPrototype;

    void Start()
    {
        hp = health;
        rb = this.GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (hp <= 0)
        {
            //GameObject explosion = Instantiate(explosionPrototype, transform.position, transform.rotation);
            //explosion.GetComponent<AudioSource>().PlayOneShot(expl);
            //player.GetComponent<PlayerScript>().score += points;
            this.gameObject.SetActive(false);
            hp = health;
        }

        Vector2 playerPosition = player.transform.position;
        //Quaternion playerRotation = Quaternion.LookRotation(playerPosition - transform.position);
        //transform.rotation = Quaternion.Slerp(transform.rotation, playerRotation, rotationSpeed * Time.deltaTime);
        Vector3 direction = player.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.rotation = angle;
        direction.Normalize();
        movement = direction;
    }

    public void takeDamage(int damage)
    {
        hp -= damage;
    }
    private void FixedUpdate()
    {
        if (inRange(vision))
        {
            Vector2 pos = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.fixedDeltaTime);
            rb.MovePosition(pos);
            transform.LookAt(player.transform);
        }
    }

    private bool inRange(int sight)
    {
        Vector2 playPos = player.transform.position;
        if (Mathf.Abs(rb.position.x - playPos.x) < sight && Mathf.Abs(rb.position.y - playPos.y) < sight)
        {
            return true;
        }
        else return false;
    }
}