using UnityEngine;

public class ConveyorBeltMove : MonoBehaviour
{
    [SerializeField] Material convMaterial;
    // Update is called once per frame
    void Update()
    {
        if(convMaterial.mainTextureOffset.x >= 1)
        {
            convMaterial.mainTextureOffset = new Vector2(0, 0);
        }
        convMaterial.mainTextureOffset += new Vector2(0.01f, 0);

    }
}
