namespace ThoriumMod.Projectiles.Boss;

public class MoltenCoreBeam : CoreBeamBase
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		buffType = 24;
		buffTime = 180;
		dustShader = 90;
	}
}
