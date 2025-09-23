using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using NUnit.Framework.Interfaces;

public class RandomTest : MonoBehaviour
{

    public TMP_Text displayText;
    public RawImage displayImage;
    public List<string> Results;
    public List<Texture> Images;

    public void NewMessage()
    {
        int randomIndex = Random.Range(0, Results.Count); // 随机索引

        displayText.text = Results[randomIndex]; // 显示随机文本
        displayImage.texture = Images[randomIndex]; // 显示对应图片
    }
}
