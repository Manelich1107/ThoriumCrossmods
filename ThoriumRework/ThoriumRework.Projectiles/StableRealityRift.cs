using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class StableRealityRift : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_657";

	public override string GlowTexture => "ThoriumRework/Projectiles/Sparkle";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 800;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() >= 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		}
		else
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0f;
			}
			if (!Main.LocalPlayer.HasBuff(ModContent.BuffType<LucidRetaliation>()) && ((ModProjectile)this).Projectile.timeLeft > 15 && ((ModProjectile)this).Projectile.timeLeft < 525 && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.LocalPlayer).Center) < 64f)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 30f, Main.rgbToHsl(Color.Purple).X, 0f);
				Main.projectile[p].localAI[0] = 1f;
				Main.projectile[p].localAI[1] = 0.6f;
				if (Main.netMode == 0 && ((ModProjectile)this).Projectile.timeLeft > 15)
				{
					((ModProjectile)this).Projectile.timeLeft = 15;
				}
				Main.LocalPlayer.AddBuff(ModContent.BuffType<LucidRetaliation>(), 1200, false, false);
			}
			if (((ModProjectile)this).Projectile.alpha > 0 && ((ModProjectile)this).Projectile.timeLeft > 15 && ((ModProjectile)this).Projectile.timeLeft < 540)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.alpha -= 17;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha += 17;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		for (int k = 0; k < 50; k++)
		{
			Color glowColor = Color.Lerp(new Color(228, 255, 228, 255), new Color(188, 109, 219, 0), (float)k / 50f) * ((float)k / 50f) * fade;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, glowColor, Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / ((float)k / 50f + 1f) + MathHelper.ToRadians((float)k * 15f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.05f * (float)k, (SpriteEffects)0, 0f);
		}
		fade = MathHelper.Lerp(0.5f, 1f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			fade = (float)((ModProjectile)this).Projectile.timeLeft / 30f;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(188, 109, 219, 0), Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 2f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(228, 255, 228, 0), Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		fade = MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f) * MathHelper.Min(((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.LocalPlayer).Center), 160f) / 160f;
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			fade = (float)((ModProjectile)this).Projectile.timeLeft / 30f;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)Main.LocalPlayer).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2, texture.Width, texture.Height / 2), new Color(224, 166, 234, 0) * fade * 0.5f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.LocalPlayer).Center) - (float)Math.PI / 2f, new Vector2((float)(texture.Width / 2), 0f), new Vector2(0.5f, fade * 6f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)Main.LocalPlayer).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2, texture.Width, texture.Height / 2), new Color(188, 109, 219, 0) * fade * 0.25f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.LocalPlayer).Center) - (float)Math.PI / 2f, new Vector2((float)(texture.Width / 2), 0f), new Vector2(0.25f, fade * 8f), (SpriteEffects)0, 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overPlayers.Add(index);
	}
}
