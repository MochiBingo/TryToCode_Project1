using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int score;
    [SerializeField]
    private TextMeshProUGUI scoretxt;
    private void Start()
    {
        scoretxt = FindObjectOfType<TextMeshProUGUI>();
    }
    public void UpdateScore()
    {
        scoretxt.text = "Score: " + score;
    }
}
