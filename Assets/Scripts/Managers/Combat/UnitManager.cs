using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
  public static UnitManager Instance;

  [SerializeField] BaseUnit UnitPrefab; 

  private List<ScriptableUnit> SpawnableUnits;

  public BaseUnit SelectedPlayer; 

  public List<BaseUnit> PlayerUnits = new List<BaseUnit>();
  public List<BaseUnit> EnemyUnits = new List<BaseUnit>();
  public List<BaseUnit> ActiveUnits {
    get {
      var list = new List<BaseUnit>();
      list.AddRange(PlayerUnits);
      list.AddRange(EnemyUnits);
      return list;
    }
  }

  private void Awake() {
    if(Instance == null)
      Instance = this;
    else
      Destroy(gameObject);

    SpawnableUnits = Resources.LoadAll<ScriptableUnit>("Units").ToList();
  }

  private void Start() {
    //Temp thing, this will be preset once the whole party making thing is added
    GameManager.Instance.PlayerUnits = GetUnits(Team.Player);
  }
  public void SpawnUnits(Team team) {
    switch(team) {
      case Team.Player:
        SpawnPlayerUnits();
        break;
      case Team.Enemy1:
      case Team.Enemy2:
        SpawnEnemyUnits();
        break;
    }
  }

  public void SpawnPlayerUnits() {
    for(int i = 0; i < GameManager.Instance.PlayerUnits.Count; i++) {
      var unitData = GameManager.Instance.PlayerUnits[i];

      var spawnedUnit = Instantiate(UnitPrefab);
      spawnedUnit.SetData(unitData);
      PlayerUnits.Add(spawnedUnit);

      var spawnTile = GridManager.Instance.GetPlayerSpawnTile();
      spawnedUnit.SetStartingTile(spawnTile);

    }
  }
  public void SpawnEnemyUnits() {

    int amount = 3;
    List<ScriptableUnit> enemyUnits = GetUnits(Team.Enemy1);
    for(int i = 0; i < amount; i++) {

      var unitData = GetRandomUnit(enemyUnits);
      var spawnedUnit = Instantiate(UnitPrefab);
      spawnedUnit.SetData(unitData);

      EnemyUnits.Add(spawnedUnit);

      var spawnTile = GridManager.Instance.GetEnemySpawnTile();
      spawnedUnit.SetStartingTile(spawnTile);
    }
  }

  public void RemoveUnit(BaseUnit unit) {
    PlayerUnits.Remove(unit);
    EnemyUnits.Remove(unit);
    CombatManager.Instance.CheckForGameEnd();
  }

  private ScriptableUnit GetRandomUnit(List<ScriptableUnit> units) {
    return units.OrderBy(u => Random.value).First();
  }
  protected List<ScriptableUnit> GetUnits(Team team) {
    return SpawnableUnits.Where(u => u.Team == team).ToList();
  }
  public void SetSelectedUnit(BaseUnit unit) {
    if(SelectedPlayer != null)
      SelectedPlayer.Deselect();
    if(unit != null)
      unit.Select();

    SelectedPlayer = unit;
  }
  public void ResetPlayerUnits() {
    for(int i = 0; i < PlayerUnits.Count; i++) {
      PlayerUnits[i].SetActions(false);
    }
  }
  public void DisablePlayerUnits() {
    for(int i = 0; i < PlayerUnits.Count; i++) {
      PlayerUnits[i].SetActions(true);
    }
  }
  public void ResetEnemyUnits() {
    for(int i = 0; i < EnemyUnits.Count; i++) {
      EnemyUnits[i].SetActions(false);
    }
  }
}
