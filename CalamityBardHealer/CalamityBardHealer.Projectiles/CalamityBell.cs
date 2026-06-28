using System;
using CalamityBardHealer.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class CalamityBell : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.light = 1f;
	}

	public override void AI()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.HasBuff(ModContent.BuffType<global::CalamityBardHealer.Buffs.CalamityBell>()))
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Top - Vector2.UnitY * (float)((Entity)((ModProjectile)this).Projectile).height;
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				if ((player.itemAnimation > 0 || player.itemTime > 0 || player.channel) && (((ModProjectile)this).Projectile.localAI[0] += 1f) > 600f)
				{
					((ModProjectile)this).Projectile.localAI[0] = 0f;
					((ModProjectile)this).Projectile.localAI[1] += 1f;
				}
				if (((ModProjectile)this).Projectile.localAI[1] > 0f)
				{
					if (((ModProjectile)this).Projectile.localAI[1] > 60f)
					{
						int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("God Slayer Deathsinger's Cowl"), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).velocity, ModContent.ProjectileType<CalamityBellRing>(), 7500, 10f, ((Entity)player).whoAmI, 20f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
						((ModProjectile)this).Projectile.localAI[1] = 0f;
					}
					else
					{
						((ModProjectile)this).Projectile.localAI[1] += 1f;
					}
				}
			}
			if (((ModProjectile)this).Projectile.localAI[0] > 480f)
			{
				if (((ModProjectile)this).Projectile.localAI[2] < 60f)
				{
					((ModProjectile)this).Projectile.localAI[2] += 1f;
				}
			}
			else if (((ModProjectile)this).Projectile.localAI[1] == 0f && ((ModProjectile)this).Projectile.localAI[2] > 0f)
			{
				((ModProjectile)this).Projectile.localAI[2] -= 1f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		if (((ModProjectile)this).Projectile.localAI[1] < 40f)
		{
			center.Y -= MathHelper.SmoothStep(0f, (float)((Entity)((ModProjectile)this).Projectile).width, ((ModProjectile)this).Projectile.localAI[1] / 40f);
		}
		else if (((ModProjectile)this).Projectile.localAI[1] < 55f)
		{
			center.Y -= ((Entity)((ModProjectile)this).Projectile).width;
		}
		else
		{
			center.Y -= MathHelper.SmoothStep((float)((Entity)((ModProjectile)this).Projectile).width, 0f, (((ModProjectile)this).Projectile.localAI[1] - 55f) / 5f);
		}
		float rotation = MathHelper.Lerp(Utils.RotatedBy(Vector2.UnitX, (double)(Main.GlobalTimeWrappedHourly * (float)Math.PI), default(Vector2)).Y * ((float)Math.PI / 4f) * 0.2f, 0f, ((ModProjectile)this).Projectile.localAI[1] / 60f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.localAI[2] > 0f)
		{
			for (int i = 0; i < 4; i++)
			{
				Main.EntitySpriteDraw(texture, center + Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 2f * (float)i), default(Vector2)) * MathHelper.SmoothStep(4f, 8f, Utils.RotatedBy(Vector2.UnitY, (double)(((ModProjectile)this).Projectile.localAI[1] / 60f * (float)Math.PI), default(Vector2)).X), (Rectangle?)null, new Color(255, 0, 255, 0) * (((ModProjectile)this).Projectile.localAI[2] / 60f) * (((ModProjectile)this).Projectile.localAI[2] / 60f), rotation, Utils.Size(texture) / 2f, 1f, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, center, (Rectangle?)null, Color.White, rotation, Utils.Size(texture) / 2f, 1f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
