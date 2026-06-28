using UnityEngine;

public class RangefinderVisual : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0f); 
        Gizmos.DrawSphere(transform.position, 0.5f);
    }
}
