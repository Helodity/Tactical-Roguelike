using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StateTracker : MonoBehaviour
{
  Text text;

  private void Awake() {
    text = GetComponent<Text>();
  }

  private void Update() {
    text.text = "State: " + CombatLoopHandler.Instance.CurrentState;
  }
}
