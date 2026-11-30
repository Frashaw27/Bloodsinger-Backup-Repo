using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public int killFrames = 60;

    // Update is called once per frame
    void FixedUpdate()
    {
        killFrames--;
        if (killFrames == 0){
            Destroy(gameObject);
        }
    }
}
