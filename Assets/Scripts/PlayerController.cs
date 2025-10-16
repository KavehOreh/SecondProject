using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool gameOver;
    public int speed = 20;
    public float horizontal;
    public float vertical;
    public int rotationSpeed = 50;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        if (gameOver == false)

        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * speed * Time.deltaTime * vertical);
        transform.Translate(Vector3.right * speed * Time.deltaTime * horizontal);

        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime * horizontal);



                
                
                
                
                
                //   if (Input.GetKey(KeyCode.W))
     //           transform.Translate(Vector3.forward * speed * Time.deltaTime);
     //   if (Input.GetKey(KeyCode.S))
     //       transform.Translate(Vector3.back * speed * Time.deltaTime);
    //    if (Input.GetKey(KeyCode.D))
     //       transform.Translate(Vector3.right * speed * Time.deltaTime);
     //   if (Input.GetKey(KeyCode.A))
     //       transform.Translate(Vector3.left * speed * Time.deltaTime);




    }

    
}

