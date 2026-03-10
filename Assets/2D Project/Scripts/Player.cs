using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootOffsetTransform;
    [SerializeField]
    private float playerSpeed = 5f;

    [SerializeField]
    private float focusSpeed = 1f;
    [SerializeField]
    private float bulletSpawnRate = 0.65f;
    private float bulletTimer;
    public float hp = 3f;
    public AudioScript script;


    void Start()
    {
        // todo - get and cache animator
        bulletTimer = 0;
        DontDestroyOnLoad(gameObject);
       
    }

    //IEnumerator

    void Update()
    {

        Vector2 _velocity = Vector2.zero;



        if (Keyboard.current.leftArrowKey.isPressed)
        {
            _velocity.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            _velocity.x += 1f;
        }

        bool focusMode = Keyboard.current.shiftKey.isPressed;

        float speed = focusMode ? focusSpeed : playerSpeed;

        Vector3 pos = transform.position;
        pos += (Vector3)(_velocity * speed * Time.deltaTime);
        transform.position = pos;

        bulletTimer -= Time.deltaTime;

        
        while (Keyboard.current.spaceKey.isPressed && bulletTimer <= 0f)
        {
            bulletTimer = bulletSpawnRate;
           
            bulletSpawn();
            
           


        }

       


    }

    void  bulletSpawn()
    {
        

        GameObject shot = Instantiate(bulletPrefab, shootOffsetTransform.position, Quaternion.identity);
        script.playPlayerShoot();
        GetComponent<Animator>().SetTrigger("Shot Trigger");
        Destroy(shot, 2f);
        //Debug.Log("Bang!");

        // todo - destroy the bullet after 3 seconds
        // todo - trigger shoot animation


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BulletEnemy"))
        {
            hp -= 1;
            Destroy(collision.gameObject);

            if (hp <= 0)
            {

                GetComponent<Animator>().SetTrigger("Death Trigger");
               
               

            }
            print(hp);
        }



    }

    public void destroySelf()
    {
        script.playPlayerdeath();
        
       
        StartCoroutine(_loadCredits());
        
       

        IEnumerator _loadCredits()
        {
          //  yield return new WaitForSeconds(3f);   
            SceneManager.LoadScene(3);            
            yield return new WaitForSeconds(5f);  
            SceneManager.LoadScene(0);
            Destroy(gameObject);

        }
       
    }
}
