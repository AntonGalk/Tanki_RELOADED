using System;
using UnityEngine;

public class DirectionRadar : MonoBehaviour
{
    [SerializeField] private Transform tankBodyTransform;
    [SerializeField] private RectTransform bodySpriteVisual;
    
    [SerializeField] private Transform tankTurretTransform;
    [SerializeField] private RectTransform turretSpriteVisual;

    [SerializeField] private RectTransform radarNormal;
    [SerializeField] private GameObject followCamera;
    [SerializeField] private Scope scope;

    
    [SerializeField] private GameObject gearDisplayR;
    [SerializeField] private GameObject gearDisplayL;
    [SerializeField] private GameObject gearDisplayHolderR;
    [SerializeField] private GameObject gearDisplayHolderL;

    private void Update()
    {
        if (scope.scoping)
        {
            radarNormal.rotation = Quaternion.Euler(0, 0, tankTurretTransform.localEulerAngles.y);
        }
        if (!scope.scoping)
        {
            radarNormal.rotation = Quaternion.Euler(0, 0, followCamera.transform.eulerAngles.y - tankBodyTransform.localEulerAngles.y);
        }
        
        turretSpriteVisual.localRotation = Quaternion.Euler(0, 180, tankTurretTransform.localEulerAngles.y);
        
        gearDisplayR.transform.position = gearDisplayHolderR.transform.position;
        gearDisplayL.transform.position = gearDisplayHolderL.transform.position;
    }
}
