using UnityEngine;

public abstract class CampusInteractable : MonoBehaviour
{
    public abstract string Prompt { get; }
    public abstract void Interact(FirstPersonExplorer player);
}
