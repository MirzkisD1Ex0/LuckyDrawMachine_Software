using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

  private void Start() => Init();

  // ==================================================

  public void Init()
  {
    UIManager.Instance.Init();
    SoundManager.Instance.Init();

    NameListManager.Instance.Init(); // 必须在DrawManager之前
    DrawManager.Instance.Init();
  }

  // ==================================================

  private int quitIndex = 0;
  public void Quit()
  {
    quitIndex++;
    if (quitIndex >= 2)
    {
#if UNITY_EDITOR
      UnityEditor.EditorApplication.isPlaying = false;
#else
      Application.Quit();
#endif
    }
  }
}