using UnityEngine;

[RequireComponent(typeof(TextMesh))]
public sealed class CampusTextAtlas : MonoBehaviour
{
    TextMesh label;
    void OnEnable()
    {
        label = GetComponent<TextMesh>();
        Font.textureRebuilt += Refresh;
        Refresh(label.font);
    }
    void OnDisable() { Font.textureRebuilt -= Refresh; }
    void Refresh(Font rebuilt)
    {
        if (rebuilt == label.font)
            GetComponent<Renderer>().sharedMaterial.mainTexture = rebuilt.material.mainTexture;
    }
}
