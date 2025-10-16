using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;


public class HeightSettings : MonoBehaviour
{
    public float characterHeight ;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");

    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("OnCollisionEnter");
        if (collision.gameObject.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
        }    
            

        if (collision.gameObject.CompareTag("Height"))
        {
            transform.localScale += new Vector3(1f, 1f, 1f);
            Destroy(collision.gameObject);
        }
            
        if (collision.gameObject.CompareTag("Door"))
        {
            if (characterHeight >= 6.0f)
            {
                Debug.Log("Победа");
            }
            else
            {
                Debug.Log("Проигрыш");
            }
           
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            transform.localScale += new Vector3(1f, 1f, 1f);
            Destroy(collision.gameObject);
        }
        

        
            
        }
    }
}

