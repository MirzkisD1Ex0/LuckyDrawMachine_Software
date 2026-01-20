using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;
using System;

public class ReadmeSpawner : IPostprocessBuildWithReport
{
  private string ReadmeContent =

$@"鸭豚家抽奖程序使用说明
程序生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}
==================================================
使用说明：
1. 按下【空格键】开始滚动名单。
2. 再次按下【空格键】停止滚动并抽取中奖者。
3. 点击右上角齿轮后可配置背景图片、音乐及抽奖者名单，资源更替完成后点击刷新图标以更新。
4. 点击左上角关闭按钮可关闭程序。
==================================================

手动配置文件所在目录：
..\LuckyDrawMachine\LuckyDrawMachine_Data\StreamingAssets\

NameList.txt
抽奖参与者名单
需要换行分割

BGI.png
背景图片

BGM.mp3
背景音乐

ScreenSize.txt
第一行为屏幕宽度
第二行为屏幕高度

NameColor.txt
用于改变名字的颜色
从第一行至第四行分别为RGBA，值为0到255

本程序基于GNU GPLv3协议开源，欢迎访问以下地址获取源代码：
https://github.com/MirzkisD1Ex0/LuckyDrawMachine_Software";

  // ==================================================

  public int callbackOrder => 0;

  public void OnPostprocessBuild(BuildReport report)
  {
    string buildPath = report.summary.outputPath;
    string rootDirectory = Path.GetDirectoryName(buildPath);

    if (string.IsNullOrEmpty(rootDirectory)) { return; }

    string filePath = Path.Combine(rootDirectory, "readme.txt");

    try { File.WriteAllText(filePath, ReadmeContent); }
    catch (Exception e) { }
  }
}