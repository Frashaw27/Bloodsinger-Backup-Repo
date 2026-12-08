using UnityEngine;

//This "script" exists purely for holding attributes to be used by DamageManager.
public class DamageStats : MonoBehaviour
{
    public float damage = 0f;
    //Current unimplamented, meant for a system that certain enemies are resistant/immune/weak to certain type of attacks. Damage type would be used to calculate
    //how that factors into the damage.
    public int damageType = 1;
}
