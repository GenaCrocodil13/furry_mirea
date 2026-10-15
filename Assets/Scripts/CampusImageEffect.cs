using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class CampusImageEffect : MonoBehaviour
{
    public Shader shader;
    Material material;
    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (shader == null || !shader.isSupported) { Graphics.Blit(source, destination); return; }
        if (material == null) material = new Material(shader);
        Graphics.Blit(source, destination, material);
    }
    void OnDestroy() { if (material != null) Destroy(material); }
}
