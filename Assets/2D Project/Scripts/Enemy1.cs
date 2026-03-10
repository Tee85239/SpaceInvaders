using JetBrains.Annotations;
using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using static Enemy;

public class Enemy1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool hitWall;
    private float direction = 1f;
    int hp = 10;
    public event EventHandler<onEnemyKill> onKill;
    public int points = 50;
    [SerializeField]
    private float speed = 3f;
    public int randNum;
    private float bulletTime = 3f;
    public GameObject enemyBullet;
    public AudioScript script;
    void Start()
    {
        randNum = UnityEngine.Random.Range(1, 10);
    }
    Vector2 velocity = new Vector2(1f, 0);
    // Update is called once per frame

    public class onEnemyKill : EventArgs
    {
        public int Points { get; set; }
    }
    void Update()
    {
        

        transform.position += (Vector3)(velocity * Time.deltaTime * direction * speed);

        float wallCheck = transform.position.x;
        if (wallCheck <= -8f || wallCheck >= 8f)
        {
            hitWall = true;
            

        }

        if (hitWall)
        {
            hitWall = false;
            direction *= -1;
        }

        bulletTime -= Time.deltaTime;
        if (bulletTime <= 0)
        {
            bulletTime = 2f;
            float ifShot = UnityEngine.Random.Range(0, randNum);
            if (ifShot == 1)
            {
                GameObject shot = Instantiate(enemyBullet, gameObject.transform.position, Quaternion.identity);
                script.playEnemyShoot();
                Destroy(shot, 2f);
                
            }
        }


    }


    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Bullet"))
        {
            hp -= 1;
            Destroy(collision.gameObject);

            if (hp <= 0)
            {
                
                onKill?.Invoke(this, new onEnemyKill { Points = points });

                GetComponent<Animator>().SetTrigger("trigger1");
               // Destroy(gameObject);

            }

        }

       


    }

    public void destroySelf()
    {
        script.playEnemydeath();
        Destroy(gameObject);
    }



}
