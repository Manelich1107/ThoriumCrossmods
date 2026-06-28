using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LifeZone : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 408;
		((Entity)((ModProjectile)this).Projectile).height = 408;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 0;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).AIType = 14;
		fadeOutTime = 30;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Healer/LifeZone_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * (0.25f - ((ModProjectile)this).Projectile.ai[0] / 3f), 0f - ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f - ((ModProjectile)this).Projectile.ai[0], (SpriteEffects)0, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * (0.75f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.008f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] < 1f)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.01f;
		}
		else
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ThoriumHeal(0, ((Entity)((ModProjectile)this).Projectile).width / 2, onHealEffects: true, bonusHealing: false, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
			{
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				healAmount = Math.Min(5, player.GetThoriumPlayer().healBonus);
				for (int i = 0; i < 15; i++)
				{
					int num = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 74, 0f, 0f, 0, default(Color), 1f);
					Main.dust[num].noGravity = true;
					Dust obj = Main.dust[num];
					obj.velocity *= 0.75f;
					int num2 = Main.rand.Next(-50, 51);
					int num3 = Main.rand.Next(-50, 51);
					Main.dust[num].position.X += num2;
					Main.dust[num].position.Y += num3;
					Main.dust[num].velocity.X = (0f - (float)num2) * 0.075f;
					Main.dust[num].velocity.Y = (0f - (float)num3) * 0.075f;
				}
			}, null, -1, ignoreHealer: false);
		}
		((ModProjectile)this).Projectile.ai[1] = -60f;
	}
}
