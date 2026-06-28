namespace ThoriumMod.Tiles;

public class MarineStalagmite5 : MarineStalagmite3
{
	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 1.05f;
		g = 0.65f;
		b = 1.6f;
	}
}
