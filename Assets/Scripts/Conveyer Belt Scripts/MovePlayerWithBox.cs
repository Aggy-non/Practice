using System;
using UnityEngine;

public class MovePlayerWithBox : MonoBehaviour
{
    private const string playerTag = "Player";
    private bool syncTransformToggle;

    private void Update()
    {
        SyncTransformToggle();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            other.gameObject.transform.parent = transform;
            syncTransformToggle = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            syncTransformToggle = false;
            other.gameObject.transform.parent = null;
        }
    }

    private void SyncTransformToggle()
    {
        if (syncTransformToggle)
        {
        Physics.SyncTransforms();
        }

    }
}
