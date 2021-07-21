using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Tile : MonoBehaviour
{
  public Vector2Int Position;
  [SerializeField] protected Color BaseColor;
  [SerializeField] protected SpriteRenderer Renderer;
  [SerializeField] protected GameObject CursorHighlight, MovementHighlight, AttackableHighlight;
  [SerializeField] public int WalkCost; //-1 represents unwalkable

  public BaseUnit OccupiedUnit;
  public PathNode PathData;

  public bool IsStandable => WalkCost != -1 && OccupiedUnit == null;

  public bool IsPassable(BaseUnit by) {
    if(by == null)
      return WalkCost != -1;
    return WalkCost != -1 && !ContainsEnemy(by);
  }
  public bool ContainsEnemy(BaseUnit of) {
    return OccupiedUnit != null && of.Team != OccupiedUnit.Team;
  }

  #region Initialize
  public void Init(int x, int y) {
    InitPosition(x, y);
    InitRenderer();
    InitPath();
  }
  protected virtual void InitPosition(int x, int y) {
    Position = new Vector2Int(x, y);
  }
  protected virtual void InitRenderer() {
    Renderer.color = BaseColor;
  }
  protected virtual void InitPath() {
    PathData = new PathNode();
  }
  #endregion

  #region Unity Functions
  void OnMouseEnter() {
    CursorHighlight.SetActive(true);
    if(OccupiedUnit != null)
      OccupiedUnit.StartHighlight();
  }
  void OnMouseExit() {
    CursorHighlight.SetActive(false);
    if(OccupiedUnit != null)
      OccupiedUnit.EndHighlight();
  }
  private void OnMouseDown() {
    if(CombatLoopHandler.Instance.CurrentState != CombatState.PlayerTurn) return;

    if(OccupiedUnit != null) {
      if(OccupiedUnit.Team == Team.Player) {
        UnitManager.Instance.SetSelectedUnit(OccupiedUnit == UnitManager.Instance.SelectedPlayer ? null : OccupiedUnit); // Will need to change for healing (whenever that's added)
        return;
      }
    }

    if(UnitManager.Instance.SelectedPlayer != null) {
      if(UnitManager.Instance.SelectedPlayer.CanReachTile(this)) {
        CombatLoopHandler.Instance.StartPlayerUnitAction(UnitManager.Instance.SelectedPlayer, this);
      }
    }

    UnitManager.Instance.SetSelectedUnit(null);
  }
  #endregion

  #region Visuals
  public void ShowWalkable(bool toShow) {
    MovementHighlight.SetActive(toShow);
  }
  public void ShowAttackable(bool toShow) {
    AttackableHighlight.SetActive(toShow);
  }
  #endregion
  public void SetUnit(BaseUnit unit) {
    if(unit.OccupiedTile != null)
      unit.OccupiedTile.OccupiedUnit = null;
    OccupiedUnit = unit;
  }
}

//Dont bother to store location or walkable info here, it's all in the tile class.
public class PathNode {
  public int hCost;
  public int gCost;
  public Tile PreviousTile;
  public int fCost {
    get => hCost + gCost;
  }
}