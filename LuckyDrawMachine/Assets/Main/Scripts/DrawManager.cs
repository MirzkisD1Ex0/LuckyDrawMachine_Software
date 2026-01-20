using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Linq;
using System;
using ToneTuneToolkit.Common;

public class DrawManager : SingletonMaster<DrawManager>
{
  [SerializeField] private Text textName;
  [SerializeField] private List<string> nameList;

  private bool isDrawing = false;
  private bool isLooping = false;
  private int tempIndex = 0;

  private Tween drawTween;

  // ==================================================

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Space))
    {
      if (!isDrawing) { StartLooping(); }
      else if (isLooping) { StopLooping(); }
    }
  }

  // ==================================================

  public void Init()
  {
    nameList = NameListManager.Instance.NameList.ToList();
  }

  // ==================================================

  private void StartLooping()
  {
    if (nameList.Count == 0) { return; }

    isDrawing = true;
    isLooping = true;

    // 创建一个无限循环的线性动画，让 tempIndex 不断增加
    // 这里的速度（0.5秒滚完一轮）可以根据需要调整
    drawTween = DOTween.To(() => tempIndex, x => tempIndex = x, tempIndex + nameList.Count, 1f)
      .OnUpdate(() =>
      {
        int currentIndex = tempIndex % nameList.Count;
        textName.text = nameList[currentIndex];
      })
      .SetEase(Ease.Linear) // 匀速滚动
      .SetLoops(-1, LoopType.Incremental); // 无限循环，增量模式

    SoundManager.Instance.PlayBGM();
  }

  private void StopLooping()
  {
    isLooping = false;
    isDrawing = false;

    drawTween.Kill();

    if (nameList.Count == 0) { return; }


    int luckyIndex = UnityEngine.Random.Range(0, nameList.Count);
    string winner = nameList[luckyIndex];

    textName.text = winner;

    nameList.RemoveAt(luckyIndex);

    SoundManager.Instance.StopBGM();
    Debug.Log($"[抽奖结束] 中奖者：{winner}，剩余人数：{nameList.Count}");

    tempIndex = luckyIndex;
  }
}