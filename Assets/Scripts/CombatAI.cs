using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatAI : MonoBehaviour
{
  int Agression; //How much the AI will target opposition
  int Unity; //How much the AI will work with their allies (ex: nearby enemy attacks, this unit will also attack)
  int Variance; //How consistant the AI is

  public Intention Intention;

  public IEnumerator StartAIAction(BaseUnit unit) {
    unit.SetAccessibleTiles();

    SetIntention();
    Tile targetTile = null;
    if(Intention == Intention.Attack) {
      int minDistance = int.MaxValue;

      List<BaseUnit> units = UnitManager.Instance.ActiveUnits;
      Stack<Tile> path = new Stack<Tile>();
      foreach(BaseUnit u in units) {
        if(u.Team == unit.Team)
          continue;

        int curDistance = GridManager.Instance.DistanceBetween(unit.OccupiedTile, GridManager.Instance.GetClosestNeighborOfTile(unit.OccupiedTile, u.OccupiedTile, unit.AttackRange), out Stack<Tile> curPath);
        if(curDistance == -1)
          continue;
        if(curDistance < minDistance) {
          minDistance = curDistance;
          targetTile = u.OccupiedTile;
          path = curPath;
        }
      }
      if(!unit.AttackableTiles.Contains(targetTile))
        targetTile = GridManager.Instance.TraversePath(path, unit.MoveSpeed);
    }
    Debug.Log(targetTile);
    if(targetTile != null) {
      yield return StartCoroutine(unit.StartAction(targetTile));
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