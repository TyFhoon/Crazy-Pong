using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PointScore : MonoBehaviour
{
    private BoxCollider2D bc;

    public GameObject leftPaddle;
    public GameObject rightPaddle;

    private int LeftScore;
    private int RightScore;

    public TMP_Text LeftTextScore;
    public TMP_Text RightTextScore;

    // 0 --> Left Text 1 | 1 --> Left Text 2 | 2 --> Right Text 1 | 3 --> Right Text 2
    public TMP_Text[] TextScorePoint = new TMP_Text[4];
    // 0 --> Left Text 1 | 1 --> Left Text 2 | 2 --> Right Text 1 | 3 --> Right Text 2
    public TMP_Text[] TextWin = new TMP_Text[4];

    //Shows the text and 
    public void ShowText(TMP_Text Text1, TMP_Text Text2)
    {
        Time.timeScale = 0f;

        Text1.gameObject.SetActive(true);
        Text2.gameObject.SetActive(true);

        DisapearIn = Time.unscaledTime + AppearIn;
    }

    //Resets paddles
    private void ResetPaddle()
    {
        leftPaddle.transform.position = new Vector3(-70f, 0f, 0f);
        rightPaddle.transform.position = new Vector3(70f, 0f, 0f);
    }

    //Set score for the start of game
    void Start()
    {
        LeftScore = 0;
        RightScore = 0;
    }

    void Update()
    {
        //Checks if any text is active for scroing a point
        for (int i = 0; i < TextScorePoint.Length; i++)
        {
            if ((TextScorePoint[i].gameObject.activeSelf == true) && (Time.unscaledTime >= DisapearIn))
            {
                TextScorePoint[i].gameObject.SetActive(false);
                Time.timeScale = 1f;
            }
        }
        //Checks if win text is active
        for(int i = 0; i < TextWin.Length; i++)
        {
            if ((TextWin[i].gameObject.activeSelf == true) && (Time.unscaledTime >= DisapearIn))
            {
                TextWin[i].gameObject.SetActive(false);
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    //counts the time
    private float AppearIn = 3f;
    private float DisapearIn;
    //Checks if the left or right wall is hit and updates score
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("WallLeft"))
        {
            //Adds point
            RightScore++;
            RightTextScore.text = RightScore.ToString();

            //Shows who scored or won
            if (RightScore < 5)
            {
                //Reset ball position
                transform.position = Vector3.zero;
                ShowText(TextScorePoint[2] , TextScorePoint[3]);
                ResetPaddle();
            }
            else if (RightScore == 5)
            {
                transform.position = Vector3.zero;
                ShowText(TextWin[2], TextWin[3]);
            }
        }
        else if (col.gameObject.CompareTag("WallRight"))
        {
            //Adds point
            LeftScore++;
            LeftTextScore.text = LeftScore.ToString();

            //Shows who scored or won
            if (LeftScore < 5)
            {
                transform.position = Vector3.zero;
                ShowText(TextScorePoint[0], TextScorePoint[1]);
                ResetPaddle();
            }
            else if (LeftScore == 5)
            {
                transform.position = Vector3.zero;
                ShowText(TextWin[0], TextWin[1]);
            }

        }
    }
}
