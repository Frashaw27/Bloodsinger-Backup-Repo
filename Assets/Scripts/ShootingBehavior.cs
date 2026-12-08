using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

//A script to help determine how shooting will work in the playable areas.
public class ShootingBehavior : MonoBehaviour
{
    public GameObject weapon;
    public Animator weaponAnim;
    public GameObject player;
    public PlayerInput playerInput;
    public GameObject splatter;
    public GameObject[] weaponList;
    public int weaponValue = 0;
    public GameObject projectileSpawner;
    public UnityEvent altFireEvent;
    public AudioClip damageSound;

    //Sets the animator, player, and player input for later use.
    void Start(){
        weaponAnim = gameObject.GetComponent<Animator>();
        //Gets the parent this way so that it doesn't have to be relient on a prefab to work.
        player = transform.parent.transform.parent.gameObject;
        playerInput = player.GetComponent<PlayerInput>();
    }

    //Main Fire.
    public void Shoot(){
        weaponAnim.SetTrigger("Attack");
    }

    public void OnFire(){
        Shoot();
    }

    //Alternate Fire.
    public void OnAltFire(){
        altFireEvent?.Invoke();
    }

    //Finds the object in front of the player, and causes an interaction with them if they are close enough and is able to.
    public void OnInteraction(){
        //What object that the ray hits.
        RaycastHit hit;
        //Casts a ray that starts from the player's position and then sends it where the camera is looking.
        Ray ray = new Ray(transform.parent.transform.position, transform.parent.transform.forward);
        //If the object hit can be interacted with, play that interaction.
        if (Physics.Raycast(ray, out hit, 10f)){
            InteractableLogic interactObject = hit.collider.GetComponent<InteractableLogic>();
            if (interactObject != null) interactObject.interact();
        }
    }

    //Starts the charging animation.
    public void startCharge(){
        //If the player isn't grounded, don't allow them to do this action. This is to prevent abuse with certain alternate fires.
        if (!player.GetComponent<StarterAssets.FirstPersonController>().Grounded) return;
        weaponAnim.SetTrigger("Charging");
    }

    //If an animation properly charges up an attack, set the bool to true so the logic can be done properly. Needed as the animation cannot change
    //themselves.
    public void SetCharged(){
        weaponAnim.SetBool("Charged", true);
    }

    //Same as the function above, but for false.
    public void SetUncharged(){
        weaponAnim.SetBool("Charged", false);
    }

    //Calls the dash in the player controller to send the player forward in the direction of the camera.
    public void forwardCharge(float chargeSpeed){
        if (!player.GetComponent<StarterAssets.FirstPersonController>().Grounded) return;
        player.GetComponent<StarterAssets.FirstPersonController>().dash(transform.parent.transform.forward, chargeSpeed, 20);
    }

    //When called, it spawns a projectile that will be "thrown" at where the current center of the camera is.
    public void projectileThrow(GameObject projectile){
        //Gets the current direction the camera is pointing at.
        Vector3 forward = transform.parent.transform.forward;
        //Gets the direction between the spawner of the projectile and the player, and finds the difference between them.
        Vector2 direction = projectileSpawner.transform.position - player.transform.position; 
        //Converts the angle using a calculus equation.
        float aimAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //Transfers the values into the same angle, but the values are made into between 0 and 1, for ease of use with other
        //parts of the function.
        Quaternion normal = transform.parent.transform.rotation.normalized;
        //Changes the direction of the object to be thrown correctly in terms of where the camera is.
        normal *= Quaternion.Euler(new Vector3(90f, 0f, 0f));
        //Makes the projectile.
        GameObject thrown = Instantiate(projectile, projectileSpawner.transform.position, normal);
        //Takes the made object and throws it towards whatever the camera it was spawned.
        Rigidbody rb = thrown.GetComponent<Rigidbody>();
        rb.AddForce(transform.parent.transform.forward * thrown.GetComponent<ProjectileBehavior>().projectileSpeed);
        //Turns on the collider here as to not instantly trigger collsion with the player.
        thrown.GetComponent<Collider>().enabled = true;
    }

    //When using the mouse wheel, change the weapon that is being used.
    public void OnWeaponSwitchWheel(InputValue value){
        if (value.Get() != null){
            //If the sword, go to the spear.
            if (weaponValue != 1){
                weaponList[1].SetActive(true);
                weaponList[0].SetActive(false);
                weaponValue++;
            //If the spear, go to the sword.
            } else {
                weaponList[0].SetActive(true);
                weaponList[1].SetActive(false);
                weaponValue = 0;
            }
        }
    }

    //Activates the collider so that the weapons don't hurt enemies during their idle animations.
    public void activateCollider(){
        gameObject.GetComponent<Collider>().enabled = true;
    }

    //Same as above but for deactivation.
    public void deactivateCollider(){
        gameObject.GetComponent<Collider>().enabled = false;
    }

    public virtual void OnCollisionEnter(Collision collision){
        collisionLogic(collision);
    }

    //When hitting an enemy, trigger damage, a sound effect, and a blood splatter.
    public virtual void collisionLogic(Collision collision){
        if (collision.gameObject.CompareTag("Enemy")){
            DamageManager.Instance.dealDamage(gameObject, collision.gameObject);
            playSe(damageSound);
            Instantiate(splatter, new Vector3 (collision.transform.position.x, collision.transform.position.y, collision.transform.position.z), Quaternion.identity);
        }
    }

    //Plays a sound effect.
    public void playSe(AudioClip se){
        AudioManager.Instance.PlaySoundEffect(se, 1f);
    }

}
