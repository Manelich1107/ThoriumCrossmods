using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class FalseSun : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				15,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 160);
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 17;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 17;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			else if (npc.ai[0] == 6f && npc.ai[1] < 220f)
			{
				((ModProjectile)this).Projectile.timeLeft = 17;
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
			((Entity)((ModProjectile)this).Projectile).position.Y -= MathHelper.SmoothStep((float)(((Entity)npc).width + 40), 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		}
		if (!((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsActive() && Main.UseHeatDistortion && ((ModProjectile)this).Projectile.alpha == 0)
		{
			((EffectManager<Filter>)(object)Filters.Scene).Activate("HeatDistortion", default(Vector2), Array.Empty<object>());
			((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].GetShader().UseIntensity(2f);
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
		float fade = MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		float scale = MathHelper.SmoothStep(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		for (int k = 0; k < 72; k++)
		{
			Color glowColor = (Color)((k < 36) ? new Color(255, 186, 0, 0) : (new Color(255, 120, 0, 0) * 0.5f)) * fade;
			float rotation = Main.GlobalTimeWrappedHourly * MathHelper.ToRadians(5f) + MathHelper.ToRadians(10f) * (float)k;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(rotation) * ((ModProjectile)this).Projectile.scale * scale * 80f - Main.screenPosition, (Rectangle?)null, glowColor, rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * scale * ((k < 36) ? 0.5f : 1f), (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(rotation) * ((ModProjectile)this).Projectile.scale * scale * 80f - Main.screenPosition, (Rectangle?)null, glowColor, rotation + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * scale * new Vector2(0.75f, Utils.RotatedBy(Vector2.UnitY, (double)(Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f)), default(Vector2)).X * 0.2f + 1f) * ((k < 36) ? 0.5f : 1f), (SpriteEffects)0, 0f);
			rotation = Main.GlobalTimeWrappedHourly * MathHelper.ToRadians(5f) + MathHelper.ToRadians(10f) * ((float)k + 0.5f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(rotation) * ((ModProjectile)this).Projectile.scale * scale * 80f - Main.screenPosition, (Rectangle?)null, glowColor, rotation + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * scale * new Vector2(0.75f, (Utils.RotatedBy(Vector2.UnitX, (double)(Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f)), default(Vector2)).X * 0.2f + 1f) * 0.75f) * ((k < 36) ? 0.5f : 1f), (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 120, 0, 255) * fade * 2f, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * scale * 2f, (SpriteEffects)0, 0f);
		for (int i = 0; i < 20; i++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 120, 0, 0) * fade * 0.1f, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * scale * (2f - (float)i * 0.05f * scale), (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Flash", (AssetRequestMode)2);
		lightColor = new Color(255, 120, 0, 0) * 0.5f * fade * ModContent.GetInstance<ReworkConfig>().overlay;
		Main.EntitySpriteDraw(texture, Vector2.Zero, (Rectangle?)null, lightColor, 0f, Vector2.Zero, Utils.ToVector2(Main.ScreenSize), (SpriteEffects)0, 0f);
		if (!((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsActive() && Main.UseHeatDistortion && ((ModProjectile)this).Projectile.alpha == 0)
		{
			((EffectManager<Filter>)(object)Filters.Scene).Activate("HeatDistortion", default(Vector2), Array.Empty<object>());
		}
		if (((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsActive())
		{
			((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].GetShader().UseIntensity(2f);
			((EffectManager<Filter>)(object)Filters.Scene)["HeatDistortion"].IsHidden = false;
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
