using UnityEngine;

public class ConveyorBeltMove : MonoBehaviour
{
    Material convMaterial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        convMaterial = GetComponent<Renderer>().material;
    }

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
