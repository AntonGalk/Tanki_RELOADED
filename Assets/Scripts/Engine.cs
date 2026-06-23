using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class Engine : MonoBehaviour
{
    
    private Vector3 originalPosition;
    
    [SerializeField] private float shakeMagnitude;

    [NonSerialized] public bool turnedOn = false;
    
    [SerializeField] private Gear[] gears;
    
    private TankMovement tankMovement;
    
    [SerializeField] private EngineStatus engineStatusGUI;

    private void Awake()
    {
        foreach (Gear i in gears)
        {
            i.engine = this;
        }
        
        tankMovement =  GetComponentInParent<TankMovement>();
        
        originalPosition = transform.localPosition;

        engineStatusGUI.UpdateEngineStatusGUI(turnedOn);
    }
    
    void Update()
    {
        if (turnedOn)
        {
            float randomX = Random.Range(-shakeMagnitude, shakeMagnitude);
            float randomY = Random.Range(-shakeMagnitude, shakeMagnitude);
            float randomZ = Random.Range(-shakeMagnitude, shakeMagnitude);
            transform.localPosition = originalPosition + new Vector3(randomX, randomY, randomZ);
            return;
        }
        
        if (Input.GetKeyDown(KeyCode.T))
        {
            turnedOn = true;
            engineStatusGUI.UpdateEngineStatusGUI(turnedOn);
            
            foreach (Gear i in gears)
            {
                if (i.currentGear == 2 || i.currentGear == -2)
                {
                    StallEngine();
                }
            } 
        }
    }
    
    public void EngineNewTourqe()
    {
        if (ShouldStallEngine())
        {
            StallEngine();
        }
    }

    private bool ShouldStallEngine()
    {
        foreach (Gear i in gears)
        {
            if (i.currentGear == 2 && tankMovement.forwardSpeed <= 2)
            {
                return true;
            }
            if (i.currentGear == 1 && tankMovement.forwardSpeed == 0 +- 1)
            {
                return true;
            }
            if (i.currentGear == -2 && tankMovement.forwardSpeed >= 2)
            {
                return true;
            }
        }
        return false;
    }
    
    public void StallEngine()
    {
        transform.localPosition = originalPosition;
        turnedOn = false;
        engineStatusGUI.UpdateEngineStatusGUI(turnedOn);
    }
}
