using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    [SerializeField] public HealthController playerHealth;
    [SerializeField] private Image current;
    [SerializeField] private Image total;
     

    private void Start() {
        total.fillAmount = playerHealth.currentHealth / 10; //fais apparaître la vie du joueur au début de la partie.
    }

    private void Update() {
        current.fillAmount = playerHealth.currentHealth / 10; // Calcule le restant de vie du joueur pendant la partie. 
    }
}
