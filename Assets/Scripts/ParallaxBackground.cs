using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private Camera mainCam;
    private float lastCamPosX;
    private float camHalfWidth;

    [SerializeField] private ParallaxLayer[] backgroundLayers;



    void Awake()
    {
        mainCam = Camera.main;
        camHalfWidth = mainCam.orthographicSize * mainCam.aspect;
        CalculateBackgroundWidth();
    }

    void FixedUpdate()
    {

        float camPosX = mainCam.transform.position.x;
        float distanceToMove = camPosX - lastCamPosX;
        lastCamPosX = camPosX;

        float cameraRightEdge = camPosX + camHalfWidth;
        float cameraLeftEdge = camPosX - camHalfWidth;

        foreach (ParallaxLayer layers in backgroundLayers)
        {
            layers.Move(distanceToMove);
            layers.LoopBackground(cameraLeftEdge , cameraRightEdge);
        }
    }

    private void CalculateBackgroundWidth()
    {
        foreach(ParallaxLayer layer in backgroundLayers)
        {
            layer.calculateImageWidth();
        }
    }
}
