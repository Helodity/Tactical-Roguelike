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

  public bool IsWalkable(BaseUnit byUnit) {
    if(WalkCost == -1)
      return false;

    if(OccupiedUnit != null && OccupiedUnit.Team != byUnit.Team)
      return false;

    return true;
  }
  public bool IsStandable() {
    if(WalkCost == -1)
      return false;

    if(OccupiedUnit != null)
      return false;

    return true;
  }

  public virtual void Init(int x, int y) {
    SetPosition(x, y);
    InitRenderer();
    InitPath();
  }

  protected virtual void SetPosition(int x, int y) {
    Position = new Vector2Int(x, y);
  }
  protected virtual void InitRenderer() {
    Renderer.color = BaseColor;
  }

  protected virtual void InitPath() {
    PathData = new PathNode();
  }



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
    if(CombatManager.Instance.CurrentState != CombatManager.CombatState.PlayerTurn) return;

    if(OccupiedUnit != null) {
      if(OccupiedUnit.Team == Team.Player) {
        UnitManager.Instance.SetSelectedUnit(OccupiedUnit);
        return;
      }
    }
    if(UnitManager.Instance.SelectedPlayer != null) {
      if(UnitManager.Instance.SelectedPlayer.IsTileAccessible(this)) {
        CombatManager.Instance.StartPlayerUnitAction(UnitManager.Instance.SelectedPlayer, this);
      }
    }
    UnitManager.Instance.SetSelectedUnit(null);
  }

  public void SetUnit(BaseUnit unit) {
    if(unit.OccupiedTile != null)
      unit.OccupiedTile.OccupiedUnit = null;
    OccupiedUnit = unit;
  }
  public void ShowWalkable(bool toShow) {
    MovementHighlight.SetActive(toShow);
  }
  public void ShowAttackable(bool toShow) {
    AttackableHighlight.SetActive(toShow);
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