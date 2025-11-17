using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Characterscript : MonoBehaviour
{
    public GameObject bulletCloneTemplate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletCloneTemplate, transform.position, transform.rotation);
        }
    }
}
