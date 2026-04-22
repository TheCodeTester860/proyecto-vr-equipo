using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reticle_Rotation : MonoBehaviour
{
    public Transform visual;
    public float velocidad = 100f;

    // Update is called once per frame
    void Update()
    {
        if (visual != null)
        {
            visual.Rotate(0,velocidad*Time.deltaTime,0);
        }
    }
}
