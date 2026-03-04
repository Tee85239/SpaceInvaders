using UnityEngine;
using static Enemy;

public class Barrier : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Bullet") || collision.gameObject.CompareTag("BulletEnemy"))
        {
            
            Destroy(collision.gameObject);

           
            
                
               
                Destroy(gameObject);

            

        }




    }



}
