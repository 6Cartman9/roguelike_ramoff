using UnityEngine;

public enum EdgeType
{
    Up,
    Down,
    Left,
    Right
}
public class LevelEdges : MonoBehaviour
{
    [SerializeField] public EdgeType type;

    public EdgeType Type => type;
}
