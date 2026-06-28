using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class VerdurantBloomPro3 : ModProjectile, ILocalizedModType, IModType
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 250;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * (1f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void AI()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
		Player owner = default(Player);
		if (!((ModProjectile)this).Projectile.TryGetOwner(ref owner))
		{
			return;
		}
		for (int i = 0; i < 255; i++)
		{
			Player p = Main.player[i];
			if (((Entity)p).active && !p.dead && ((Entity)p).whoAmI != ((Entity)owner).whoAmI && owner.team != 0 && p.team == owner.team)
			{
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)p).Hitbox))
				{
					((ModProjectile)this).Projectile.ThoriumHeal(2, 30f, onHealEffects: true, bonusHealing: true, null, null, ((Entity)p).whoAmI, ignoreHealer: false);
					((ModProjectile)this).Projectile.Kill();
					break;
				}
			}
		}
	}
}
