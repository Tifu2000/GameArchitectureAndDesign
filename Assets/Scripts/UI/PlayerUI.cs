using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUI : MonoBehaviour
{

    [SerializeField] private UIDocument document;
    [SerializeField] private PlayerHealth playerHealth;
    private VisualElement healthBar;

    private void Awake()
    {
        healthBar = document.rootVisualElement.Q<VisualElement>("HealthBar");
        PlayerHealth.PlayerHealthPointsChanged += ChangePlayerHealth;
    }

    private void ChangePlayerHealth()
    {
        healthBar.Clear();
        for (int i = 0; i < playerHealth.GetHealthPoints(); i++)
        {
            VisualElement healthPoint = new();
            healthPoint.AddToClassList("healthPoint");
            healthBar.Add(healthPoint);
        }
    }

}
