using UnityEngine;

public class EnemyBehavior : OmniAttributes
{
    public GameObject splatter;
    public AudioClip hitSound;
    public GameObject target;
    public float speed;

    void FixedUpdate(){
        if (target != null) transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * speedMod);
    }

    public virtual void collisionLogic(Collision collision){
        //Take damage when contacting the sword
        //Instantiate(gameObject, new Vector3 (transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
        //if (collision.gameObject.CompareTag("Weapon")){
            //Debug.Log("hit");
            //gainHp(-1);
            //AudioManager.Instance.PlaySoundEffect(hitSound, 1f);
        //}
    }

    public override void die(){
        Instantiate(splatter, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
        Destroy(gameObject);
    }
}
