using UnityEngine;
using System;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rigidBody;
    private Vector2 movement; //Movement
    private float xPostLastFrame; //Flip Character
    private float playerHalfWidth; // Flip Character
    public float move;
    public CoinController cc;
    Animator animator;
    Rigidbody2D rb;
    public Transform groundCheck; 
    public Text winText;

    private void Start() {
        playerHalfWidth = spriteRenderer.bounds.extents.x; //récupération de la position du spirte du joueur.
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

    }


    // Update is called once per frame
    void Update()
    {
        //Gestion de la vitesse du personnage. 
        float input = Input.GetAxisRaw("Horizontal");
        movement.x = input * speed * Time.deltaTime;
        transform.Translate(movement);
        move = movement.x;
        animator.SetFloat("xVelocity", move);
        /*  NE FONCTIONE PAS : RESTE BLOQUÉ DANS L'ANIMATION DE IDLE, J'ESSAYE DE CHANGER L'ANIMATION QUAND LA VALEUR
        DE MOUVEMENT CHANGE. */

        //Gestion du joueur qui tourne en fonction de la position du players's sprite, avec une condition if.
        if(transform.position.x > xPostLastFrame){
            spriteRenderer.flipX = false; 
        }
        else if (transform.position.x < xPostLastFrame){
            spriteRenderer.flipX = true;
        }
        xPostLastFrame = transform.position.x;
    }

    //Récupération des collectibles quand le joueur le touche, détruit l'objet et incrémente de 1 la variable count coin, pour l'afficher ensuite sur le HUD.
    void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "WIN") {
            winText.gameObject.SetActive(true);
            Time.timeScale = 0; 
        }

        if(other.gameObject.CompareTag("Coin")) {
            Destroy(other.gameObject); 
            cc.countCoin ++;
        }
    }
    
}
