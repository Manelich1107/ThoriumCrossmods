using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace ThoriumMod.NPCs.BossStarScouter;

public class PyroCore : ScouterCoreBase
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
		lightColor = new Vector3(0.3f, 0.2f, 0.05f);
		dustShader = 70;
		inertia = 20f;
		timerOffset = 35;
		beamType = ModContent.ProjectileType<MoltenCoreBeam>();
		vaporizeType = ModContent.ProjectileType<MoltenVaporize>();
	}
}
