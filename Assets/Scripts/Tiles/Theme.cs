using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Theme", menuName = "New Theme")]
public class Theme : ScriptableObject
{
  [SerializeField] public Tile BasicTile, ImpassableTile, SpawnTile;
}
