using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class NextRoomActivation : MonoBehaviour
{
    [SerializeField] private DoorActivation doorActivation;
    [SerializeField] private RoomManager roomManager;
    [SerializeField] private float m_Radius;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!doorActivation.isOpen)
            {
                doorActivation.OpenDoor();
            }
            else
            {
                roomManager.SwitchRoom();
            }
        }
    }


    public Vector2 GetRandomInsideZone()
    {
        return (Vector2)transform.position + (Vector2)UnityEngine.Random.insideUnitSphere * m_Radius;
    }

    private static Color GizmoColor = new Color(0, 1, 0, 0.3f);
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Handles.color = GizmoColor;
        Handles.DrawSolidDisc(transform.position, transform.forward, m_Radius);
    }
#endif
}
