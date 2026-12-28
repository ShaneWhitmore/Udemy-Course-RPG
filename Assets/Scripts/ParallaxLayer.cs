using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    [SerializeField] private Transform background;
    [SerializeField] private float parallaxMultiplier;
    [SerializeField] private float imageWidthOffset = 10f;
    private float backgroundImageWidth;
    private float backgroundImageHalfWidth;

    public void calculateImageWidth()
    {
        backgroundImageWidth = background.GetComponent<SpriteRenderer>().bounds.size.x;
        backgroundImageHalfWidth = backgroundImageWidth / 2;
    }

    public void Move(float distanceToMove)
    {
        background.position = background.position + new Vector3(distanceToMove * parallaxMultiplier , 0, 0);
    }

    public void LoopBackground(float cameraLeftEdge , float cameraRightEdge)
    {
        float imageRightEdge = (background.position.x + backgroundImageHalfWidth) - imageWidthOffset;
        float imageLeftEdge = (background.position.x - backgroundImageHalfWidth) + imageWidthOffset;

        if(imageRightEdge < cameraLeftEdge)
        {
            background.position += Vector3.right * backgroundImageWidth;
        }
        else if(imageLeftEdge > cameraRightEdge)
        {
            background.position += Vector3.right * -backgroundImageWidth;
        }
    }
}
