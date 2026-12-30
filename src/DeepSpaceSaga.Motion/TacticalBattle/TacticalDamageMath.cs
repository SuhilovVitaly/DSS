namespace DeepSpaceSaga.Motion.TacticalBattle;

public static class TacticalDamageMath
{
    public static int DisabledHull(int maxHull, double fraction) => (int)PyMath.FloorNonNeg(fraction * maxHull);

    public static (int Hull, int Armor) Split(int damage, int piercing, int armor)
    {
        int direct = (int)PyMath.Min(damage, piercing);
        int remaining = damage - direct;
        int absorbed = (int)PyMath.Min(PyMath.Max(armor, 0), remaining);
        return (damage - absorbed, absorbed);
    }
}
