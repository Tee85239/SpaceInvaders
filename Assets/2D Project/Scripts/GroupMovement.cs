using System.Collections;
using UnityEngine;

public class GroupMovement : MonoBehaviour
{
    [SerializeField]
    private float delayTime = 1f;
    private float moveAmount = 1f;
    private bool hasCollided = false;
    [SerializeField]
    private float speed = 100f;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveEnemies();
        InvokeRepeating("moveEnemies", 4f,speed);
       
        
        
    }

    // Update is called once per frame
    private void Update()
    {
     
    }


    void moveEnemies()
    {
        Vector3 pos = transform.position;
        pos += new Vector3(moveAmount, 0, 0);
        transform.position = pos;
    }

    public void ChangeMovement()
    {
      
        
            hasCollided = true;
            Invoke("collidedReset", 2f);
            moveAmount *= -1f;

            Vector3 pos = transform.position;
            pos += new Vector3(0f, moveAmount, 0f);
            transform.position = pos;
        
        
    }

    private void collidedReset()
    {
        hasCollided = false;
    }


}
