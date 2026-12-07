using UnityEngine;

public class BloodParticleBehavior : AutoDestroy
{
    public AudioClip splatterSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.FindGameObjectsWithTag("Player")[0];
        transform.LookAt(player.transform);
        AudioManager.Instance.PlaySoundEffect(splatterSound, 1f);
    }

    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //Handles the logic of collisions
    public virtual void collisionLogic(Collider collision){
        if (collision.gameObject.CompareTag("Player")){
            //Debug.Log("hh");
            collision.transform.GetChild(1).GetComponent<PlayerAttributes>().gainHp(1);
            gameObject.GetComponent<Collider>().enabled = false;
        }
    }
}
