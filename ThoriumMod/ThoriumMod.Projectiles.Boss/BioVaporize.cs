namespace ThoriumMod.Projectiles.Boss;

public class BioVaporize : CoreVaporizeBase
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
		onHitPlayerDustType = 75;
		dustShader = 13;
	}
}
