using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rifle_Action : MonoBehaviour {

	Animator ani;
	// Use this for initialization
	void Start () {
		ani = GetComponent<Animator>();
	}
	
	// Update is called once per frame
	void Update () {

		if (Input.GetKeyDown(KeyCode.Space)){
			ani.SetTrigger("Rifle");
		}

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            ani.SetBool("Walking", true);
        }
        else
        {
            ani.SetBool("Walking", false);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ani.SetBool("Right", true);
        }
        else
        {
            ani.SetBool("Right", false);
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ani.SetBool("Left", true);
        }
        else
        {
            ani.SetBool("Left", false);
        }

    }
}
