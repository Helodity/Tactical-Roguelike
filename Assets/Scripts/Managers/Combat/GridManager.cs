using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridManager : MonoBehaviour
{
  public static GridManager Instance;

  [SerializeField] Map CurrentMap;

  [SerializeField] public int Width, Height;

  //TODO: add each type of tile here, move to themes when they are added
  [SerializeField] private Tile GrassTile, MountainTile, SpawnTile;

  [SerializeField] private Transform CameraTransform;
  [SerializeField] private Transform TilesParent;

  [Header("Terrain Generation")]
  [SerializeField] int RoomAmount;
  [SerializeField] int MaxRoomArea;

  private Dictionary<Vector2, Tile> Tiles;

  void Awake() {
    if(Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }

  //Map Generation / Spawning
  public void GenerateGrid() {
    Tiles = new Dictionary<Vector2, Tile>();

    CurrentMap = new Map(Width, Height, RoomAmount, MaxRoomArea);

    for(int x = 0; x < Width; x++) {
      for(int y = 0; y < Height; y++) {
        var toSpawn = GetTileToGenerate(x, y);

        var spawnedTile = Instantiate(toSpawn, new Vector3(x, y), Quaternion.identity, TilesParent);
        spawnedTile.name = $"Tile {x} {y}";
        spawnedTile.Init(x, y);
        Tiles[new Vector2(x, y)] = spawnedTile;
      }
    }


    CameraTransform.transform.position = new Vector3((float)Width / 2 - 0.5f, (float)Height / 2 - 0.5f, -10);
  }
  Tile GetTileToGenerate(int x, int y) {

    if(PointIsWithinHeroSpawn(x, y))
      return SpawnTile;

    var toSpawn = !CurrentMap.ImpassablePoints.Contains(new Vector2Int(x,y)) ? GrassTile : MountainTile;

    return toSpawn;
  }
  bool PointIsWithinHeroSpawn(int x, int y) {
    if(x <= CurrentMap.HeroSpawn.x + 1 && x >= CurrentMap.HeroSpawn.x - 1 && y <= CurrentMap.HeroSpawn.y + 1 && y >= CurrentMap.HeroSpawn.y - 1)
      return true;
    return false;
  }

  //Tile Getters
  public Tile GetPlayerSpawnTile() {
    return Tiles.Where(t => PointIsWithinHeroSpawn((int)t.Key.x, (int)t.Key.y) && t.Value.IsStandable).OrderBy(t => Random.value).First().Value;
  }
  public Tile GetEnemySpawnTile() {
    return Tiles.Where(t => !PointIsWithinHeroSpawn((int)t.Key.x, (int)t.Key.y) && t.Value.IsStandable).OrderBy(t => Random.value).First().Value;
  }
  public Tile GetTileAtPosition(Vector2 pos) {
    if(Tiles.TryGetValue(pos, out var tile)) return tile;
    return null;
  }
  public List<Tile> GetAdjacentTiles(Tile tile) {
    var adjacentTiles = new List<Tile>();

    if(tile.Position.x > 0)
      adjacentTiles.Add(GetTileAtPosition(new Vector2(tile.Position.x - 1, tile.Position.y)));
    if(tile.Position.x < Width - 1)
      adjacentTiles.Add(GetTileAtPosition(new Vector2(tile.Position.x + 1, tile.Position.y)));
    if(tile.Position.y > 0)
      adjacentTiles.Add(GetTileAtPosition(new Vector2(tile.Position.x, tile.Position.y - 1)));
    if(tile.Position.y < Height - 1)
      adjacentTiles.Add(GetTileAtPosition(new Vector2(tile.Position.x, tile.Position.y + 1)));
    return adjacentTiles;
  }

  //Based from floodfill
  public List<Tile> GetTilesWithinRange(Tile tile, int range, bool includeEnemies = false) {
    if(range == 0)
      return new List<Tile>();
    Queue<Tile> toCheck = new Queue<Tile>();
    List<Tile> tiles = new List<Tile>();
    Dictionary<Tile, int> tileCosts = new Dictionary<Tile, int>();

    toCheck.Enqueue(tile);
    tileCosts.Add(tile, 0);

    while(toCheck.Count > 0) {
      Tile curTile = toCheck.Dequeue();
      tileCosts.TryGetValue(curTile, out int curTileCost);

      tiles.Add(curTile);

      if(curTileCost >= range)
        continue;

      List<Tile> adjacentTiles = GetAdjacentTiles(curTile);
      foreach(Tile t in adjacentTiles) {
        if(tiles.Contains(t) || toCheck.Contains(t))
          continue;

        if(t.WalkCost == -1)
          continue;

        if(t.OccupiedUnit != null && t.OccupiedUnit != this && t.OccupiedUnit.Team != tile.OccupiedUnit.Team) {
          if(includeEnemies)
            tiles.Add(t);
          continue;
        }
        int newTileCost = t.WalkCost + curTileCost;
        if(!tileCosts.ContainsKey(t)) {
          tileCosts.Add(t, newTileCost);
          tiles.Add(t);
        }

        if(newTileCost < range)
          toCheck.Enqueue(t);
      }


    }
    return tiles;
  }

  public List<Vector2Int> GetAdjacentPositions(Vector2Int pos) {
    var adjacentPositions = new List<Vector2Int>();

    if(pos.x > 0)
      adjacentPositions.Add(new Vector2Int(pos.x - 1, pos.y));
    if(pos.x < Width - 1)
      adjacentPositions.Add(new Vector2Int(pos.x + 1, pos.y));
    if(pos.y > 0)
      adjacentPositions.Add(new Vector2Int(pos.x, pos.y - 1));
    if(pos.y < Height - 1)
      adjacentPositions.Add(new Vector2Int(pos.x, pos.y + 1));

    return adjacentPositions;
  }

  //Pathfinding

  /// <summary>
  /// Finds a path to endTile
  /// </summary>
  /// <param name="startTile"></param>
  /// <param name="endTile"></param>
  /// <param name="foundPath"></param>
  /// <returns>True if the path was found, false if there is no path</returns>
  public bool PathfindToTile(Tile startTile, Tile endTile, out Stack<Tile> foundPath) {

    foundPath = new Stack<Tile>();

    if(startTile == endTile)
      return true;


    List<Tile> toEvaluate = new List<Tile>();
    List<Tile> evaluated = new List<Tile>();
    toEvaluate.Add(startTile);


    while(toEvaluate.Count > 0) {
      Tile curTile = toEvaluate[0];
      for(int i = 1; i < toEvaluate.Count; i++) {
        var curData = toEvaluate[i].PathData;
        if(curData.fCost < curTile.PathData.fCost || curData.fCost == curTile.PathData.fCost && curData.gCost < curTile.PathData.gCost) {
          curTile = toEvaluate[i];
        }
      }
      toEvaluate.Remove(curTile);
      evaluated.Add(curTile);

      if(endTile == curTile) {
        foundPath = new Stack<Tile>();
        Tile loopBackTile = curTile;

        while(loopBackTile != startTile) {
          foundPath.Push(loopBackTile);
          loopBackTile = loopBackTile.PathData.PreviousTile;
        }
        return true;
      }

      foreach(Tile adjacent in GetAdjacentTiles(curTile)) {
        if(!adjacent.IsPassable(startTile.OccupiedUnit))
          continue;
        if(evaluated.Contains(adjacent))
          continue;

        int newMoveCost = curTile.PathData.gCost + GetEstimatedDistance(curTile, adjacent) + adjacent.WalkCost;
        if(!toEvaluate.Contains(adjacent) || newMoveCost < adjacent.PathData.gCost) {
          adjacent.PathData.gCost = newMoveCost;
          adjacent.PathData.hCost = GetEstimatedDistance(adjacent, endTile);
          adjacent.PathData.PreviousTile = curTile;

          if(!toEvaluate.Contains(adjacent))
            toEvaluate.Add(adjacent);
        }

      }
    }

    return false;
  }
  int GetEstimatedDistance(Tile startTile, Tile targetTile) {
    int y = Mathf.Abs(startTile.Position.y - targetTile.Position.y);
    int x = Mathf.Abs(startTile.Position.x - targetTile.Position.x);
    return x + y;
  }

  public int DistanceBetween(Tile startTile, Tile endTile, out Stack<Tile> path) {
    if(PathfindToTile(startTile, endTile, out path)) {
      Stack<Tile> p = new Stack<Tile>();

      foreach(Tile t in path) {
        p.Push(t);
      }


      int distance = 0;
      while(p.Count > 0) {
        distance += p.Pop().WalkCost;
      }
      return distance;
    }
    path = new Stack<Tile>();
    return -1;
  }

  public Tile TraversePath(Stack<Tile> path, int distance) {
    Tile tile = null;
    int distanceR = distance;
    while(path.Count > 0 && distanceR > 0) {
      Tile curTile = path.Pop();
      distanceR -= curTile.WalkCost;
      if(distanceR >= 0)
        tile = curTile;
    }
    return tile;
  }


  public Tile GetClosestNeighborOfTile(Tile startTile, Tile checkTile, int range = 1) {
    List<Tile> neighbors = GetTilesWithinRange(checkTile, range, true);

    if(neighbors.Contains(startTile))
      return startTile;

    int closestDistance = int.MaxValue;
    Tile closestTile = null;

    foreach(Tile t in neighbors) {
      if(!t.IsStandable && t.OccupiedUnit != startTile.OccupiedUnit)
        continue;
      if(PathfindToTile(startTile, t, out Stack<Tile> foundPath)) {
        int newDist = foundPath.Count;
        if(newDist < closestDistance) {
          closestDistance = newDist;
          closestTile = t;
        }
      }
    }
    return closestTile;

  }
}
