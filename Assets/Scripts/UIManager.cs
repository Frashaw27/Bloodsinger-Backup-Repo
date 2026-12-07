using UnityEngine;
using TMPro;


//A script that is meant to be updating different UI elements to accurately show the current information of the game state.
public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI hpText;
    public GameObject player;

    //Updates the Hp text to be equal to the current Hp of the player.
    void Update(){
        hpText.text = "Hp: " + player.GetComponent<PlayerAttributes>().hp;
    }
}
