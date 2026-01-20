using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

  private void Start() => Init();

  // ==================================================

  public void Init()
  {
    BackgroundImageManager.Instance.Init();
    SoundManager.Instance.Init();

    NameListManager.Instance.Init(); // 必须在DrawManager之前
    DrawManager.Instance.Init();
  }

}