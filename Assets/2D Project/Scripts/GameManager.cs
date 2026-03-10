using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private float offsetHorizontal = 1.5f;
    [SerializeField]  
    private float offsetVerticle = -1.5f;
    [SerializeField] 
    GameObject enemy1;
    [SerializeField]
    Enemy1 enemy2;
    private float horizontalStart = -7f;
    private float verticleStart = 5f;
    private bool hasCollided = false;
    private float horizontalMove = 1f;
    private float verticalMove = -2f;
    private float leftWall = -8f;
    private float rightWall = 8f;
    [SerializeField]
    private float speed = 1f;
    public int score = 0;
    public TextMeshProUGUI scoreINT;
    [SerializeField] 
    private Enemy1[] enemies;
    public int highScore = 0;
    public TextMeshProUGUI highScoreText;
    public Sprite[] walkFrames;
    private SpriteRenderer sr;
    private int currentFrame = 0;



    void Start()
    {
        
        spawnEnemies();
        moveLoop();

       
        foreach (var e in enemies)
        {
            e.onKill += Enemy1_onKill;
        }
        
        
        updateHighscoreText();

    }

     void moveLoop()
    {
        CancelInvoke(nameof(moveEnemies));
        InvokeRepeating(nameof(moveEnemies), 0.5f, speed);
    }


    private void Enemy_onKill(object sender, Enemy.onEnemyKill e)
    {
        
        score += e.Points;
        speed -= 0.75f;
        speed = Mathf.Max(0.35f, speed - 0.75f);
        string appendZero = score.ToString("D4");
        
        
       
        
        scoreINT.text = "Score: " + appendZero;
        CheckHighscore();
        updateHighscoreText();
        if(score >= 500)
        {
            StartCoroutine(_loadCredits());

            IEnumerator _loadCredits()
            {
                SceneManager.LoadScene(3);
                yield return new WaitForSeconds(5f);
                SceneManager.LoadScene(0);

            }
        }
        moveLoop();
    }

    private void Enemy1_onKill(object obj, Enemy1.onEnemyKill e)
    {
        score += e.Points;
        string appendZero = score.ToString("D4");
        scoreINT.text = "Score: " + appendZero;
        CheckHighscore();
        updateHighscoreText();
        if(score >= 500)
        {
            StartCoroutine(_loadCredits());

            IEnumerator _loadCredits()
            {
                SceneManager.LoadScene(3);
                yield return new WaitForSeconds(5f);
                SceneManager.LoadScene(0);

            }

        }

        Debug.Log(score);
        
    }

    void spawnEnemies()
    {
        for (int i = 0; i < 2; i++) 
        { 
            for(int j = 0; j < 6; j++)
            {
                GameObject enemyGO = Instantiate(enemy1, new Vector3(horizontalStart + (j * offsetHorizontal), verticleStart + (i * offsetVerticle),0), Quaternion.identity);
                Enemy enemy = enemyGO.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.onKill += Enemy_onKill;
                }
               

            }
        }
    }

    

    void moveEnemies()
    {
        GameObject[] enemyGos = GameObject.FindGameObjectsWithTag("Enemy");
        hasCollided = false;
        foreach (var enemyGo in enemyGos)
        {

            float wallCheck = enemyGo.transform.position.x + horizontalMove;


            if (wallCheck <= leftWall || wallCheck >= rightWall)
            {
                hasCollided = true;
                break;
                
            }

        }


        if (hasCollided)
        {
            horizontalMove *= -1;
            foreach (var enemyGo in enemyGos)
            {
                
                enemyGo.transform.position +=  new Vector3(0f, verticalMove, 0f);
            }
        }
        else
        {
            foreach (var enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                enemy.transform.position += new Vector3(horizontalMove, 0f, 0f);

            }
        }

        stepAnimation(enemyGos);

    }

    
    void CheckHighscore()
    {
        if(score > PlayerPrefs.GetInt("High Score", 0))
        {
            PlayerPrefs.SetInt("High Score", score);
        }
    }
    
    void updateHighscoreText()
    {
        highScoreText.text = "Highscore: " + PlayerPrefs.GetInt("High Score", 0);
    }

    void stepAnimation(GameObject[] enemyGos)
    {
        currentFrame++;
        if (currentFrame >= walkFrames.Length)
        {
            currentFrame = 0;

        }
        foreach (var enemyGo in enemyGos)
        {
            SpriteRenderer sr = enemyGo.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = walkFrames[currentFrame];
            }
        }
       
    }

}

