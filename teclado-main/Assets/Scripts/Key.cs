using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("Click");
        transform.Translate(0, 0, -0.5f);
    }
    
    void OnMouseUp()
    {
        transform.Translate(0, 0, 0.5f);
    }
}
