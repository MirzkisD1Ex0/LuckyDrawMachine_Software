using System.Collections;
using System.Collections.Generic;
using System.IO;
using ToneTuneToolkit.Common;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : SingletonMaster<UIManager>
{
  [SerializeField] private Image imageBGI;
  [SerializeField] private Vector2 screenSize;
  [Space(20)]
  [SerializeField] private Text textName;

  private string screensizePath = Application.streamingAssetsPath + "/ScreenSize.txt";
  private string namecolorPath = Application.streamingAssetsPath + "/NameColor.txt";
  private string bgiPath = Application.streamingAssetsPath + "/BGI.png";

  // ==================================================

  public void Init()
  {
    LoadScreenSize();
    imageBGI.sprite = LoadSprite();
    // imageBGI.SetNativeSize();
    imageBGI.rectTransform.sizeDelta = screenSize;

    LoadNameColor();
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

  // ==================================================

  private void LoadNameColor()
  {
    if (!File.Exists(namecolorPath)) { return; }
    string[] lines = File.ReadAllLines(namecolorPath);
    ColorUtility.TryParseHtmlString(lines[0].Trim(), out Color color);
    Color32 color32 = new Color32(byte.Parse(lines[0].Trim()), byte.Parse(lines[1].Trim()), byte.Parse(lines[2].Trim()), byte.Parse(lines[3].Trim()));
    textName.color = color32;
  }
}