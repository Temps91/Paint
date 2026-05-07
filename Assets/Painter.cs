using UnityEngine;
using UnityEngine.InputSystem;

public class Painter : MonoBehaviour
{
    public Material displayMaterial;
    public Material paintMaterial;
    public RenderTexture renderTexture;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;

        RenderTexture.active = renderTexture;
        GL.Clear(true, true, Color.white);
        RenderTexture.active = null;

        displayMaterial.SetTexture("_MainTex", renderTexture);
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == gameObject)
                {

                    Vector2 uv = hit.textureCoord;

                    paintMaterial.SetVector("_BrushPos", new Vector4(uv.x, uv.y, 0, 0));

                    RenderTexture temp = RenderTexture.GetTemporary(renderTexture.width, renderTexture.height);

                    Graphics.Blit(renderTexture, temp);
                    Graphics.Blit(temp, renderTexture, paintMaterial);

                    RenderTexture.ReleaseTemporary(temp);
                }
            }
        }
    }
}