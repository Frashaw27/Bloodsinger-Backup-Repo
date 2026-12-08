using UnityEngine;

//This script's entire function is to change the music upon the player entering a trigger.
public class ChangeMusic : MonoBehaviour
{
    public AudioClip music;

    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //If the player enters the area, play the music and kill the object.
    public virtual void collisionLogic(Collider collision){
        if (collision.gameObject.CompareTag("Player")){
            AudioManager.Instance.PlayMusic(music);
            Destroy(gameObject);
        }
    }
}
