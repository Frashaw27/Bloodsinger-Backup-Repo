
using UnityEngine;
using System.Collections.Generic;

public class StatesManager : MonoBehaviour
{
    public List<StateBase> stateList;
    public float speedMod = 1f;
    public float jumpMod = 1f;
    public float dmgResistMod = 1f;
    public float dmgDealMod = 1f;
    public float hpRegen = 0f;
    public int frames = 60;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        reset();
        foreach (StateBase item in stateList){
            if (item == null) continue;
            speedMod *= item.speedMod;
            jumpMod *= item.jumpMod;
            dmgResistMod *= item.dmgResistMod;
            dmgDealMod *= item.dmgDealMod;
            hpRegen += item.hpRegen;
        }
    }

    void FixedUpdate(){
        frames--;
        if (frames <= 0){
            foreach (StateBase item in stateList){
                if (item == null) continue;
                if (item.duration == -1) continue;
                item.duration--;
                if (item.duration == 0){ 
                    stateList.Remove(item);
                    break;
                }
            }
            frames = 60;
        }
    }

    public void statChanger(){
        speedMod = 0f;
        jumpMod = 0f;
        dmgResistMod = 0f;
        dmgDealMod = 0f;
        hpRegen = 5f;
    }

    public void reset(){
        speedMod = 1f;
        jumpMod = 1f;
        dmgResistMod = 1f;
        dmgDealMod = 1f;
        hpRegen = 0f;
    }

    public void addState(StateBase state){
        if (!stateList.Contains(state)){
            stateList.Add(Instantiate(state));
        }
    }
}
