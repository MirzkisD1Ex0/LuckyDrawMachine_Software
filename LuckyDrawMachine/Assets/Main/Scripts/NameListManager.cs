using System.Collections;
using System.Collections.Generic;
using System.IO;
using ToneTuneToolkit.Common;
using UnityEngine;

public class NameListManager : SingletonMaster<NameListManager>
{
  [SerializeField] private List<string> nameList = new List<string>();
  public List<string> NameList => nameList;

  private string namelistPath = Application.streamingAssetsPath + "/NameList.txt";

  // ==================================================

  public void Init()
  {
    LoadGuestList();
  }

  // ==================================================

  private void LoadGuestList()
  {
    if (!File.Exists(namelistPath)) { return; }

    nameList.Clear();
    string[] lines = File.ReadAllLines(namelistPath);
    foreach (string line in lines)
    {
      if (!string.IsNullOrWhiteSpace(line))
      {
        nameList.Add(line.Trim());
      }
    }
  }

  // ==================================================

  /// <summary>
  /// 移除某个名字
  /// </summary>
  /// <param name="name"></param>
  public void RemoveName(string name)
  {
    nameList.Remove(name);
  }
}