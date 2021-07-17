using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicTile : Tile
{
  [SerializeField] private Color CheckerColor;

  protected override void InitRenderer() {
    bool isOffset = (Position.x + Position.y) % 2 == 1;
    Renderer.color = isOffset ? CheckerColor : BaseColor;
  }
}
