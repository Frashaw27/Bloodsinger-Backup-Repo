using UnityEngine;
using UnityEngine.Events;

//This script is to help with enemies detecting when the player is near.
public class DetectionLogic : MonoBehaviour
{
    public UnityEvent detectedEvent;
    public GameObject collided;
    //Meant to check a specific tag instead of having branches for what the logic will do for each one.
    public string tag;

    //Starts the collision logic once the collision starts.
    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //Handles the logic of collisions
    public void collisionLogic(Collider collision){
        //Sets the collided variable to the collision game object so that it doesn't have to be passed into the functions.
        collided = collision.gameObject;
        if (collision.gameObject.CompareTag(tag)){
            detectedEvent?.Invoke();
        }
    }

    //Sets the target of the enemy to the player.
    public void setAggresive(){
        transform.parent.GetComponent<EnemyBehavior>().target = collided;
    }

}
