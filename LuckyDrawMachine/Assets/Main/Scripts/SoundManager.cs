using System.Collections;
using DG.Tweening;
using ToneTuneToolkit.Common;
using UnityEngine;
using UnityEngine.Networking;

public class SoundManager : SingletonMaster<SoundManager>
{
  [SerializeField] private AudioSource asBGM;

  private string bgmPath = Application.streamingAssetsPath + "/BGM.mp3";

  // ==================================================

  public void Init()
  {
    asBGM = GetComponent<AudioSource>();
    StartCoroutine(LoadBGM());
  }

  // ==================================================

  private IEnumerator LoadBGM()
  {
    using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(bgmPath, AudioType.MPEG))
    {
      yield return www.SendWebRequest();

      if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
      {
        Debug.LogError("音频加载失败: " + www.error);
        yield break;
      }

      AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
      asBGM.clip = clip;
    }
  }

  // ==================================================

  public void PlayBGM()
  {
    asBGM.Play();
    // asBGM.DOFade(1f, 2f);
  }

  public void StopBGM()
  {
    asBGM.Pause();
    // asBGM.DOFade(0f, 2f)
    //   .OnComplete(() =>
    //   {
    //     asBGM.Pause();
    //   });
  }

  // ==================================================

  public void ReleaseBGM()
  {
    asBGM.Stop();
    asBGM.clip = null;
  }

}