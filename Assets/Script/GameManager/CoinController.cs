using UnityEngine;
using UnityEngine.UI; 
public class CoinController : MonoBehaviour
{
    public int countCoin;
    public Text coinText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Convertit countCoin en String pour afficher le nombre de fraise dans l'UI.
        coinText.text = "Collectibles : " + countCoin.ToString();
    }
}
