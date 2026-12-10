using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 수업 active_objects.cs 복사본: "Player" 대신 "LeftHand" 태그(왼손)에 반응
public class active_objects_LeftHand : MonoBehaviour {

    public GameObject[] obejcts;
    public float Delay_time;

	
	void OnTriggerEnter(Collider col) {
		if (col.tag == "LeftHand") {
            StartCoroutine(Wait());
          

        }
	}

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(Delay_time);
        foreach (GameObject obj in obejcts)
        {
            obj.SetActive(true);
        }
    }
}
