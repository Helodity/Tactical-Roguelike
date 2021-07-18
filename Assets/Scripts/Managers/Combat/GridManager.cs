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

  public Tile GetTileToGenerate(int x, int y) {

    if(PointIsWithinHeroSpawn(x, y))
      return SpawnTile;

    var toSpawn = !CurrentMap.ImpassablePositions.Contains(new Vector2Int(x,y)) ? GrassTile : MountainTile;

    return toSpawn;
  }
  public bool PointIsWithinHeroSpawn(int x, int y) {
    if(x <= CurrentMap.HeroSpawn.x + 1 && x >= CurrentMap.HeroSpawn.x - 1 && y <= CurrentMap.HeroSpawn.y + 1 && y >= CurrentMap.HeroSpawn.y - 1)
      return true;
    return false;
  }
  public Tile GetPlayerSpawnTile() {
    return Tiles.Where(t => PointIsWithinHeroSpawn((int)t.Key.x, (int)t.Key.y) && t.Value.IsWalkable).OrderBy(t => Random.value).First().Value;
  }
  public Tile GetEnemySpawnTile() {
    return Tiles.Where(t => !PointIsWithinHeroSpawn((int)t.Key.x, (int)t.Key.y) && t.Value.IsWalkable).OrderBy(t => Random.value).First().Value;
  }
  List<Vector2Int> GenerateRooms() {
    List<Vector2Int> output = new List<Vector2Int>();
    List<Vector2Int> roomCenters = new List<Vector2Int>();
    for(int roomNum = 0; roomNum < RoomAmount; roomNum++) {
      Vector2Int curCenter = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
      roomCenters.Add(curCenter);

      List<Vector2Int> curRoom = new List<Vector2Int>();
      curRoom.Add(curCenter);

      for(int i = 0; i < MaxRoomArea; i++) {
        Vector2Int selectedTile = curRoom.OrderBy(t => Random.value).First();
        Vector2Int newTile = GetAdjacentPositions(selectedTile).OrderBy(t => Random.value).First();

        if(output.Contains(newTile) || curRoom.Contains(newTile))
          continue;

        if(newTile != null)
          curRoom.Add(newTile);
      }

      foreach(Vector2Int pos in curRoom) {
        if(!output.Contains(pos))
          output.Add(pos);
      }

    }
    return output;
  }

  //Tile Getters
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

  //Returns All tiles that can be reached from this point
  public List<Vector2Int> GetReachablePositions(Vector2Int pos) {
    Queue<Vector2Int> toCheck = new Queue<Vector2Int>();
    List<Vector2Int> positions = new List<Vector2Int>();

    toCheck.Enqueue(pos);

    while(toCheck.Count > 0) {
      Vector2Int curPos = toCheck.Dequeue();

      positions.Add(curPos);

      List<Vector2Int> adjacentTiles = GetAdjacentPositions(curPos);
      foreach(Vector2Int p in adjacentTiles) {
        if(positions.Contains(p) || toCheck.Contains(p))
          continue;
        
        if(CurrentMap.ImpassablePositions.Contains(p))
          continue;

        toCheck.Enqueue(p);
      }


    }
    return positions;
  }
  public List<Tile> FloodFill(Tile tile) {
    Queue<Tile> toCheck = new Queue<Tile>();
    List<Tile> tiles = new List<Tile>();

    toCheck.Enqueue(tile);

    while(toCheck.Count > 0) {
      Tile curTile = toCheck.Dequeue();

      tiles.Add(curTile);

      List<Tile> adjacentTiles = GetAdjacentTiles(curTile);
      foreach(Tile t in adjacentTiles) {
        if(tiles.Contains(t) || toCheck.Contains(t))
          continue;

        if(t.WalkCost == -1)
          continue;

        toCheck.Enqueue(t);
      }


    }
    return tiles;
  }

  //Modified version of FloodFill(), but with a range
  public List<Tile> GetTilesWithinRange(Tile tile, int range, bool includeEnemies = false) {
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
        if(!adjacent.IsWalkable)
          continue;
        if(evaluated.Contains(adjacent))
          continue;

        int newMoveCost = curTile.PathData.gCost + GetDistanceBetweenTiles(curTile, adjacent) + adjacent.WalkCost;
        if(!toEvaluate.Contains(adjacent) || newMoveCost < adjacent.PathData.gCost) {
          adjacent.PathData.gCost = newMoveCost;
          adjacent.PathData.hCost = GetDistanceBetweenTiles(adjacent, endTile);
          adjacent.PathData.PreviousTile = curTile;

          if(!toEvaluate.Contains(adjacent))
            toEvaluate.Add(adjacent);
        }

      }
    }

    return false;
  }
  public int GetDistanceBetweenTiles(Tile startTile, Tile targetTile) {
    int y = Mathf.Abs(startTile.Position.y - targetTile.Position.y);
    int x = Mathf.Abs(startTile.Position.x - targetTile.Position.x);
    return x + y;
  }
  public Tile GetClosestNeighborOfTile(Tile startTile, Tile checkTile, int range = 1) {

    List<Tile> neighbors = GetTilesWithinRange(checkTile, range, true);

    if(neighbors.Contains(startTile))
      return startTile;

    int closestDistance = int.MaxValue;
    Tile closestTile = null;

    foreach(Tile t in neighbors) {
      if(!t.IsWalkable && t.OccupiedUnit != startTile.OccupiedUnit)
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
