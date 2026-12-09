using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tri_H_animator : MonoBehaviour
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
        if (other.gameObject.CompareTag("Hands"))
        {
            ani.SetBool("Dance", true);

        }
        else
        {
            ani.SetBool("Dance", false);
        }
    }
}
