using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class scorePoints : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    private void Start()
    {
        GameObject scoreOBJ = GameObject.FindWithTag("scoreManager");
        scoreManager = scoreOBJ.GetComponent<ScoreManager>();
    }

    void OnMouseDown()
    {
        if (CompareTag("1P"))
        {
            scoreManager.score += 1;
        }
        if (CompareTag("2P"))
        {
            scoreManager.score += 2;
        }
        if (CompareTag("3P"))
        {
            scoreManager.score += 3;
        }
        scoreManager.UpdateScore();
        Destroy(gameObject);
    }
}
