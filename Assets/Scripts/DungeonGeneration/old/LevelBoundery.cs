using UnityEngine;

public class LevelBoundery : MonoBehaviour
{
    public static LevelBoundery Instace;

    [SerializeField] private Vector2 screenResolution;

    public void Awake()
    {
        if(Instace !=null)
        {
            Destroy(gameObject);
            return;
        }

        Instace = this;
        DontDestroyOnLoad(gameObject);

        if(Application.isEditor == false && Application.isPlaying == true)
        {
            screenResolution.x = Screen.width;
            screenResolution.y = Screen.height;
        }
    }

    public float LeftBotder
    {
        get
        {
            return Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0)).x;
        }
    }

    public float RightBotder
    {
        get
        {
            return Camera.main.ScreenToWorldPoint(new Vector3(screenResolution.x, 0, 0)).x;
        }
    }
    public float UpBotder
    {
        get
        {
            return Camera.main.ScreenToWorldPoint(new Vector3(screenResolution.y, 0, 0)).y;
        }
    }
    public float DownBotder
    {
        get
        {
            return Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0)).y;
        }
    }
/*
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(LeftBotder, -10, 0), new Vector3(LeftBotder, 10, 0));
        Gizmos.DrawLine(new Vector3(RightBotder, -10, 0), new Vector3(RightBotder, 10, 0));
    }
#endif*/
}
