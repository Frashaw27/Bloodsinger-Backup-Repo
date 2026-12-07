using UnityEngine;
using UnityEngine.Events;

public class DetectionLogic : MonoBehaviour
{
    public UnityEvent detectedEvent;
    public GameObject collided;
    public string tag;

    public void OnTriggerEnter(Collider other){
        collisionLogic(other);
    }

    //Handles the logic of collisions
    public void collisionLogic(Collider collision){
        collided = collision.gameObject;
        if (collision.gameObject.CompareTag(tag)){
            detectedEvent?.Invoke();
        }
    }

    public void setAggresive(){
        transform.parent.GetComponent<EnemyBehavior>().target = collided;
    }


}
