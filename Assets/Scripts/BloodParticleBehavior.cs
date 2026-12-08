using UnityEngine;

//This script is focusing in on the behavior of the blood particles that spawn when the player hits an enemy. Inheriter from AutoDestroy.
public class BloodParticleBehavior : AutoDestroy
{
    public AudioClip splatterSound;

    //Finds the player, faces the splatter at them, and plays a sound effect associated with gushing blood.
    //The reason why the "look" is only set once is because it is meant to represent the blood spewing from the open wound, which would not track
    //with the thing that hit it in that case.
    void Start(){
        GameObject player = GameObject.FindGameObjectsWithTag("Player")[0];
        transform.LookAt(player.transform);
        AudioManager.Instance.PlaySoundEffect(splatterSound, 1f);
    }

    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //If the collider hits the player, trigger them getting blood.
    public virtual void collisionLogic(Collider collision){
        if (collision.gameObject.CompareTag("Player")){
            //Currently, this function gives the player Hp. This is not an error, but used for the prototype. There was no use for blood and
            //no way to recover Hp, so I elected to swap it over to Hp for the time being so that there is still some use to getting close for
            //attacks.
            collision.transform.GetChild(1).GetComponent<PlayerAttributes>().gainHp(1);
            //Disables the collider so that the player doesn't get a double dip from the same source. It doesn't destroy the object as that would also
            //remove the particle effect sooner then expected.
            gameObject.GetComponent<Collider>().enabled = false;
        }
    }
}
