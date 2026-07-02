using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTarget : MonoBehaviour
{
    public float speed = 1;
    private bool noSPEED = true;
    [SerializeField] private ScoreManager scoreManager;

    [SerializeField]
    private GameObject target1;
    [SerializeField]
    private GameObject target2;
    [SerializeField]
    private GameObject target3;

    private void Start()
    {
        GameObject scoreOBJ = GameObject.FindWithTag("scoreManager");
        scoreManager = scoreOBJ.GetComponent<ScoreManager>();
        StartCoroutine(Spawn());
    }
    private void Update()
    {
        if (noSPEED == false)
        {
            if (scoreManager.score % 10 >= 0)
            {
                if (scoreManager.score % 10 <= 2)
                {
                    speed += 0.5f;
                    noSPEED = true;
                }
            }
        }
        else if (scoreManager.score % 10 != 0)
        {
            if (scoreManager.score % 10 >= 2)
            {
                noSPEED = false;
            }
        }

    }
    IEnumerator Spawn()
    {
        while (true)
        {
            GameObject targetChoice;
            Vector2 position = new Vector2(Random.Range(-9f, 9f), Random.Range(-5f, 5f));
            int choiceNum = Random.Range(1, 4);
            if (choiceNum == 1)
            {
                targetChoice = target1;
            }
            else if (choiceNum == 2)
            {
                targetChoice = target2;
            }
            else
            {
                targetChoice = target3;
            }

            GameObject TARGET = Instantiate(targetChoice, position, Quaternion.identity);
            yield return new WaitForSeconds(2.0f / speed);
            Destroy(TARGET, 3 / speed);
        }
    }
}
