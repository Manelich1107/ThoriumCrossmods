namespace ThoriumMod.Projectiles.Boss;

public class BioCoreBeam : CoreBeamBase
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		buffType = 36;
		buffTime = 300;
		dustShader = 13;
	}
}
