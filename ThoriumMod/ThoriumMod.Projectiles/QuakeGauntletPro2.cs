using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class QuakeGauntletPro2 : QuakeGauntletPro
{
	public override string Texture => ((ModProjectile)ModContent.GetInstance<QuakeGauntletPro>()).Texture;

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModProjectile)this).Projectile.alpha = 191;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Color? alpha = base.GetAlpha(lightColor);
		float opacity = ((ModProjectile)this).Projectile.Opacity;
		if (!alpha.HasValue)
		{
			return null;
		}
		return alpha.GetValueOrDefault() * opacity;
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		base.AI();
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (target.CanBeChasedBy((object)null, false))
			{
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)target).Hitbox))
				{
					((ModProjectile)this).Projectile.Kill();
					break;
				}
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
	}
}
