using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorActivation : MonoBehaviour
{
    public GameObject doorClose;
    public GameObject doorOpen;
    public bool isOpen = false;
    public int currentRoomIndex = 0;

    private void Start()
    {
        doorClose.SetActive(true);
        doorOpen.SetActive(false);
    }

    public void OpenDoor()
    {
        doorClose.SetActive(false);
        doorOpen.SetActive(true);
        isOpen = true; 
    }

    public void CloseDoor()
    {
        doorClose.SetActive(true);
        doorOpen.SetActive(false);
        isOpen = false;
    }
}
