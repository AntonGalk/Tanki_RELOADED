using System;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;

public class BarrelScript : MonoBehaviour
{
    [SerializeField] private GameObject firePoint;
    
    [SerializeField] private GameObject recoilPoint;
    [SerializeField] private CameraShake mainCameraShakeScript;
    [SerializeField] private CameraShake scopeCameraShakeScript;
    [SerializeField] private Scope scope;
    [SerializeField] private float recoilCameraShakeMagnitude;
    [SerializeField] private float recoilCameraShakeDuration;
    [SerializeField] private float scopingRecoilCameraShakeMagnitude;
    [SerializeField] private float scopingRecoilCameraShakeDuration;
    
    private float reloadTime;
    private float reloadTimeRemaining;
    
    [SerializeField] private Loader loaderScript;
    
    private Rigidbody rb;

    [NonSerialized] public Shell loadedShell;
    [NonSerialized] public bool readyToFire;
    
    void Start()
    {
        rb = GetComponentInParent<Rigidbody>();
    }
    
    void Update()
    {
        if (readyToFire)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Fire();
            }
        }
    }

    private void Fire()
    {
        Shell shotShell = Instantiate(loadedShell,  firePoint.transform.position, firePoint.transform.rotation);
        
        ApplyRecoil(shotShell.recoilForce);

        ShakeCamera();
        
        loadedShell = null;
        readyToFire = false;
        
        loaderScript.SetReadyForReaload(true);
    }

    private void ApplyRecoil(float recoilValue)
    {
        rb.AddForceAtPosition(-recoilPoint.transform.forward * (recoilValue * 5) , recoilPoint.transform.position, ForceMode.Impulse);
    }

    public void BarrelReadyToFire()
    {
        readyToFire = true;
    }

    private void ShakeCamera()
    {
        if (!scope.scoping)
        {
            StartCoroutine(mainCameraShakeScript.Shake(recoilCameraShakeMagnitude,  recoilCameraShakeDuration));
        }
        else if (scope.scoping)
        {
            StartCoroutine(scopeCameraShakeScript.Shake(scopingRecoilCameraShakeMagnitude,  scopingRecoilCameraShakeDuration));
        }
    }
    
    
}
