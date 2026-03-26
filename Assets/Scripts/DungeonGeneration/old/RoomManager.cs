using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public GameObject roomsParent; // Ссылка на объект Rooms, в котором находятся дочерние объекты Room_X
    private List<Transform> rooms = new List<Transform>();
    private int currentRoomIndex = 0;

    private void Start()
    {
        foreach (Transform child in roomsParent.transform)
        {
            rooms.Add(child);
            child.gameObject.SetActive(false);
        }

        rooms[currentRoomIndex].gameObject.SetActive(true);
    }

    public void SwitchRoom()
    {
        rooms[currentRoomIndex].gameObject.SetActive(false);

        currentRoomIndex = (currentRoomIndex + 1) % rooms.Count;

        rooms[currentRoomIndex].gameObject.SetActive(true);
    }

}
