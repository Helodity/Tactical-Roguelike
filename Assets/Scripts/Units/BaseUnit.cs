using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BaseUnit : MonoBehaviour
{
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

  private void Awake() {
    UnitRenderer = GetComponent<SpriteRenderer>();
  }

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

  public void ShowTiles(bool toShow) {
    foreach(Tile t in AttackableTiles) {
      if(WalkableTiles.Contains(t))
        t.ShowWalkable(toShow);
      else
        t.ShowAttackable(toShow);
    }
  }

  public void SetAccessibleTiles() {
    if(!HasMoved) {
      WalkableTiles = GetTilesWithinRange(MoveSpeed);
    } else {
      WalkableTiles = GetTilesWithinRange(0);
    }
    if(!HasAttacked) {
      if(HasMoved)
        AttackableTiles = GetTilesWithinRange(AttackRange, true);
      else
        AttackableTiles = GetTilesWithinRange(AttackRange + MoveSpeed, true);
    } else {
      AttackableTiles = GetTilesWithinRange(0);
    }
  }

  public List<Tile> GetTilesWithinRange(int range, bool includeEnemies = false) {
    return GridManager.Instance.GetTilesWithinRange(OccupiedTile, range, includeEnemies);
  }
  public bool IsTileAccessible(Tile t) {
    return WalkableTiles.Contains(t) || AttackableTiles.Contains(t);
  }
  public void ResetActions() {
    HasMoved = HasAttacked = false;
  }
  public void TakeDamage(int amount) {
    Debug.Log("Damage");
    UnitManager.Instance.RemoveUnit(this);
    Destroy(gameObject);
  }

  public void StartAction(Tile target) {
    if(WalkableTiles.Contains(target)) {
      DoAction(ActionType.Move, target);
    }
    if(AttackableTiles.Contains(target)) {
      if(target.OccupiedUnit != null && target.OccupiedUnit.Team != Team) {
        DoAction(ActionType.Attack, target);
      }
    }
  }
  void DoAction(ActionType action, Tile target) {
    switch(action) {
      case ActionType.Move:
        StartCoroutine(DoMovement(target));
        HasMoved = true;
        break;
      case ActionType.Attack:
        StartCoroutine(DoAttack(target));
        break;
    }
  }
  IEnumerator DoAttack(Tile target) {
    if(!HasMoved) {
      yield return StartCoroutine(DoMovement(GridManager.Instance.GetClosestNeighborOfTile(OccupiedTile, target, AttackRange)));
      HasMoved = true;
    }
    target.OccupiedUnit.TakeDamage(1);
    HasAttacked = true;
  }
  IEnumerator DoMovement(Tile t) {
    if(OccupiedTile == t)
      yield break;

    Stack<Tile> toMove = new Stack<Tile>();
    if(OccupiedTile != null)
      GridManager.Instance.PathfindToTile(OccupiedTile, t, out toMove);
    else
      transform.position = t.transform.position;

    while(toMove.Count > 0) {
      //TODO Add smoothing between movement
      transform.position = toMove.Pop().transform.position;
      yield return new WaitForSeconds(.1f);
    }
    t.SetUnit(this);
    OccupiedTile = t;
  }

  public void SetTile(Tile t) {
    transform.position = t.transform.position;
    t.SetUnit(this);
    OccupiedTile = t;
  }

  public void MoveToTile(Tile t) {
    if(OccupiedTile != null)
      StartCoroutine(DoMovement(t));
    else
      transform.position = t.transform.position;
    t.SetUnit(this);
    OccupiedTile = t;
  }
}

public enum ActionType {
  Move,
  Attack
}