using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class Map {

  public int Width;
  public int Height;

  public List<Vector2Int> ImpassablePositions;

  public Vector2Int HeroSpawn;

  //TODO: Add map themes (Scriptable objects)
  //Theme Theme 

  public Map(int width, int height, int rooms, int maxRoomSize) {
    Width = width;
    Height = height;
    HeroSpawn = new Vector2Int(Random.Range(1, Width - 1), Random.Range(1, Height - 1));
    ImpassablePositions = new List<Vector2Int>();
    GenerateMap(rooms, maxRoomSize);
  }

  void GenerateMap(int roomAmt, int maxRoomSize) {

    List<Vector2Int> output = new List<Vector2Int>();
    List<Vector2Int> roomCenters = new List<Vector2Int>();
    for(int roomNum = 0; roomNum < roomAmt; roomNum++) {
      Vector2Int curCenter = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
      roomCenters.Add(curCenter);

      List<Vector2Int> curRoom = new List<Vector2Int>();
      curRoom.Add(curCenter);

      for(int i = 0; i < maxRoomSize; i++) {
        Vector2Int selectedTile = curRoom.OrderBy(t => Random.value).First();
        Vector2Int newTile = GridManager.Instance.GetAdjacentPositions(selectedTile).OrderBy(t => Random.value).First();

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
    ImpassablePositions = output;
  }
}
