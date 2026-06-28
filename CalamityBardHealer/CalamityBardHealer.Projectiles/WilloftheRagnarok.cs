using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class WilloftheRagnarok : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override string GlowTexture => "CalamityBardHealer/Projectiles/Sparkle";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 60;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void AI()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float num = ((ModProjectile)this).Projectile.ai[2];
		if (num != 0f)
		{
			if (num != 1f)
			{
				if (num == 2f)
				{
					if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
					{
						((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
						((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
						((ModProjectile)this).Projectile.localAI[2] = 30f;
						((ModProjectile)this).Projectile.timeLeft = 180;
					}
					if (((ModProjectile)this).Projectile.localAI[2] > 0f)
					{
						((ModProjectile)this).Projectile.localAI[2] -= 1f;
					}
					if (((ModProjectile)this).Projectile.ai[1] > 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((((ModProjectile)this).Projectile.ai[0] += 1f) / 60f, 1f) * 0.5f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
					}
				}
			}
			else
			{
				if (((ModProjectile)this).Projectile.timeLeft == 10 && Main.myPlayer == ((Entity)player).whoAmI)
				{
					int who = 0;
					float maxRange = 3200f;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
						{
							maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
							who = i + 1;
						}
					}
					Vector2 spawnPos = Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[0], ((ModProjectile)this).Projectile.oldPos[10], 0.5f) + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f;
					int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), spawnPos, Vector2.Normalize(Main.MouseWorld - spawnPos) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length(), ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, (float)who, 2f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				if (((ModProjectile)this).Projectile.timeLeft < 30)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]) * 18f), default(Vector2));
				}
				else
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(0f - ((ModProjectile)this).Projectile.ai[1]), default(Vector2));
				}
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.ToRotationVector2(((ModProjectile)this).Projectile.ai[0] - (float)Math.PI / 2f * ((ModProjectile)this).Projectile.ai[1]) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 25)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.ToRotationVector2(((ModProjectile)this).Projectile.ai[0]) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]) * 4f), default(Vector2));
			if (Main.myPlayer == ((Entity)player).whoAmI && (((ModProjectile)this).Projectile.timeLeft - 3) % 6 == 0)
			{
				int p2 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Math.PI / 2f * (0f - ((ModProjectile)this).Projectile.ai[1])), default(Vector2)), ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, ((ModProjectile)this).Projectile.ai[1], 1f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("GodSlayerInferno").Type, 600, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f) * (MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 30f) / 30f);
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f + Utils.NextVector2Circular(Main.rand, (float)i, (float)i) / (float)((ModProjectile)this).Projectile.oldPos.Length - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, ((ModProjectile)this).Projectile.oldRot[i] + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(MathHelper.Lerp(((ModProjectile)this).Projectile.scale * 0.65f, 0.05f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 0.5f, (SpriteEffects)0, 0f);
		if (((ModProjectile)this).Projectile.localAI[0] == 0f || ((ModProjectile)this).Projectile.localAI[1] == 0f || ((ModProjectile)this).Projectile.localAI[2] <= 0f)
		{
			return false;
		}
		fade = MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f) * (((ModProjectile)this).Projectile.localAI[2] / 30f);
		Main.EntitySpriteDraw(texture, new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 0.5f, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Projectile_657", (AssetRequestMode)2);
		fade = Utils.RotatedBy(Vector2.UnitX, (double)(fade * (float)Math.PI), default(Vector2)).Y;
		Main.EntitySpriteDraw(texture, new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * fade, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 0.5f, (SpriteEffects)0, 0f);
		return false;
	}
}
