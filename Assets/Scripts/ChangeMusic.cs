using UnityEngine;

public class ChangeMusic : MonoBehaviour
{
    public AudioClip music;
   public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //Handles the logic of collisions
    public virtual void collisionLogic(Collider collision){
        if (collision.gameObject.CompareTag("Player")){
            AudioManager.Instance.PlayMusic(music);
            Destroy(gameObject);
        }
    }
}
