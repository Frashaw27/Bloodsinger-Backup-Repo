using UnityEngine;
using UnityEngine.Events;

//A script focused around making interacting with objects actually have an effect.
public class InteractableLogic : MonoBehaviour
{
    public Animator objectAnim;
    public UnityEvent interactionEvent;
    public GameObject player;
    //Meant specifically for the "locked/unlocked" logic for interactions as I cannot pass in sound effects within them.
    public AudioClip unlockSound;
    public AudioClip lockedSound;

    //Gets the animator and player.
    void Start()
    {
        if (objectAnim == null && gameObject.GetComponent<Animator>() != null) objectAnim = gameObject.GetComponent<Animator>();
        player = GameObject.FindWithTag("Player");
    }

    //Event that happens when interacting with an object.
    public void interact(){
        interactionEvent?.Invoke();
    }

    //Animation that triggers with an object.
    public void interactAnimation(){
        objectAnim.SetTrigger("Interact");
    }

    //A special variation of interaction where the player needs a specific item to interact with them. If they do, then it runs fine.
    //If not, then it doesn't run at all.
    public void lockedObject(ItemBase key){
        if (player.transform.GetChild(1).GetComponent<PlayerAttributes>().itemList.Contains(key)){
            playSe(unlockSound);
            interactAnimation();
        } else {
            playSe(lockedSound);
        } 
    }

    //meant for testing, sends a message to the Debug console to make sure that an event is being triggered.
    public void debugMessage(string msg){
        Debug.Log(msg);
    }

    //Finds where the player attributes are and then adds an item to their item list.
    public void giveItem(ItemBase item){
        player.transform.GetChild(1).GetComponent<PlayerAttributes>().itemList.Add(item);
    }

    //Spawns particles, pointing straight up.
    public void spawnParticle(GameObject particle){
        Instantiate(particle, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.Euler(new Vector3(-90f, 0f, 0f)));
    }

    //Destroys the object.
    public void destroySelf(){
        Destroy(gameObject);
    }

    //Plays the specified sound effect.
    public void playSe(AudioClip se){
        AudioManager.Instance.PlaySoundEffect(se, 1f);
    }
}
