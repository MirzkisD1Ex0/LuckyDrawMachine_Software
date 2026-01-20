using System.Collections;
using System.Collections.Generic;
using System.IO;
using ToneTuneToolkit.Common;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundImageManager : SingletonMaster<BackgroundImageManager>
{
  [SerializeField] private Image imageBGI;

  [SerializeField] private Vector2 screenSize;
  private string screensizePath = Application.streamingAssetsPath + "/ScreenSize.txt";
  private string bgiPath = Application.streamingAssetsPath + "/BGI.png";

  // ==================================================

  public void Init()
  {
    LoadScreenSize();
    imageBGI.sprite = LoadSprite();
    // imageBGI.SetNativeSize();
    imageBGI.rectTransform.sizeDelta = screenSize;
  }

  // ==================================================

  /// <summary>
  /// 读取屏幕宽高
  /// </summary>
  private void LoadScreenSize()
  {
    if (!File.Exists(screensizePath)) { return; }

    string[] lines = File.ReadAllLines(screensizePath);
    screenSize.x = int.Parse(lines[0].Trim());
    screenSize.y = int.Parse(lines[1].Trim());
  }



  private Sprite LoadSprite()
  {
    if (!File.Exists(bgiPath)) { return null; }

    byte[] fileData = File.ReadAllBytes(bgiPath);
    Texture2D texture = new Texture2D(2, 2);

    if (texture.LoadImage(fileData))
    {
      Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
      return newSprite;
    }

    return null;
  }
}