using UnityEngine;
using UnityEngine.Events;

public class InteractableLogic : MonoBehaviour
{
    public Animator objectAnim;
    public UnityEvent interactionEvent;
    public GameObject player;
    public AudioClip unlockSound;
    public AudioClip lockedSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (objectAnim == null && gameObject.GetComponent<Animator>() != null) objectAnim = gameObject.GetComponent<Animator>();
        player = GameObject.FindWithTag("Player");
    }

    public void interact(){
        interactionEvent?.Invoke();
    }

    public void interactAnimation(){
        objectAnim.SetTrigger("Interact");
    }

    public void lockedObject(ItemBase key){
        if (player.transform.GetChild(1).GetComponent<PlayerAttributes>().itemList.Contains(key)){
            playSe(unlockSound);
            interactAnimation();
        } else {
            playSe(lockedSound);
            Debug.Log("fucks");
        } 
    }

    public void debugMessage(string msg){
        Debug.Log(msg);
    }

    public void giveItem(ItemBase item){
        player.transform.GetChild(1).GetComponent<PlayerAttributes>().itemList.Add(item);
    }

    public void spawnParticle(GameObject particle){
        Instantiate(particle, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.Euler(new Vector3(-90f, 0f, 0f)));
    }

    public void destroySelf(){
        Destroy(gameObject);
    }

    public void playSe(AudioClip se){
        AudioManager.Instance.PlaySoundEffect(se, 1f);
    }
}
