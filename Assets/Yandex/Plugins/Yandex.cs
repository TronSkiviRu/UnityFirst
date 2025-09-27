using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Yandex : MonoBehaviour
{
    [DllImport("__Internal")] // это особая конструкция которая позволит открыть файл JS
    private static extern void Hello(); // найдет функцию из этого файла

    [DllImport("__Internal")] // это особая конструкция которая позволит открыть файл JS
    private static extern void GivePlayerData(); // найдет функцию из этого файла

    [SerializeField] TextMeshProUGUI _nametext;
    [SerializeField] RawImage _photo;
    public void HelloButton()
    {
        GivePlayerData();
    }

    public void SetName(string name)
    {
        _nametext.text = name;
    }
    public void SetPhoto(string url)
    {
        StartCoroutine(DownloadImage(url));
    }
    IEnumerator DownloadImage(string mediaUrl) // эта сложная конструкция прописанная ниже и немного выше, запросит инфу и подождет результат
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(mediaUrl);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            Debug.Log(request.error);
        else
            _photo.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
    }
}
