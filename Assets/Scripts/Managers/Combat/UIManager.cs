using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
  public static UIManager Instance;

  [SerializeField] GameObject EndTurnButton;
  [Header("Turn Start Animation")]
  [SerializeField] Text TurnText;
  [SerializeField] Animation TurnStartAnim;



  private void Awake() {
    if(Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }


  public IEnumerator StartTurn(Team team) {
    yield return StartCoroutine(PlayTurnAnimation(team));
  }

  public IEnumerator PlayTurnAnimation(Team team) {
    while(TurnStartAnim.isPlaying)
      yield return null;
    switch(team) {
      case Team.Player:
        TurnText.text = "Player's turn";
        break;
      case Team.Enemy1:
      case Team.Enemy2:
        TurnText.text = "Enemy's turn";
        break;
    }
    TurnStartAnim.Play();
    if(team == Team.Player)
      while(TurnStartAnim.isPlaying)
        yield return null;
    EndTurnButton.SetActive(team == Team.Player);
    if(team != Team.Player)
      while(TurnStartAnim.isPlaying)
        yield return null;

  }
  public void PassPlayerTurn() {
    if(CombatLoopHandler.Instance.CurrentState != CombatState.PlayerTurn)
      return;
    CombatLoopHandler.Instance.SetCombatState(CombatState.EnemyTurn);
    UnitManager.Instance.SetSelectedUnit(null);
  }
}
