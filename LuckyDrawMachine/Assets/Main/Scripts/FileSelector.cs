using UnityEngine;
using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

public class FileSelector : MonoBehaviour
{
  private string StreamingAssetsPath => UnityEngine.Application.streamingAssetsPath;

  // ==================================================

  /// <summary>
  /// 选择背景图片
  /// </summary>
  public void SelectAndSaveImage()
  {
    string path = OpenFileBrowser("选择背景图片", "PNG Files (*.png)|*.png|All Files (*.*)|*.*");
    if (!string.IsNullOrEmpty(path)) { SaveFileToStreamingAssets(path, "BGI.png"); }
  }

  /// <summary>
  /// 选择背景音乐
  /// </summary>
  public void SelectAndSaveAudio()
  {
    string path = OpenFileBrowser("选择背景音乐", "MP3 Files (*.mp3)|*.mp3|All Files (*.*)|*.*");
    if (!string.IsNullOrEmpty(path))
    {
      SoundManager.Instance.ReleaseBGM();
      SaveFileToStreamingAssets(path, "BGM.mp3");
    }
  }

  /// <summary>
  /// 选择名单
  /// </summary>
  public void SelectAndSaveNameList()
  {
    string path = OpenFileBrowser("选择名单", "TXT Files (*.txt)|*.txt|All Files (*.*)|*.*");
    if (!string.IsNullOrEmpty(path)) { SaveFileToStreamingAssets(path, "NameList.txt"); }
  }

  // ==================================================

  /// <summary>
  /// 打开文件浏览器
  /// </summary>
  /// <param name="title"></param>
  /// <param name="filter"></param>
  /// <returns></returns>
  private string OpenFileBrowser(string title, string filter)
  {
    OpenFileDialog ofd = new OpenFileDialog();
    ofd.Title = title;
    ofd.Filter = filter;

    // 如果用户点击了确定
    if (ofd.ShowDialog() == DialogResult.OK)
    {
      return ofd.FileName;
    }
    return null;
  }

  /// <summary>
  /// 保存文件
  /// </summary>
  /// <param name="sourcePath"></param>
  /// <param name="targetName"></param>
  private void SaveFileToStreamingAssets(string sourcePath, string targetName)
  {
    try
    {
      string destinationPath = Path.Combine(StreamingAssetsPath, targetName);
      File.Copy(sourcePath, destinationPath, true);

// #if UNITY_EDITOR
//       UnityEditor.AssetDatabase.Refresh(); // 仅在编辑器下刷新资源
// #endif
    }
    catch (Exception e) { Debug.LogError(@$"{e}"); }
  }
}