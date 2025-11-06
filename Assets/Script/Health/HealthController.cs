using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    public float currentHealth;
    [SerializeField] private float startingHealth;
    private Animator anim;
    private bool dead; 
    private GameObject deathMenu; // référence à ton menu de mort
    

    private void Awake() {
        //La vie est égale à la varibale Current health au début du lancement de la partie. 
        //Je récupre aussi l'animator pour lancer les animations de hit et de mort.
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        deathMenu = GameObject.FindGameObjectWithTag("GameOver");

        if (deathMenu != null) {
            deathMenu.SetActive(false);
        }
            
    }

    public void TakeDamage(float damage) {
        //La fonction Take Damage est appellé, La vie est traité avec une soustraction avec les dégâts, le minimun du clamp est 0 et le maximun est la vie de départ.
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);

        if(currentHealth > 0) {
            anim.SetTrigger("hurt"); //l'animation de hit se joue quand le joueur est touché.
        }
        else {
            if(!dead) {

                //l'animation de mort se joue quand le joueur n'a plus de vie. Current Health est égale à zéro.
                // Les mouvements et le saut sont désactivés à ce moment.
                anim.SetTrigger("die");
                GetComponent<PlayerController>().enabled = false;
                GetComponent<JumpController>().enabled = false;
                dead = true;

                if(dead == true) {

                    deathMenu.SetActive(true);

                }
            }
        }
    }

    public void AddHealth(float value) {

        currentHealth = Mathf.Clamp(currentHealth + value, 0, startingHealth);

    }
}
