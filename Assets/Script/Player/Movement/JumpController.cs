using UnityEngine;


public class JumpController : MonoBehaviour
{
    //Variable utiliser pour faire sauter le personnage de la grenouille.
    
    [SerializeField] int jumpPower = 15;
    public Transform groundCheck; 
    public LayerMask groundLayer;
    bool isGrounded = false; 
    Animator animator;
    Rigidbody2D rb;
    

    
    void Start()
    {
        // récupération du component Rigidbody et de l'animator.
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    
    void Update()
    {
        //Connaître l'emplacement de la capsule et savoir si elle touche le sol ou non
        isGrounded = Physics2D.OverlapCapsule(groundCheck.position, new Vector2(1.1f, 0.3f), CapsuleDirection2D.Horizontal, 0, groundLayer);

        //si le joueur appuie sur la touche espace, la grenouille sautera sur l'axe X avec la puissance de la variable Jump Power.
        if(Input.GetKey(KeyCode.Space) && isGrounded) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            /* isGrounded = false;
            animator.SetBool("isJumping", !isGrounded); 
            NE FONCTIONNE PAS : J'ESSAYE DE LANCER L'ANIMATION DE SAUT QUAND LA CAPSULE DU PERSONNAGE NE TOUCHE PAS LE SOL, L'ANIM SE LANCE MAIS LE JOUEUR RESTE BLOQUER
            DANS L'ANIMTION DE SAUT
            */
        }
    }

    /* void OnTriggerEnter2D(Collision2D collision) {
        isGrounded = true; 
        animator.SetBool("isJumping", !isGrounded);
    } 
    NE FONCTIONNE PAS : J'ESSAYE DE RETOURNER L'ANIMATION À L'ÉTAT MOUVEMENT, LE JOUEUR RESTE BLOQUÉ DANS L'ANIMATION DE SAUT
    */
}
