using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatAI : MonoBehaviour
{
  int Agression; //How much the AI will target opposition
  int Unity; //How much the AI will work with their allies (ex: nearby enemy attacks, this unit will also attack)
  int Variance; //How consistant the AI is

  BaseUnit Unit;

  public Intention Intention;

  public void DoAIMove() {
    SetIntention();

    Tile targetTile;
    if(Intention == Intention.Attack) {
      //Find the nearest unit, maybe replace with attack later

    }



  }

  void SetIntention() {
    int attackWeight = Agression;
    int fleeWeight = -Agression;
    int assistWeight = 0;

    //TODO: program actual logic
    attackWeight += Random.Range(-Variance, Variance);
    fleeWeight += Random.Range(-Variance, Variance);
    assistWeight += Random.Range(-Variance, Variance);

    //Get max value and set intention to that

    Intention = Intention.Attack;
  }


}

public enum Intention {
  Attack,
  Flee,
  Assist
}