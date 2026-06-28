namespace ThoriumMod.Projectiles.Boss;

public class MoltenVaporize : CoreVaporizeBase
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
		onHitPlayerDustType = 6;
		dustShader = 90;
	}
}
