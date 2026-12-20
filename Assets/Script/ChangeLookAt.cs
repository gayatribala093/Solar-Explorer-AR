using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeLookAt : MonoBehaviour
{
    public GameObject Target;

    void Start()
    {
        if (Target == null)
        {
            Target = gameObject;
            Debug.Log("ChangeLookAt Target is not specified. Defaulting to parent object.");
        }
    }

    private void OnMouseDown()
    {
        LookAt.Target = Target;
        Camera.main.fieldOfView = Mathf.Clamp(60 * Target.transform.localScale.x, 1, 100);
    }
}
