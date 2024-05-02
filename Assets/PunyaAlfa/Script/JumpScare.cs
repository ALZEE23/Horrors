using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpScare : MonoBehaviour
{
    public GameObject parent, child;
    bool activeParent, activeChild;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
            /*if (gameObject.tag == "Player") { 
            
            }*/
    }

    private void OnTriggerEnter(Collider player)
    {
        Debug.Log("eak");
        //Jumpscare.SetActive(true);
    }

}
