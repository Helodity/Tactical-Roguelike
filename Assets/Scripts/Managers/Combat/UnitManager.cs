using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
  public static UnitManager Instance;

  [SerializeField] BaseUnit UnitPrefab; 

  private List<ScriptableUnit> Units;

  public BaseUnit SelectedPlayer; 

  public List<BaseUnit> PlayerUnits = new List<BaseUnit>();
  public List<BaseUnit> EnemyUnits = new List<BaseUnit>();

  private void Awake() {
    if(Instance == null)
      Instance = this;
    else
      Destroy(gameObject);

    Units = Resources.LoadAll<ScriptableUnit>("Units").ToList();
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
      spawnedUnit.SetTile(spawnTile);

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
      spawnedUnit.SetTile(spawnTile);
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
    return Units.Where(u => u.Team == team).ToList();
  }
  public void SetSelectedUnit(BaseUnit unit) {
    if(SelectedPlayer != null)
      HighlightTiles(false);
    SelectedPlayer = unit;
    if(SelectedPlayer != null) {
      SelectedPlayer.SetAccessibleTiles();
      HighlightTiles(true);
    }
  }
  public void HighlightTiles(bool showHighlight) {
    foreach(Tile t in SelectedPlayer.AttackableTiles) {

      if(!showHighlight) {
        t.ShowWalkable(false);
        t.ShowAttackable(false);
        continue;
      }

      if(SelectedPlayer.WalkableTiles.Contains(t))
        t.ShowWalkable(showHighlight);
      else
        t.ShowAttackable(showHighlight);
    }
  }
  public void ResetPlayerUnits() {
    for(int i = 0; i < PlayerUnits.Count; i++) {
      PlayerUnits[i].ResetActions();
    }
  }
}
