using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tri_animator : MonoBehaviour
{
    Animator ani;
    // Start is called before the first frame update
    void Start()
    {
        ani = GetComponentInParent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ani.SetBool("Angry", true);

        }
        else
        {
            ani.SetBool("Angry", false);
        }
    }
}
