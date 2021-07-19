using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class Map {
  public int Width;
  public int Height;

  public List<Vector2Int> ImpassablePoints;
  public Vector2Int HeroSpawn;

  public Theme Theme;

  public Map(int width, int height, int rooms, int maxRoomSize) {
    Width = width;
    Height = height;
    HeroSpawn = new Vector2Int(Random.Range(1, Width - 1), Random.Range(1, Height - 1));
    ImpassablePoints = new List<Vector2Int>();
    Theme = GridManager.Instance.UsableThemes.OrderBy(r => Random.value).First();
    GenerateMap(rooms, maxRoomSize);
  }

  //Bro perlin noise has no reason to work worse than this, surely i can do some scale shit to get a similar thing to this???
  void GenerateMap(int roomAmt, int maxRoomSize) {
    //Generate the "rooms"
    List<Vector2Int> roomCenters = new List<Vector2Int>();
    for(int roomNum = 0; roomNum < roomAmt; roomNum++) {
      Vector2Int curCenter = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));

      roomCenters.Add(curCenter);

      List<Vector2Int> curRoom = new List<Vector2Int>();
      curRoom.Add(curCenter);

      for(int i = 0; i < maxRoomSize; i++) {
        Vector2Int selectedTile = curRoom.OrderBy(t => Random.value).First();
        Vector2Int newTile = GridManager.Instance.GetAdjacentPositions(selectedTile).OrderBy(t => Random.value).First();

        if(ImpassablePoints.Contains(newTile) || curRoom.Contains(newTile))
          continue;

        if(newTile != null)
          curRoom.Add(newTile);
      }

      foreach(Vector2Int pos in curRoom) {
        if(!ImpassablePoints.Contains(pos))
          ImpassablePoints.Add(pos);
      }

    }

    while(ImpassablePoints.Contains(HeroSpawn))
      HeroSpawn = new Vector2Int(Random.Range(1, Width - 1), Random.Range(1, Height - 1));

    //Add any tiles that can't be reached
    List<Vector2Int> accessiblePoints = GetReachablePositions(HeroSpawn);

    for(int x = 0; x < Width; x++) {
      for(int y = 0; y < Height; y++) {
        Vector2Int point = new Vector2Int(x, y);
        if(!accessiblePoints.Contains(point) && !ImpassablePoints.Contains(point))
          ImpassablePoints.Add(point);
      }
    }
  }
  public bool PointIsWithinHeroSpawn(Vector2Int point) {
    if(point.x <= HeroSpawn.x + 1 && point.x >= HeroSpawn.x - 1 && point.y <= HeroSpawn.y + 1 && point.y >= HeroSpawn.y - 1)
      return true;
    return false;
  }
  public bool PointIsWithinHeroSpawn(int x, int y) {
    return PointIsWithinHeroSpawn(new Vector2Int(x, y));
  }

  public List<Vector2Int> GetReachablePositions(Vector2Int pos) {
    Queue<Vector2Int> toCheck = new Queue<Vector2Int>();
    List<Vector2Int> positions = new List<Vector2Int>();

    toCheck.Enqueue(pos);

    while(toCheck.Count > 0) {
      Vector2Int curPos = toCheck.Dequeue();

      positions.Add(curPos);

      List<Vector2Int> adjacentTiles = GridManager.Instance.GetAdjacentPositions(curPos);
      foreach(Vector2Int p in adjacentTiles) {
        if(positions.Contains(p) || toCheck.Contains(p))
          continue;

        if(ImpassablePoints.Contains(p))
          continue;

        toCheck.Enqueue(p);
      }
    }
    return positions;
  }
}
