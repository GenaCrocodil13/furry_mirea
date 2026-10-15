using UnityEngine;

public sealed class CampusKey : CampusInteractable
{
    public override string Prompt => "Взять ключ от выхода";
    public override void Interact(FirstPersonExplorer player)
    {
        CampusSession.Instance.TakeKey();
        gameObject.SetActive(false);
    }
}
