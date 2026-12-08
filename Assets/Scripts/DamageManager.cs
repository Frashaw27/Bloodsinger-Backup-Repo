using UnityEngine;

//This is a script meant to regulate how damage is dealt to enemies and players via script calls.
public class DamageManager : MonoBehaviour
{
    //Sets the manager as an instance so it can be referenced to this version specifically.
    public static DamageManager Instance { get; private set; }

    void Awake()
    {
        //If the manager already exists, then remove this game object.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        //Sets the manager as something to not be deleted.
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    //The main function that regulates the damage logic.
    public void dealDamage(GameObject hitter, GameObject hittee){
        //Gets the damage of the thing that is hitting.
        float baseDamage = hitter.gameObject.GetComponent<DamageStats>().damage;
        //Gets the stats of the thing being hit.
        //Note: Add logic for choosing between actor and enemy implamentations.
        EnemyBehavior stats = hittee.gameObject.GetComponent<EnemyBehavior>();
        //Times the damage by the enemy's damage resistance, which changes the amount of damage they take.
        float damage = baseDamage * stats.dmgResistMod;
        //If the damage is below 0, set it to 0 so that the damage doesn't accidentally heal the thing being hit.
        if (damage < 0) damage = 0; 
        //Alters the Hp of the thing being hit.
        stats.gainHp(-damage);
    }
}
