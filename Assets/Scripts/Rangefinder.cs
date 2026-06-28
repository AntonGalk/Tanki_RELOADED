using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rangefinder : MonoBehaviour
{
    [SerializeField] private RangefinderShell rangefinderShell;
    [SerializeField] private BarrelScript barrelScript;
    
    [SerializeField] private Turret turret;

    public void SetupRangefinderShell()
    {
        StartCoroutine(FireRangefinderShell());
    }

    private IEnumerator FireRangefinderShell()
    {
        yield return new WaitForEndOfFrame();
        
        Instantiate(rangefinderShell,  barrelScript.firePoint.transform.position, barrelScript.firePoint.transform.rotation);
    }
}
