namespace DeepSpaceSaga.Motion.TacticalBattle;

public static class FireModifiers
{
    public static bool CanAim(double min, double max, double speed, double turn, double fraction, double turnCap) =>
        speed <= min + fraction * (max - min) && Math.Abs(turn) <= turnCap;

    public static double Bonus(double aim, double tracked) => PyMath.Max(aim, tracked);

    public static int Damage(int baseDamage, double factor) => (int)Math.Floor(baseDamage * factor + .5);
}
