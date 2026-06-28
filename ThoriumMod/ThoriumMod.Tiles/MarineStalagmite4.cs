namespace ThoriumMod.Tiles;

public class MarineStalagmite4 : MarineStalagmite3
{
	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.3f;
		g = 1.15f;
		b = 1.6f;
	}
}
