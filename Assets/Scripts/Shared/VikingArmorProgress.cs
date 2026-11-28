
public static class VikingArmorProgress
{
    public enum ArmorOwner
    {
        None,
        Player,
        Boss
    }

    public static ArmorOwner CurrentOwner { get; private set; }
        = ArmorOwner.None;

    public static void GiveArmorToPlayer()
    {
        CurrentOwner = ArmorOwner.Player;
    }

    public static void GiveArmorToBoss()
    {
        CurrentOwner = ArmorOwner.Boss;
    }

    public static void Reset()
    {
        CurrentOwner = ArmorOwner.None;
    }
}
