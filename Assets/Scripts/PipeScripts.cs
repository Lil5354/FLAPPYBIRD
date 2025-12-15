using UnityEngine;

public class PipeScripts : MonoBehaviour
{
    public float speed;
    //public float rotationSpeed = 10.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Rotate(0, 0, rotationSpeed);
        PipeMovement();
    }

    void PipeMovement()
    {
        if (BlueBird.isAlive)
        {
            Vector3 temp = transform.position;
            temp.x -= speed * Time.deltaTime;
            transform.position = temp;
        }

        //Vector3 temp = transform.position;
        //temp.y += speed * Time.deltaTime;
        //transform.position = temp;


    }

    private void OnTriggerEnter2D(Collider2D target)
    {
        if(target.tag == "Destroy")
        {
            Destroy(gameObject);
        }
    }
}
