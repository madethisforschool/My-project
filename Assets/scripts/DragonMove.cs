using UnityEngine;

public class DragonMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public float speed = 5;
    public bool goingUP = true;
    //rat//fireball//rwj timers
    private float ratWait = 1, fireballWait = 2, rwjWait = 5;
   
    private float ratTimer = 0, fireballTimer = 0, rwjTimer = 0;
    public GameObject rat;
    public GameObject fireball;
    public GameObject rwj;
    void Update()
    {
        //spawning
        ratTimer += Time.deltaTime;
        fireballTimer += Time.deltaTime;
        rwjTimer += Time.deltaTime;

        if (ratTimer > ratWait)
        {
            Instantiate(rat, transform.position, Quaternion.identity);
            ratTimer = 0;
            ratWait = Random.Range(1f, 2f);
        }
        if (fireballTimer > fireballWait)
        {
            Instantiate(fireball, transform.position, Quaternion.identity);
            fireballTimer = 0;
            fireballWait = Random.Range(2f, 3f);
        }
        if (rwjTimer > rwjWait)
        {
            Instantiate(rwj, transform.position, Quaternion.identity);
            rwjTimer = 0;
            rwjWait = Random.Range(3f, 4f);
        }
            transform.Translate(transform.up * speed * Time.deltaTime);

        if (transform.position.y > 4 && goingUP == true)
        {
            goingUP = false;
            speed *= -1;
        }
        transform.Translate(transform.up * speed * Time.deltaTime);

        if (transform.position.y < -4 && goingUP == false)
        {
            goingUP = true;
            speed *= -1;
        }
    }
}
