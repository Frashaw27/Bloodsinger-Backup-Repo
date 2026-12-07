using UnityEngine;
using System.Collections.Generic;

public class PlayerAttributes : OmniAttributes
{
    public float bloodAmount = 100f;
    public float bloodMax = 100f;
    public bool defyGravity = false;
    public List<ItemBase> itemList;
    public AudioClip hitSound;

    public override void gainHp(float heal){
        base.gainHp(heal);
        //Debug.Log("healed");
    }

     public void OnCollisionEnter(Collision collision){
        collisionLogic(collision);
    }

    public virtual void collisionLogic(Collision collision){
        //Take damage when contacting the sword
        if (collision.gameObject.CompareTag("Enemy")){
            //Debug.Log("hit");
            AudioManager.Instance.PlaySoundEffect(hitSound, 1f);
            gainHp(-1);
        }
    }

    public void OnParticleTrigger(){
        Debug.Log("hh");
    }

    public override void die(){
        Debug.Log("you died");
    }
}
