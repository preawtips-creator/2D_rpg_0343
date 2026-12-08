using UnityEngine;

public class CameraController : MonoBehaviour

{
    [SerializeField]
    private Camera cam;

    []
    
    public static CameraController
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
