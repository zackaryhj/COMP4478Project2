using UnityEngine;

public class noRotate : MonoBehaviour
{
    private Quaternion fixedView;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fixedView = transform.rotation;   
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = fixedView;
    }
}
