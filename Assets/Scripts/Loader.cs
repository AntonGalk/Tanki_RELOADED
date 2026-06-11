using UnityEditor.UI;
using UnityEngine;
using TMPro;

public class Loader : MonoBehaviour
{
    [SerializeField] private BarrelScript barrelScript;
    
    public Shell[] ammunitionTypes;
    
    [SerializeField] private TextMeshProUGUI reloadTimeRemainingTextBox;
    [SerializeField] private GameObject reloadTooltipGUI;
    
    private float reloadTime;
    private float reloadTimeRemaining;
    private bool reloading;

    private bool loaderEmpty;
    
    void Start()
    {
        if (barrelScript == null)
        {
            Debug.Log("Loader is missing Barrel Script Reference!!!!");
        }
        
        TankVariables tankVariables = GetComponentInParent<TankVariables>();
        reloadTime = tankVariables.reloadTime;
        
        reloadTimeRemainingTextBox.enabled = false;
        SetReadyForReaload(true);
    }
    
    void Update()
    {
        if (reloading)
        {
            TurretReloading();
            return;
        }
        
        if (loaderEmpty)
        {
            if (Input.GetKeyDown("1"))
            {
                barrelScript.loadedShell = ammunitionTypes[0];
                TurretRelaodStarted();
            }
            if (Input.GetKeyDown("2"))
            {
                barrelScript.loadedShell = ammunitionTypes[1];
                TurretRelaodStarted();
            }
        }
    }
    
    public void SetReadyForReaload(bool shouldReload)
    {
        loaderEmpty = shouldReload;
        ToggleReloadRequiredGUI(true);
    }
    
    public void TurretRelaodStarted()
    {
        reloading = true;
        loaderEmpty = false;
        
        reloadTimeRemaining = reloadTime;
        
        reloadTimeRemainingTextBox.enabled = true;
        
        reloading = true;

        ToggleReloadRequiredGUI(false);
    }
    
    public void TurretReloading()
    {
        reloadTimeRemainingTextBox.text = Mathf.Round(reloadTimeRemaining).ToString() ;
        
        reloadTimeRemaining -= Time.deltaTime;
        
        if (reloadTimeRemaining <= 0)
        {
            barrelScript.BarrelReadyToFire();
            reloading = false;
            reloadTimeRemainingTextBox.enabled = false;
        }
    }
    
    private void ToggleReloadRequiredGUI(bool shouldShowGUI)
    {
        reloadTooltipGUI.SetActive(shouldShowGUI);
    }
}
