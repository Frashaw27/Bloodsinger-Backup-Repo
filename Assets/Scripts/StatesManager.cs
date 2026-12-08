using UnityEngine;
using System.Collections.Generic;

//A script that helps manages the effects from the states that the player can apply/have applied to them.
public class StatesManager : MonoBehaviour
{
    public List<StateBase> stateList;
    public float speedMod = 1f;
    public float jumpMod = 1f;
    public float dmgResistMod = 1f;
    public float dmgDealMod = 1f;
    public float hpRegen = 0f;
    //Calls frames in order to track how durations last in seconds.
    public int frames = 60;

    //Update is used here so that the effects from getting the states are felt instantly instead of near instantly.
    void Update()
    {
        reset();
        //Goes through each of the stats and adds their changes to the ones collected.
        foreach (StateBase item in stateList){
            if (item == null) continue;
            speedMod *= item.speedMod;
            jumpMod *= item.jumpMod;
            dmgResistMod *= item.dmgResistMod;
            dmgDealMod *= item.dmgDealMod;
            hpRegen += item.hpRegen;
        }
    }

    //FixedUpdate is used to do reduce the durations that states are applied, and remove them when they do. FixedUpdate is used specifically
    //due to not being tied to frame rate.
    void FixedUpdate(){
        frames--;
        if (frames <= 0){
            foreach (StateBase item in stateList){
                if (item == null) continue;
                //If the state is not meant to be removed by duration, using -1 will cause it not be ran at all.
                if (item.duration == -1) continue;
                item.duration--;
                //If the duration is 0, remove the state from the array and break the loop.
                if (item.duration == 0){ 
                    stateList.Remove(item);
                    //The loop is broken here as maintaining the loop after altering the list causes errors to start popping up. 
                    break;
                }
            }
            frames = 60;
        }
    }

    //Cleans the slate so that the changes from the states don't bleed over/infinitely stack.
    public void reset(){
        speedMod = 1f;
        jumpMod = 1f;
        dmgResistMod = 1f;
        dmgDealMod = 1f;
        hpRegen = 0f;
    }

    //Adds a state with the list, denying so if the state is already applied.
    public void addState(StateBase state){
        //Doesn't work entirely as the states being applied are copies, and so it can't check for them properly.
        if (!stateList.Contains(state)){
            stateList.Add(Instantiate(state));
        }
    }
}
