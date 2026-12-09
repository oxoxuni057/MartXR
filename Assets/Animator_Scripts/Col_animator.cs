using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Col_animator : MonoBehaviour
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

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ani.SetTrigger("Dead");

        }
     }
}
