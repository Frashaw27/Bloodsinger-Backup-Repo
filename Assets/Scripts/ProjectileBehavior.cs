using UnityEngine;
using UnityEngine.Events;

public class ProjectileBehavior : AutoDestroy
{
    public float projectileSpeed;
    public StateBase state;
    public UnityEvent enemyCollisionEvent;
    public UnityEvent playerCollisionEvent;
    public UnityEvent enviromentCollisionEvent;
    public GameObject collieded;
    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }//collision.gameObject.GetComponent<EnemyBehavior>().addState(state);
            //Debug.Log("target");

    public virtual void collisionLogic(Collider collision){
        collieded = collision.gameObject;
        //Take damage when contacting the sword
        if (collieded.CompareTag("Player")){
            playerCollisionEvent?.Invoke(); 
        } else if (collieded.CompareTag("Enemy")){
            enemyCollisionEvent?.Invoke();
        } else {
            enviromentCollisionEvent?.Invoke();
        }
    }

    public void damage(){
        DamageManager.Instance.dealDamage(gameObject, collieded);
    }

    public void addState(StateBase state){
        collieded.GetComponent<OmniAttributes>().addState(state);
    }

    public void destroySelf(){
        Destroy(gameObject);
    }
}
