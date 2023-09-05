using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public class movementP : MonoBehaviour
{
    public GameManager GM;
    GameObject rocket;
    Rigidbody rocketRB;
    public float rot;
    public float thrust;

    void Awake()
    {
        rocket = this.gameObject;
        rocketRB = rocket.GetComponent<Rigidbody>();
    }


    void FixedUpdate()
    {
        if(Input.GetKey(KeyCode.Space))
        {
            rocketRB.AddRelativeForce(Vector3.up*thrust*Time.deltaTime);
        }
        if(Input.GetKey(KeyCode.J))
        {
            rocketRB.AddRelativeTorque(Vector3.forward*rot*Time.deltaTime);
        }
         if(Input.GetKey(KeyCode.L))
        {
            rocketRB.AddRelativeTorque(Vector3.back*rot*Time.deltaTime);
        }
        
    }

    public void test()
    {
        Debug.Log("called");
    }

    
}