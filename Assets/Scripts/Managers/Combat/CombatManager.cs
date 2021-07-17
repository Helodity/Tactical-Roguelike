using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
  public enum CombatState {
    GenerateMap,
    PlayerTurn,
    EnemyTurn,
    Victory,
    Defeat
  }

  public static CombatManager Instance;
  public CombatState CurrentState;


  private void Awake() {
    if(Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }
  private void Start() {
    SetCombatState(CombatState.GenerateMap);
  }

  public void SetCombatState(CombatState state) {
    CurrentState = state;

    switch(state) {
      case CombatState.GenerateMap:
        StartMapGeneration();
        break;
      case CombatState.PlayerTurn:
        StartCoroutine(StartPlayerTurn());
        break;
      case CombatState.EnemyTurn:
        StartCoroutine(StartEnemyTurn());
        break;
      case CombatState.Victory:
        VictoryState();
        break;
      case CombatState.Defeat:
        DefeatState();
        break;
    }
  }

  public void CheckForGameEnd() {
    if(UnitManager.Instance.PlayerUnits.Count == 0)
      SetCombatState(CombatState.Defeat);
    else if(UnitManager.Instance.EnemyUnits.Count == 0)
      SetCombatState(CombatState.Victory);
  }


  public void StartMapGeneration() {
    GridManager.Instance.GenerateGrid();
    UnitManager.Instance.SpawnPlayerUnits();
    UnitManager.Instance.SpawnEnemyUnits();
    SetCombatState(CombatState.PlayerTurn);
  }

  public IEnumerator StartPlayerTurn() {
    UnitManager.Instance.ResetPlayerUnits();
    yield return StartCoroutine(UIManager.Instance.StartTurn(Team.Player));
  }
  public IEnumerator StartEnemyTurn() {
    yield return StartCoroutine(UIManager.Instance.StartTurn(Team.Enemy1));
    //Do Enemy Unit actions
    SetCombatState(CombatState.PlayerTurn);
  }
  public void VictoryState() {
    Debug.Log("Win!");
  }
  public void DefeatState() {
    Debug.Log("Lose!");
  }
  public void StartUnitAction(BaseUnit unit, Tile target) {
    Debug.Log("Doing Move!");
    unit.StartAction(target);
    UnitManager.Instance.SetSelectedUnit(null);
  }

  public void PassPlayerTurn() {
    if(CurrentState != CombatState.PlayerTurn)
      return;
    SetCombatState(CombatState.EnemyTurn);
    UnitManager.Instance.SetSelectedUnit(null);
  }
}
