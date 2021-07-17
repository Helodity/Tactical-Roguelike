using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit",menuName = "New Unit")]
public class ScriptableUnit : ScriptableObject
{
  public string Name;
  public int MoveSpeed;
  public int AttackRange;
  public Sprite Sprite;


  public Team Team;
}
public enum Team {
  Player,
  Enemy1,
  Enemy2
}
