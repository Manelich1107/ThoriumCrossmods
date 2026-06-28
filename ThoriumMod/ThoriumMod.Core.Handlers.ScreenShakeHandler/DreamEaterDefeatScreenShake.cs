using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace ThoriumMod.Core.Handlers.ScreenShakeHandler;

public class DreamEaterDefeatScreenShake : ScreenShake
{
	private readonly int proWhoAmI;

	public DreamEaterDefeatScreenShake(int proWhoAmI, Vector2 epicenter)
		: base(1, 0f, epicenter)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		this.proWhoAmI = proWhoAmI;
	}

	public override bool Update()
	{
		if (proWhoAmI >= 0 && proWhoAmI < Main.maxProjectiles)
		{
			Projectile projectile = Main.projectile[proWhoAmI];
			if (projectile != null)
			{
				if (((Entity)projectile).active && projectile.type == ModContent.ProjectileType<RagFinish>())
				{
					base.UpdatedOnce = true;
					return false;
				}
				return true;
			}
		}
		return true;
	}

	protected override void ModifyIntensity(ref float distRatio, ref float timerRatio, ref float intensity)
	{
		timerRatio = 1f;
		intensity = (Main.projectile[proWhoAmI].ModProjectile as RagFinish)?.shake ?? 4f;
	}
}
