using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    [SerializeField] Transform[] reparentTransforms;
    void Start()
    {
        foreach (Transform _transform in reparentTransforms)
        {
            _transform.parent = null;
        }
    }

}
