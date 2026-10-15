using UnityEngine;

public sealed class CampusDog : CampusInteractable
{
    public bool Helped { get; private set; }
    int conversations;
    public override string Prompt => Helped ? "Спросить Никиту об Улядине" : "Поговорить с Никитой";

    public override void Interact(FirstPersonExplorer player)
    {
        var session = CampusSession.Instance;
        if (session == null || !session.Started || session.Finished) return;
        conversations++;
        GetComponent<CampusCharacterAnimation>()?.PlayGesture(conversations == 3 ? "Dance" : "Greet");
        if (!Helped)
        {
            Helped = true;
            player.GetComponent<CampusDistraction>()?.Give(1);
            session.Notify("Никита дал запасной мел. Улядин сторожит восточное крыло: иди тихо или отвлеки его броском.");
        }
        else session.Notify("Никита: через внутренний двор можно обойти Улядина и вернуться к восточному крылу.");
    }
}
