using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class BloodflareRitual : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.LocalPlayer).Center) <= MathHelper.Lerp(256f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f) && (((ModProjectile)this).Projectile.localAI[0] -= 1f) <= 0f && Main.LocalPlayer.statLife < Main.LocalPlayer.statLifeMax2)
		{
			if (HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.LocalPlayer, 1, 60))
			{
				((ModProjectile)this).Projectile.localAI[0] = 30f;
			}
			NetMessage.SendData(16, -1, -1, (NetworkText)null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 15;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f), Utils.Size(texture) / 2f, MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
