using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Attack : MonoBehaviour
{
    [SerializeField] Animator p_animator;
    [SerializeField] Transform attackPoint;
    [SerializeField] float attackWidth = 1f;
    [SerializeField] float attackHeight = 0.5f;
    [SerializeField] LayerMask enemyLayers;

    public void Scimitar_Attack() 
    {
        //Play Attack Animation
        p_animator.SetTrigger("Trigger_Scimitar_Attack");

        //Detect enemies in range of attack
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPoint.position,new Vector2(attackWidth,attackHeight),0,enemyLayers);

        //Damage enemies
        foreach (Collider2D enemy in hitEnemies) 
        {
            Debug.Log("We hit " + enemy.name);
        }
    }

     private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) {
            return;
        }

        Gizmos.DrawWireCube(attackPoint.position, new Vector2(attackWidth, attackHeight));
    }
}
