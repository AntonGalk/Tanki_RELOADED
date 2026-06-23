using UnityEngine;
using UnityEngine.UIElements;

public class EngineStatus : MonoBehaviour
{
    [SerializeField] private GameObject onLamp;
    [SerializeField] private GameObject offLamp;
    
    [SerializeField] private Color onLampOnColor;
    [SerializeField] private Color onLampOffColor;
    
    [SerializeField] private Color offLampOnColor;
    [SerializeField] private Color offLampOffColor;

    public void UpdateEngineStatusGUI(bool isOn)
    {
        if (isOn)
        {
            onLamp.GetComponent<UnityEngine.UI.Image>().color = onLampOnColor;
            offLamp.GetComponent<UnityEngine.UI.Image>().color = offLampOffColor;
        }

        if (!isOn)
        {
            onLamp.GetComponent<UnityEngine.UI.Image>().color = onLampOffColor;
            offLamp.GetComponent<UnityEngine.UI.Image>().color = offLampOnColor;
        }
    }
}
