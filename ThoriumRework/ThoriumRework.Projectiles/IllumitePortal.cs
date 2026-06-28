using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class IllumitePortal : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_656";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			if (!ModContent.GetInstance<ItemReworksConfig>().IllumiteBarrage && !ModContent.GetInstance<ItemReworksConfig>().IllumiteBlaster)
			{
				return ModContent.GetInstance<ItemReworksConfig>().IllumiteShotbow;
			}
			return true;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 17;
		}
		else
		{
			Mod thorium = default(Mod);
			if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && player.HeldItem.type != thorium.Find<ModItem>("IllumiteBarrage").Type && player.HeldItem.type != thorium.Find<ModItem>("IllumiteBlaster").Type && player.HeldItem.type != thorium.Find<ModItem>("IllumiteShotbow").Type && ((ModProjectile)this).Projectile.timeLeft > 15)
			{
				((ModProjectile)this).Projectile.timeLeft = 15;
			}
			if (((ModProjectile)this).Projectile.alpha > 15)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.alpha -= 17;
			}
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ((ModProjectile)this).Projectile.timeLeft % (int)((ModProjectile)this).Projectile.ai[1] == 0 && ((ModProjectile)this).Projectile.timeLeft > 15)
		{
			int who = 0;
			float maxRange = 1200f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = i + 1;
				}
			}
			if (who > 0)
			{
				int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(((Entity)Main.npc[who - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * player.HeldItem.shootSpeed, (int)((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			}
			else
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
			}
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		projectile4.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction / 15f;
		Projectile projectile5 = ((ModProjectile)this).Projectile;
		((Entity)projectile5).position = ((Entity)projectile5).position + ((Entity)player).velocity;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Void", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Black, Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.125f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(84, 47, 105, 0), Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(250, 136, 189, 0), Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.9f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)1, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(186, 97, 183, 0), Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.8f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(253, 196, 223, 0), Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.7f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)1, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(229, 37, 114, 0), Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 4f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.6f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(240, 207, 233, 0), Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), (SpriteEffects)1, 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
