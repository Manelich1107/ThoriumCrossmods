using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class RecuperatePro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override void AI()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (player.channel && !player.noItems && !player.CCed)
		{
			int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, 0f, 0f, 100, default(Color), 1f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.75f;
			int num7 = Main.rand.Next(-60, 61);
			int num8 = Main.rand.Next(-60, 61);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		int healBonus = player.GetThoriumPlayer().healBonus;
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && player.statLife >= player.statLifeMax2)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		int interval = (int)(15f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		if (!(((ModProjectile)this).Projectile.ai[1] >= (float)interval))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			if (!player.CheckMana(player.HeldItem, healBonus, true, false))
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			player.manaRegenDelay = (int)player.maxRegenDelay;
			player.HealLife(healBonus, null, healOverMax: false);
		}
	}
}
