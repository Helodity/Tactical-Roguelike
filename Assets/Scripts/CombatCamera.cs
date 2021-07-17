using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatCamera : MonoBehaviour {
  
  Camera Cam;
  [SerializeField] float ScrollSpeed;
  [SerializeField] Vector2 CameraVerticalBounds;
  [SerializeField] Vector2 CameraHorizontalBounds;


  private void Awake() {
    Cam = Camera.main;
  }

  private void Start() {
    CameraVerticalBounds = new Vector2(0, GridManager.Instance.Height);
    CameraHorizontalBounds = new Vector2(0, GridManager.Instance.Width);
  }


  private void Update() {
    Vector3 newPos = ((Vector3)GetInput().normalized * ScrollSpeed * Time.deltaTime * Cam.orthographicSize) + transform.position;

    newPos.x = Mathf.Clamp(newPos.x, CameraHorizontalBounds.x, CameraHorizontalBounds.y);
    newPos.y = Mathf.Clamp(newPos.y, CameraVerticalBounds.x, CameraVerticalBounds.y);
    transform.position = newPos;

    //Cam.orthographicSize += Input.GetAxis("Mouse ScrollWheel") * -_ZoomSpeed;
    if(Cam.orthographicSize < 3) {
      Cam.orthographicSize = 3;
    }

    if(Cam.orthographicSize > 15) {
      Cam.orthographicSize = 15;
    }
  }
  Vector2 GetInput() {
    Vector2 input = Vector2.zero;
    if(Input.GetKey(KeyCode.W)) {
      input.y++;
    }
    if(Input.GetKey(KeyCode.A)) {
      input.x--;
    }
    if(Input.GetKey(KeyCode.S)) {
      input.y--;
    }
    if(Input.GetKey(KeyCode.D)) {
      input.x++;
    }

    return input;
  }
}
