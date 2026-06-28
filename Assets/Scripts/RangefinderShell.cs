using System;
using UnityEngine;

public class RangefinderShell : Shell
{
    [SerializeField] private GameObject rangefinderVisual;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
    }

    void Update()
    {
        base.Update();
    }

    private void OnTriggerEnter(Collider collider)
    {
        Debug.Log("Rangefinder result: " + transform.position);
        Instantiate(rangefinderVisual, transform.position, transform.rotation);
        
        base.OnTriggerEnter(collider);
    }
}
