using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ThemeLoader
{
  static List<Theme> LoadedThemes;

  public static List<Theme> GetThemes() {
    if(LoadedThemes != null)
      return LoadedThemes;
    return LoadThemes();
  }

  public static Theme GetRandomTheme() {
    return GetThemes().OrderBy(r => Random.value).First();
  }

  static List<Theme> LoadThemes() {
    return Resources.LoadAll<Theme>("Themes").ToList();
  }
}
