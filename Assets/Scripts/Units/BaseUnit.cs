using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//Cleaned
public class BaseUnit : MonoBehaviour
{
  //Stats
  public string Name;
  public int MoveSpeed;
  public int AttackRange;

  private SpriteRenderer UnitRenderer;
  [SerializeField] SpriteRenderer TeamRingRenderer;

  public Tile OccupiedTile;
  public Team Team;

  public List<Tile> WalkableTiles;
  public List<Tile> AttackableTiles;

  public bool HasMoved;
  public bool HasAttacked;

  #region Unity Functions
  private void Awake() {
    UnitRenderer = GetComponent<SpriteRenderer>();
  }
  #endregion

  public void SetData(ScriptableUnit data) {
    gameObject.name = Name = data.Name;
    Team = data.Team;
    MoveSpeed = data.MoveSpeed;
    AttackRange = data.AttackRange;
    UnitRenderer.sprite = data.Sprite;

    if(Team == Team.Player)
      TeamRingRenderer.color = new Color(0, 0, 255);
    else
      TeamRingRenderer.color = new Color(255, 0, 0);
  }
  public void ShowTiles(bool toShow) {
    foreach(Tile t in AttackableTiles) {
      if(WalkableTiles.Contains(t))
        t.ShowWalkable(toShow);
      else
        t.ShowAttackable(toShow);
    }
  }
  public void SetAccessibleTiles() {
    int moveRange = 0;
    int attackRange = 0;
    if(!HasMoved) { 
      moveRange += MoveSpeed;
      attackRange += MoveSpeed;
    }
    if(!HasAttacked) {
      attackRange += AttackRange;
    }
    AttackableTiles = GridManager.Instance.GetTilesWithinRange(OccupiedTile, attackRange, true);
    WalkableTiles = GridManager.Instance.GetTilesWithinRange(OccupiedTile, moveRange);
  }
  public bool CanReachTile(Tile t) {
    return WalkableTiles.Contains(t) || AttackableTiles.Contains(t);
  }
  public void SetStartingTile(Tile t) {
    transform.position = t.transform.position;
    t.SetUnit(this);
    OccupiedTile = t;
  }
  public void SetCurrentTile(Tile t) {
    t.SetUnit(this);
    OccupiedTile = t;
  }

  #region User Input
  public void StartHighlight() {

  }
  public void EndHighlight() {

  }
  public void Select() {
    SetAccessibleTiles();
    ShowTiles(true);
  }
  public void Deselect() {
    ShowTiles(false);
  }
  #endregion

  #region Actions
  public IEnumerator StartAction(Tile target) {
    if(WalkableTiles.Contains(target))
      yield return StartCoroutine(DoAction(ActionType.Move, target));
    if(AttackableTiles.Contains(target) && target.ContainsEnemy(this))
      yield return StartCoroutine(DoAction(ActionType.Attack, target));
  }
  IEnumerator DoAction(ActionType action, Tile target) {
    switch(action) {
      case ActionType.Move:
        yield return StartCoroutine(DoMovement(target));
        break;
      case ActionType.Attack:
        yield return StartCoroutine(DoAttack(target));
        break;
    }
  }
  IEnumerator DoAttack(Tile target) {
    if(!HasMoved) {
      yield return StartCoroutine(DoMovement(GridManager.Instance.GetClosestNeighborOfTile(OccupiedTile, target, AttackRange)));
      HasMoved = true; //We don't care if the unit actually moved or not, just set it to true anyway
    }
    DealDamage(target.OccupiedUnit);
    HasAttacked = true;
  }
  IEnumerator DoMovement(Tile t) {
    if(OccupiedTile == t)
      yield break;

    GridManager.Instance.PathfindToTile(OccupiedTile, t, out Stack<Tile> tilesToMoveTo);
    SetCurrentTile(t);

    while(tilesToMoveTo.Count > 0) {
      //TODO Add smoothing between movement
      transform.position = tilesToMoveTo.Pop().transform.position;
      yield return new WaitForSeconds(.1f);
    }
    HasMoved = true;
  }
  public void SetActions(bool used) {
    HasMoved = HasAttacked = used;
  }
  void DealDamage(BaseUnit target) {
    target.TakeDamage(1);
  }
  public void TakeDamage(int amount) {
    UnitManager.Instance.RemoveUnit(this);
    Destroy(gameObject);
  }
  #endregion
}

public enum ActionType {
  Move,
  Attack
}