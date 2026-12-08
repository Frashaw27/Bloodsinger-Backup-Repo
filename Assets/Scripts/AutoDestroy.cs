using UnityEngine;

//A script that mainly exists to be inherited from for any object that needs to only exist temporarily.
public class AutoDestroy : MonoBehaviour
{
    //How long before the object destroys itself.
    public int killFrames = 60;

    //Fixed Update is used as it runs independent of frame rate and so it is more consistent for timers.
    //Acts as a count down and kills itself when it hits 0 frames left.
    void FixedUpdate(){
        killFrames--;
        if (killFrames == 0){
            Destroy(gameObject);
        }
    }
}
