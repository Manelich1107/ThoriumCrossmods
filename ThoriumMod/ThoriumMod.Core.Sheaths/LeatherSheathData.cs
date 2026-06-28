namespace ThoriumMod.Core.Sheaths;

public class LeatherSheathData : SheathData
{
	public override int Cooldown => 240;

	public override float DamageMultiplier => 12f;

	public override int DustType => 57;

	public override int DustAlpha => 255;

	public override float DustScale => 1.25f;
}
