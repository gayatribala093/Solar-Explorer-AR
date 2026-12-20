using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    public static GameObject Target;

    void Start()
    {
        if (Target == null)
        {
            Target = gameObject;
            Debug.Log("LookAt Target not specified. Defaulting to parent object.");
        }
    }

    void Update()
    {
        if (Target)
        {
            transform.LookAt(Target.transform);
        }
    }
}