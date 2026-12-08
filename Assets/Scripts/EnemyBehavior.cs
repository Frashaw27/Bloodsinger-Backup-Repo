using UnityEngine;

//A script based on outlining the attributes and behaviors of enemies. Currently light, but will fill up more over time.
public class EnemyBehavior : OmniAttributes
{
    public GameObject splatter;
    public AudioClip hitSound;
    public GameObject target;
    public float speed;

    void FixedUpdate(){
        //Hacky solution to movement. If the the enemy has a target, they will move towards their target at the speed determined.
        if (target != null) transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * speedMod);
    }

    //Here less for an override and more for checking if the need arises. Currently doesn't do anything.
    public virtual void collisionLogic(Collision collision){
        //Take damage when contacting the sword
        //Instantiate(gameObject, new Vector3 (transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
        //if (collision.gameObject.CompareTag("Weapon")){
            //Debug.Log("hit");
            //gainHp(-1);
            //AudioManager.Instance.PlaySoundEffect(hitSound, 1f);
        //}
    }

    //When an enemy dies, spawn blood particles and destory the enemy.
    public override void die(){
        Instantiate(splatter, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
        Destroy(gameObject);
    }
}
