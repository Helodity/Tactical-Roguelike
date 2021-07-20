using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ListExtensions {
  public static T GetRandomItem<T>(this List<T> ts) {
    return ts.OrderBy(t => Random.value).First();
  }
  public static T GetRandomItem<T>(this IEnumerable<T> ts) {
    return ts.OrderBy(t => Random.value).First();
  }
}
