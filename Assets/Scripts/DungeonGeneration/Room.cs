using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public float Width;
    public float Height;
    public int X;
    public int Y;

    private bool updatedDoors = false;

    public Room(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Door upDoor;
    public Door downDoor;
    public Door leftDoor;
    public Door rightDoor;

    public List<Door> doors = new List<Door>();

    private void Start()
    {
        if (RoomController.Instance == null)
        {
            Debug.Log("You pressed play in the wrong scene");
            return;
        }

        Door[] ds = GetComponentsInChildren<Door>();

        foreach(Door d in ds)
        {
            doors.Add(d);
            switch(d.doorType)
            {
                case Door.DoorType.right:
                    rightDoor = d;
                    break;
                case Door.DoorType.left:
                    leftDoor = d;
                    break;
                case Door.DoorType.up:
                    upDoor = d;
                    break;
                case Door.DoorType.down:
                    downDoor = d;
                    break;
            }
        }
        
        RoomController.Instance.RegisterRoom(this);
    }

    private void Update()
    {
        if(name.Contains("End") && !updatedDoors)
        {
            RemoveUnconnectedDoors();
            updatedDoors = true;
        }
    }

    public void RemoveUnconnectedDoors()
    {
        foreach (Door door in doors)
        {
            switch (door.doorType)
            {
                case Door.DoorType.right:
                    if (GetRight() == null)
                        door.gameObject.SetActive(false);
                    break;
                case Door.DoorType.left:
                    if (GetLeft() == null)
                        door.gameObject.SetActive(false);
                    break;
                case Door.DoorType.up:
                    if (GetUp() == null)
                        door.gameObject.SetActive(false);
                    break;
                case Door.DoorType.down:
                    if (GetDown() == null)
                        door.gameObject.SetActive(false);
                    break;
            }
        }
    }

    public Room GetUp()
    {
        if (RoomController.Instance.DoesRoomExist(X , Y + 1))
        {
            return RoomController.Instance.FindRoom(X , Y + 1);
        }

        return null;
    }

    public Room GetDown()
    {
        if (RoomController.Instance.DoesRoomExist(X , Y - 1))
        {
            return RoomController.Instance.FindRoom(X , Y - 1);
        }

        return null;
    }

    public Room GetLeft()
    {
        if (RoomController.Instance.DoesRoomExist(X - 1, Y))
        {
            return RoomController.Instance.FindRoom(X - 1, Y);
        }

        return null;
    }

    public Room GetRight()
    {
        if(RoomController.Instance.DoesRoomExist(X + 1, Y))
        {
            return RoomController.Instance.FindRoom(X + 1, Y);
        }

        return null;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(Width, Height, 0));
    }
#endif

    public Vector3 GetRoomCenter()
    {
        return new Vector3(X * Width, Y * Height);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            RoomController.Instance.OnPlayerEnterRoom(this);
        }
    }
}
