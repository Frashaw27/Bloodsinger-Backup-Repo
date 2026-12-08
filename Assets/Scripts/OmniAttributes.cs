using UnityEngine;

//A script that is meant to be the base foer the player and enemies, holding the attributes and functions that both share.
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
    
    //Gets the state manager and sets the base stats for the ones that are set within the player/enemy.
    void Start(){
        state = GetComponent<StatesManager>();
        baseSpeedMod = speedMod;
        baseJumpMod = jumpMod;
        baseDmgResistMod = dmgResistMod;
        baseDmgDealMod = dmgDealMod;
        baseHpRegen = hpRegen;
    }

    //Update the modifiers the creature has based on what states they have.
    public virtual void Update(){
        if (state != null) updateMod();
    }

    //Goes through each modifier and adds the appropriate modifier from the state manager to them for the creature to have.
    public void updateMod(){
        speedMod = baseSpeedMod * state.speedMod;
        jumpMod = baseJumpMod * state.jumpMod;
        dmgResistMod = baseDmgResistMod * state.dmgResistMod;
        dmgDealMod = baseDmgDealMod * state.dmgDealMod;
        hpRegen = baseHpRegen + state.hpRegen;
    }

    //Calls the StateManager to add a state to their list of states.
    public void addState(StateBase add){
        state.addState(add);
    }

    //If the creature has Hp Regen, gives them Hp when the Fixed Update triggers.
    void FixedUpdate(){
        gainHp(hpRegen);
    }

    //Logic for gaining and losing Hp.
    public virtual void gainHp(float heal){
        hp += heal;
        //If the creature gains more Hp then they hold, sets it back to their Max Hp.
        if (hp >= maxHp) hp = maxHp;
        //If the the creature reachs 0 Hp, run the their death.
        if (hp <= 0){ 
            hp = 0;
            die();
        }
    }

    //When the collision of a creature is entered, run their logic.
    public virtual void OnCollisionEnter(Collision collision){
        collisionLogic(collision);
    }

    //Handles the logic of collisions, left empty to update.
    public virtual void collisionLogic(Collision collision){
        
    }

    //A function left blank as both player and enemies will override this with their own logic. It exists here so that the script can
    //recognize when to run it within the gainHp function.
    public virtual void die(){
        
    }
}