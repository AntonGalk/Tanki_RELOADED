using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;

public class TankMovement : MonoBehaviour
{
    [SerializeField] private GameObject trackLeft;
    [NonSerialized] public int leftTrackGear;
    
    [SerializeField] private GameObject trackRight;
    [NonSerialized] public int rightTrackGear;
    
    private Rigidbody rb;
    
    [NonSerialized] public float forwardSpeed;
    
    
    void Start()
    {
        rb =  GetComponent<Rigidbody>();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void Update()
    {
        //Checks if acceleration inputs are made
        if (Input.GetKeyDown(KeyCode.Q))
        {
            UpdateGear(true, trackLeft);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            UpdateGear(true, trackRight);
        }
        
        //Checks if slowdown inputs are made
        if (Input.GetKeyDown(KeyCode.A))
        {
            UpdateGear(false, trackLeft);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            UpdateGear(false, trackRight);
        }
        
        forwardSpeed = Vector3.Dot( rb.linearVelocity, transform.forward);
        Debug.Log(forwardSpeed);
    }

    private void UpdateGear(bool speedIncreased, GameObject affectedTrack)
    {
        Gear gearScript = affectedTrack.GetComponent<Gear>(); 
        gearScript.UpdateGear(speedIncreased);
    }
    
    
}
