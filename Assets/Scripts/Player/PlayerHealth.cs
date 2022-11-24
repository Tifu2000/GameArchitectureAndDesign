using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private int maxHealthPoints;
    private float health;

    public static event Action PlayerHealthPointsChanged;
    public static event Action PlayerDied;

    private void Awake()
    {
        health = maxHealthPoints;
    }

    private void Start()
    {
        PlayerHealthPointsChanged?.Invoke();
    }

    public int GetMaxHealthPoints() => maxHealthPoints;

    public void IncreaseMaxHealthPoints(int healthPoints)
    {
        maxHealthPoints += healthPoints;
    }

    public void DecreaseMaxHealth(int healthPoints)
    {
        if (maxHealthPoints - healthPoints >= 1)
        {
            maxHealthPoints -= healthPoints;
        }
    }

    public float GetHealthPoints() => health;

    public void IncreaseHealth(float healthPoints)
    {
        health = health + healthPoints > maxHealthPoints ? maxHealthPoints : health + healthPoints;
        PlayerHealthPointsChanged?.Invoke();
    }

    public void DecreaseHealth(float healthPoints)
    {
        if (health - healthPoints > 0)
        {
            health -= healthPoints;
        }
        else
        {
            health = 0;
            PlayerDied?.Invoke();
        }
        PlayerHealthPointsChanged?.Invoke();
    }

}
