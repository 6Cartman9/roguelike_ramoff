using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ActivationZone : MonoBehaviour
{
    [SerializeField] private Transform stone;
    [SerializeField] private float m_Radius;
    public float Radius => m_Radius;

    public DoorActivation doorActivation; // Ссылка на компонент активации двери

    private void Update()
    {
        if (stone != null)
        {
            float distance = Vector3.Distance(transform.position, stone.position);
            if (distance <= m_Radius)
            {
                doorActivation.OpenDoor(); // Вызов метода открытия двери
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

