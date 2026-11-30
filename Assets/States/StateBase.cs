using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "States", order = 1)]
public class StateBase : ScriptableObject
{
    public float speedMod = 1f;
    public float jumpMod = 1f;
    public float dmgResistMod = 1f;
    public float dmgDealMod = 1f;
    public float hpRegen = 0f;
    public int duration = 0;
}
