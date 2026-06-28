using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Projectiles;

public class TarragonHeartbeat : ModProjectile
{
	public override string Texture => "CalamityMod/Particles/HighResHollowCircleHardEdge";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2048;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 40;
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner || !(((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.LocalPlayer).Center) <= MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[0] * 64f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.025f)) || Main.LocalPlayer.dead || ((ModProjectile)this).Projectile.localAI[0] != 0f)
		{
			return;
		}
		int healAmount = (int)MathHelper.Max((float)Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().healBonus, 1f);
		if (Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().shieldHealth < 50)
		{
			ThoriumPlayer modPlayer = Main.LocalPlayer.GetModPlayer<ThoriumPlayer>();
			modPlayer.shieldHealth += healAmount;
			if (Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().shieldHealth >= 50)
			{
				Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().shieldHealth = 50;
			}
		}
		if (Main.LocalPlayer.statLife < Main.LocalPlayer.statLifeMax2)
		{
			HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.LocalPlayer, 1, 60);
		}
		NetMessage.SendData(16, -1, -1, (NetworkText)null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
		((ModProjectile)this).Projectile.localAI[0] += 1f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.DarkGreen;
		((Color)(ref lightColor)).A = 0;
		lightColor *= (float)((ModProjectile)this).Projectile.timeLeft * 0.025f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[0] / 16f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.025f), (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
