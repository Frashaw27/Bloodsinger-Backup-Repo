using UnityEngine;

public class OmniAttributes : MonoBehaviour
{
    //Damage Related
    public float hp = 5;
    public float maxHp = 5;
    public int iFrames = 0;

    //Modifiers
    public float speedMod = 1f;
    public float jumpMod = 1f;
    public float dmgResistMod = 1f;
    public float dmgDealMod = 1f;

    public float baseSpeedMod;
    public float baseJumpMod;
    public float baseDmgResistMod;
    public float baseDmgDealMod;
    public float baseHpRegen;

    public StatesManager state;
    
    //Update Effects
    public float hpRegen = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = GetComponent<StatesManager>();
        baseSpeedMod = speedMod;
        baseJumpMod = jumpMod;
        baseDmgResistMod = dmgResistMod;
        baseDmgDealMod = dmgDealMod;
        baseHpRegen = hpRegen;
    }

    // Update is called once per frame
    public virtual void Update()
    {
        if (state != null) updateMod();
    }

    public void updateMod(){
        speedMod = baseSpeedMod * state.speedMod;
        jumpMod = baseJumpMod * state.jumpMod;
        dmgResistMod = baseDmgResistMod * state.dmgResistMod;
        dmgDealMod = baseDmgDealMod * state.dmgDealMod;
        hpRegen = baseHpRegen + state.hpRegen;
    }

    public void addState(StateBase add){
        state.addState(add);
    }

    void FixedUpdate(){
        gainHp(hpRegen);
    }

    public virtual void gainHp(float heal){
        hp += heal;
        if (hp >= maxHp) hp = maxHp;
        if (hp <= 0){ 
            hp = 0;
            die();
        }
    }

    public virtual void OnCollisionEnter(Collision collision){
        collisionLogic(collision);
    }

    //Handles the logic of collisions
    public virtual void collisionLogic(Collision collision){
        
    }

    public virtual void die(){
        
    }
}
