using UnityEngine;
using System.Collections.Generic;

//A script that holds the attributes and behaviors that the player would interact with.
public class PlayerAttributes : OmniAttributes
{
    public float bloodAmount = 100f;
    public float bloodMax = 100f;
    public bool defyGravity = false;
    public List<ItemBase> itemList;
    public AudioClip hitSound;

    //Specifically for the player's collision logic as it is a bit different due to not having a rigidbody and instead a character controller.
    public void OnCollisionEnter(Collision collision){
        collisionLogic(collision);
    }

    //When hitting an enemy, take damage.
    public virtual void collisionLogic(Collision collision){
        if (collision.gameObject.CompareTag("Enemy")){
            AudioManager.Instance.PlaySoundEffect(hitSound, 1f);
            gainHp(-1);
        }
    }

    //An override that would send the player to the death screen. Right now, it just gives a Debug message to show that the player is dying, even if it's
    //not beign shown in game.
    public override void die(){
        Debug.Log("you died");
    }
}
