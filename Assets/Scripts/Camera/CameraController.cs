using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private StageData stageData;

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, stageData.CameraLimiMin.x, stageData.CameraLimiMax.x);
        position.y = Mathf.Clamp(position.y, stageData.CameraLimiMin.y, stageData.CameraLimiMax.y);

        transform.position = position;

    }
}
