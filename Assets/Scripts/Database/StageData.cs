using UnityEngine;

[CreateAssetMenu]
public class StageData : ScriptableObject
{

    [SerializeField] private Vector2 cameraLimitMin;
    [SerializeField] private Vector2 cameraLimitMax;

    [SerializeField] private Vector3 cameraStartPoint;
    [SerializeField] private Vector2 playerStartPoint;
    
    public Vector2 CameraLimiMin => cameraLimitMin;
    public Vector2 CameraLimiMax => cameraLimitMax;
    public Vector3 CameraStartPoint => cameraStartPoint;
    public Vector2 PlayerStartPoint => playerStartPoint;
    
    
}
