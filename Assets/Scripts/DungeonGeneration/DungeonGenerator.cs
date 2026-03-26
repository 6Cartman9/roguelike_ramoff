using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public DungGenData dungGenData;

    private List<Vector2Int> dungeonRooms;

    private void Start()
    {
        dungeonRooms = DungCrawlerContoller.GenerateDungeon(dungGenData);
        SpawnRooms(dungeonRooms);

        foreach (Room room in RoomController.Instance.loadedRooms)
            room.RemoveUnconnectedDoors();
    }

    private void SpawnRooms(IEnumerable<Vector2Int> rooms)
    {
        RoomController.Instance.LoadRoom("Start", 0, 0);

        foreach (Vector2Int roomLocation in rooms)
        {
            RoomController.Instance.LoadRoom(RoomController.Instance.GetRandomRoomName(), roomLocation.x, roomLocation.y);
        }
          
    }
}
