using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace ThoriumMod.NPCs.BossStarScouter;

public class CryoCore : ScouterCoreBase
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
		lightColor = new Vector3(0.05f, 0.15f, 0.25f);
		inertia = 30f;
		speed -= 1f;
		prefireIntensity = 0.2f;
		beamCooldownTimerIncrement = 0.5f;
		timerOffset = 25;
		beamType = ModContent.ProjectileType<CryoCoreBeam>();
		vaporizeType = ModContent.ProjectileType<CryoVaporize>();
	}
}
