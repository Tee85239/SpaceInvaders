using Unity.VisualScripting;
using UnityEngine;
using System;


public class Enemy : MonoBehaviour

{
    [SerializeField]
    private float hp = 50;
   
    public GameObject enemyBullet;
    //public Transform shootOffsetTransform;
    public float bulletTime = 3f;
    public int randNum;
    public event EventHandler<onEnemyKill> onKill;
    [SerializeField]
    private int points = 10;
    public AudioScript script;




    public class onEnemyKill : EventArgs {
        public int Points { get; set; }
    }

    


    void Start()
    {

        randNum = UnityEngine.Random.Range(1, 10);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Bullet"))
        {
            hp -= 1;
            Destroy(collision.gameObject);

            if (hp <= 0)
            {
                Debug.Log("Ouch!");
               onKill?.Invoke(this, new onEnemyKill {Points = points});
                AudioScript.Instance.playEnemydeath();
                Destroy(gameObject);

            }
           
        }

    


    }


    private void Update()
    {

        bulletTime -= Time.deltaTime;
        if (bulletTime <= 0)
        {
            bulletTime = 2f;
           float ifShot = UnityEngine.Random.Range(0, randNum);
            if (ifShot == 1)
            {
                GameObject shot = Instantiate(enemyBullet, gameObject.transform.position, Quaternion.identity);
                AudioScript.Instance.playEnemyShoot();
                Destroy(shot, 2f);
            }
        }
    }

    
    
   

}
