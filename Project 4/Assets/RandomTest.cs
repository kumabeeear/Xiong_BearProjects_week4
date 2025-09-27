using UnityEngine;
using System.Collections.Generic;
using TMPro;
using NUnit.Framework.Interfaces;

public class RandomTest : MonoBehaviour
{
    public TMP_Text dispayText;
    public List<string> Results;

    public void NewMessage()
    {
        dispayText.text = Results[Random.Range(0, Results.Count)];
    }

}

