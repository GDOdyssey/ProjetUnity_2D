using UnityEngine;

public class SawController : MonoBehaviour
{
    [SerializeField] private float damage;
    // Variable ds dégâts

    private void OnTriggerEnter2D(Collider2D collision) {
        //Quand la scie détecte une collision avec le joueur, alors nous appellons le script de Health et appliquons des dégâts afin de mettre à jour l'UI.
        if(collision.tag == "Player") {
            collision.GetComponent<HealthController>().TakeDamage(damage);
        }
    }
}
