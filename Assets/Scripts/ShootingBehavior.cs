
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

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
    //public virtual void chooseFunction;
    public UnityEvent altFireEvent;


    void Start(){
        weaponAnim = gameObject.GetComponent<Animator>();
        player = transform.parent.transform.parent.gameObject;
        playerInput = player.GetComponent<PlayerInput>();
    }

    public void Shoot(){
        //Debug.Log("pew");
        weaponAnim.SetTrigger("Attack");
    }

    public void OnFire()
    {
        Shoot();
    }

    public void OnAltFire(){
        altFireEvent?.Invoke();
    }

    public void OnInteraction(){
        RaycastHit hit;
        Ray ray = new Ray(transform.parent.transform.position, transform.parent.transform.forward);
        //Debug.Log("wrf");
        if (Physics.Raycast(ray, out hit, 10f)){
            InteractableLogic interactObject = hit.collider.GetComponent<InteractableLogic>();
            if (interactObject != null) interactObject.interact();
        }
    }

    public void startCharge(){
        weaponAnim.SetTrigger("Charging");
    }

    public void SetCharged(){
        weaponAnim.SetBool("Charged", true);
    }

    public void SetUncharged(){
        weaponAnim.SetBool("Charged", false);
    }

    public void forwardCharge(float chargeSpeed){
        //FirstPersonController move = player.GetComponent<FirstPersonController>();
        //Debug.Log(transform.parent.transform.forward);
        player.GetComponent<StarterAssets.FirstPersonController>().dash(transform.parent.transform.forward, chargeSpeed, 60);
    }

    void Update()
    {
        //Debug.Log(transform.parent.transform.forward);
    }

    public void projectileThrow(GameObject projectile){
        Vector3 forward = transform.parent.transform.forward;
        Vector2 direction = projectileSpawner.transform.position - player.transform.position; 
        float aimAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion normal = transform.parent.transform.rotation.normalized;
        normal *= Quaternion.Euler(new Vector3(90f, 0f, 0f));
        GameObject thrown = Instantiate(projectile, projectileSpawner.transform.position, normal);
        Rigidbody rb = thrown.GetComponent<Rigidbody>();
        rb.AddForce(transform.parent.transform.forward * thrown.GetComponent<ProjectileBehavior>().projectileSpeed);
        thrown.GetComponent<Collider>().enabled = true;
    }

    public void OnWeaponSwitchWheel(InputValue value){
        if (value.Get() != null){
            //Debug.Log(value.Get());
            if (weaponValue != 1){
                weaponList[1].SetActive(true);
                weaponList[0].SetActive(false);
                weaponValue++;
            } else {
                weaponList[0].SetActive(true);
                weaponList[1].SetActive(false);
                weaponValue = 0;
            }
        }
    }

    public void activateCollider(){
        gameObject.GetComponent<Collider>().enabled = true;
    }

    public void deactivateCollider(){
        gameObject.GetComponent<Collider>().enabled = false;
    }

    public virtual void OnCollisionEnter(Collision collision){
        collisionLogic(collision);
    }

    public virtual void collisionLogic(Collision collision){
        //Take damage when contacting the sword
        if (collision.gameObject.CompareTag("Enemy")){
            DamageManager.Instance.dealDamage(gameObject, collision.gameObject);
            Instantiate(splatter, new Vector3 (collision.transform.position.x, collision.transform.position.y, collision.transform.position.z), Quaternion.identity);
        }
    }

}
