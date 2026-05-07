using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class ScoreController : MonoBehaviour
{
    private int score = 0;
    private int stack = 0;
    private bool scoreRocks;
    private bool scoreLanterns;
    private SceneChange sc;

    public TMP_Text ScoreText;

    IEnumerator TimeToReset()
    {
        yield return new WaitForSeconds(5f);
        sc.ChangeScene("EndingScene");
    }

    void Start()
    {
        sc = GetComponent<SceneChange>();
        scoreRocks = true;
        scoreLanterns = true;
    }

    void Update()
    {
        ScoreText.text = $"Lanterns Floated: {score}/5";
    }

    /**
     * I changed the lanterns' addScore method from their personal one to this one.
     * Kind of clunky to have all these methods, so I apologize.
     */
    public void addScore()
    {
        score = score + 1;
        Debug.Log("Added 1 to score\nCurrent Score:" + score);
    }

    public void addScoreRocks()
    {
        if (scoreRocks == true)
        {
            score = score + 1;
            Debug.Log("Added 1 to score\nCurrent Score:" + score);
            scoreRocks = false;
        }
    }

    public void addScoreLanterns()
    {
        if (scoreLanterns == true)
        {
            score = score + 1;
            Debug.Log("Added 1 to score\nCurrent Score:" + score);
            scoreLanterns = false;
        }
    }

    // Use these methods for the rocks, along with "stack."
    public int getStack()
    {
        return stack;
    }

    public void setStack(int n)
    {
        stack = n;
    }
}