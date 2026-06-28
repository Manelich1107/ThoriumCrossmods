using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace ThoriumMod.NPCs.BossStarScouter;

public class BioCore : ScouterCoreBase
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		base.SetDefaults();
		lightColor = new Vector3(0.1f, 0.3f, 0.05f);
		dustShader = 13;
		prefireIntensity = 1f;
		inertia = 15f;
		speed += 1f;
		timerOffset = 30;
		beamType = ModContent.ProjectileType<BioCoreBeam>();
		vaporizeType = ModContent.ProjectileType<BioVaporize>();
	}
}
