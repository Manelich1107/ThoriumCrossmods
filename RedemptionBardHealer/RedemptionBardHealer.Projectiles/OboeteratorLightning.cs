using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RedemptionBardHealer.Projectiles;

public class OboeteratorLightning : BardProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/RedLightning";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 1800;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
		((ModProjectile)this).Projectile.extraUpdates = (((ModProjectile)this).Projectile.timeLeft = 180);
	}

	public override void AI()
	{
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			if (player.GetModPlayer<ThoriumPlayer>().accWindHoming && Main.myPlayer == ((Entity)player).whoAmI)
			{
				int who = -1;
				float maxRange = 640f * MathHelper.Clamp(((StatModifier)(ref player.GetModPlayer<ThoriumPlayer>().bardHomingRangeBonus)).ApplyTo(1f) + 1f, 0f, 1f);
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
					{
						maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
						who = i;
					}
				}
				if (who >= 0)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[who]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Clamp(((StatModifier)(ref player.GetModPlayer<ThoriumPlayer>().bardHomingSpeedBonus)).ApplyTo(1f) - 1f, 0f, 1f))) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
			((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f || (((ModProjectile)this).Projectile.timeLeft <= 2 && ((ModProjectile)this).Projectile.ai[0] == 0f))
		{
			((ModProjectile)this).Projectile.extraUpdates = 0;
			((ModProjectile)this).Projectile.timeLeft = 2;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			if (((ModProjectile)this).Projectile.ai[0] < 15f * (float)((ModProjectile)this).Projectile.MaxUpdates)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		Vector2 startPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 endPos = default(Vector2);
		((Vector2)(ref endPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		float scale = Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] / (15f * (float)((ModProjectile)this).Projectile.MaxUpdates) * (float)Math.PI), default(Vector2)).Y;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteGlow", (AssetRequestMode)2);
		lightColor = Color.Lerp(new Color(255, 146, 135, 0), new Color(223, 62, 55, 0), scale) * 0.3f;
		scale *= ((ModProjectile)this).Projectile.scale;
		Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture.Width / 2, texture.Height), lightColor, Utils.ToRotation(endPos - startPos), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture.Width / 2, texture.Height), lightColor, Utils.ToRotation(startPos - endPos), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		lightColor = Color.White;
		Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
		scale *= 0.5f;
		List<Vector2> arcPoints = new List<Vector2>();
		int arcCount = (int)(Vector2.Distance(startPos, endPos) / 32f);
		for (int i = 1; i < arcCount; i++)
		{
			arcPoints.Add(Vector2.SmoothStep(startPos, endPos, (float)i / (float)arcCount) + Utils.NextVector2Circular(Main.rand, (float)texture.Width, (float)texture.Height) * ((ModProjectile)this).Projectile.scale);
		}
		for (int j = 0; j < arcPoints.Count; j++)
		{
			Main.EntitySpriteDraw(texture, ((j > 0) ? arcPoints[j - 1] : startPos) - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		for (int k = 0; k < arcPoints.Count; k++)
		{
			if (k > 0)
			{
				startPos = arcPoints[k - 1];
			}
			if (k < arcPoints.Count - 1)
			{
				endPos = arcPoints[k];
			}
			else
			{
				((Vector2)(ref endPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
			}
			Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit)
		{
			Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().HealInspiration(1, false);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] / (15f * (float)((ModProjectile)this).Projectile.MaxUpdates) * (float)Math.PI), default(Vector2)).Y * (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale, ref point);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = false;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(((ModProjectile)this).Projectile.localAI[0]);
		writer.Write(((ModProjectile)this).Projectile.localAI[1]);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		((ModProjectile)this).Projectile.localAI[0] = reader.ReadSingle();
		((ModProjectile)this).Projectile.localAI[1] = reader.ReadSingle();
	}
}
