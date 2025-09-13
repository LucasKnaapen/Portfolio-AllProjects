using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupObjectpc : MonoBehaviour
{
    // Variables for pickup
    [SerializeField] Transform player;          // Reference to the player (camera or character controller)
    [SerializeField] Transform playerHand;      // Where to hold the object
    private int pickupRange = 1;  // Distance you can pick up an object from
    private GameObject currentObject; // The currently held object
    private bool isHoldingObject = false;

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isHoldingObject)
            {
                DropObject();
            }
            else
            {
                TryPickupObject();
            }
        }

        // If holding an object, keep it in front of the player
        if (isHoldingObject && currentObject != null)
        {
            currentObject.transform.position = playerHand.position;
            currentObject.transform.rotation = playerHand.rotation;
        }
    }


    void TryPickupObject()
    {
        // Use Raycast to detect objects within the pickup range
        RaycastHit hit;
        if (Physics.Raycast(player.position, player.forward, out hit, pickupRange))
        {
            // Check if the object has the 'PickupObject' tag
            if (hit.collider.CompareTag("PickupObject"))
            {
                Pickup(hit.collider.gameObject);
            }
        }
    }

    void Pickup(GameObject objectToPickup)
    {
        // Mark as holding an object
        isHoldingObject = true;
        currentObject = objectToPickup;

        // Disable physics on the object
        Rigidbody objectRb = currentObject.GetComponent<Rigidbody>();
        if (objectRb != null)
        {
            objectRb.isKinematic = true; // Prevent the object from falling or moving
        }

        // Parent the object to the player's hand (or where you want it to be held)
        currentObject.transform.SetParent(playerHand);

    }

    void DropObject()
    {
        // Unparent the object
        currentObject.transform.SetParent(null);

        // Re-enable physics
        Rigidbody objectRb = currentObject.GetComponent<Rigidbody>();
        if (objectRb != null)
        {
            objectRb.isKinematic = false; // Reactivate physics
        }

        // Clear the reference
        isHoldingObject = false;
        currentObject = null;
    }
}
