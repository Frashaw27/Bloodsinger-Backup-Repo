using UnityEngine;
using UnityEngine.Events;

//A script based around the behavior of a spawned projectile.
public class ProjectileBehavior : AutoDestroy
{
    public float projectileSpeed;

    public UnityEvent enemyCollisionEvent;
    public UnityEvent playerCollisionEvent;
    public UnityEvent enviromentCollisionEvent;

    public GameObject collieded;

    //If the projectile hits something, run the collision logic.
    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //Based on what the projectile hits, trigger that logic.
    public virtual void collisionLogic(Collider collision){
        //Sets the gameobject to what the projectile hit so that this information can be accessed from different functions.
        collieded = collision.gameObject;
        //Invokes different events based on what the projectile hits.
        if (collieded.CompareTag("Player")){
            playerCollisionEvent?.Invoke(); 
        } else if (collieded.CompareTag("Enemy")){
            enemyCollisionEvent?.Invoke();
        } else {
            enviromentCollisionEvent?.Invoke();
        }
    }

    //Deals Damage to what the projectile collides with.
    public void damage(){
        DamageManager.Instance.dealDamage(gameObject, collieded);
    }

    //Adds a State to the thing that the projectile hit.
    public void addState(StateBase state){
        collieded.GetComponent<OmniAttributes>().addState(state);
    }

    //Makes the projectile remove itself from the game.
    public void destroySelf(){
        Destroy(gameObject);
    }
}
