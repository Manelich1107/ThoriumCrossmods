using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ObliteratorRay : ModProjectile
{
	public override string Texture => "ThoriumRework/Projectiles/Sparkle";

	public override string GlowTexture => "ThoriumRework/Projectiles/Ray";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().Obliterator;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 1200;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.MaxUpdates = (((ModProjectile)this).Projectile.timeLeft = 180);
	}

	public override void AI()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Expected O, but got Unknown
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		int ultrakill = -1;
		Mod calamity = default(Mod);
		ModProjectile coin = default(ModProjectile);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && calamity.TryFind<ModProjectile>("RicoshotCoin", ref coin))
		{
			ultrakill = coin.Type;
		}
		List<int> canHitProj = new List<int>
		{
			158,
			159,
			160,
			161,
			ModContent.ProjectileType<Obliterator>()
		};
		if (ultrakill >= 0)
		{
			canHitProj.Add(ultrakill);
		}
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((Entity)((ModProjectile)this).Projectile).Center.X;
			((ModProjectile)this).Projectile.localAI[1] = ((Entity)((ModProjectile)this).Projectile).Center.Y;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f || (((ModProjectile)this).Projectile.timeLeft <= 2 && ((ModProjectile)this).Projectile.ai[0] == 0f))
		{
			((ModProjectile)this).Projectile.extraUpdates = 0;
			((ModProjectile)this).Projectile.timeLeft = 2;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			if (((ModProjectile)this).Projectile.ai[0] < 5f * (float)((ModProjectile)this).Projectile.MaxUpdates && ((ModProjectile)this).Projectile.ai[0] % (float)((ModProjectile)this).Projectile.MaxUpdates == 0f)
			{
				Vector2 beamDir = Vector2.Normalize(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - ((Entity)((ModProjectile)this).Projectile).Center) * -5f;
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
					MovementVector = Utils.RotatedBy(beamDir, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.4f), default(Vector2)),
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Orange).X * 255f)
				}, (int?)null);
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]),
					MovementVector = Utils.RotatedBy(beamDir, (double)(Utils.NextFloat(Main.rand, -(float)Math.PI / 2f, (float)Math.PI / 2f) * 0.8f), default(Vector2)),
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Orange).X * 255f)
				}, (int?)null);
			}
			if (((ModProjectile)this).Projectile.ai[0] < 15f * (float)((ModProjectile)this).Projectile.MaxUpdates)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).active = false;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				if (!canHitProj.Contains(Main.projectile[i].type))
				{
					continue;
				}
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (!((Rectangle)(ref hitbox)).Intersects(((Entity)Main.projectile[i]).Hitbox) || !((Entity)Main.projectile[i]).active)
				{
					continue;
				}
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					int who = 0;
					float maxRange = 1600f;
					for (int j = 0; j < Main.maxNPCs; j++)
					{
						if (Main.npc[j].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[j]).Center, 0, 0) && ((Entity)Main.npc[j]).Distance(Main.MouseWorld) < maxRange)
						{
							maxRange = ((Entity)Main.npc[j]).Distance(Main.MouseWorld);
							who = j + 1;
						}
					}
					int countCoins = 0;
					for (int k = 0; k < Main.maxProjectiles; k++)
					{
						if (((Entity)Main.projectile[k]).active && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.projectile[k]).Center, 0, 0) && canHitProj.Contains(Main.projectile[k].type) && k != i)
						{
							maxRange = ((Entity)Main.projectile[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
							who = k + 1001;
							countCoins++;
						}
					}
					if (countCoins == 1)
					{
						if (ultrakill >= 0 && Main.projectile[i].type == ultrakill)
						{
							CombatText.NewText(new Rectangle((int)((Entity)Main.LocalPlayer).Center.X - 16, (int)((Entity)Main.LocalPlayer).position.Y + 8, 32, 8), Color.Cyan, "+ULTRARICOSHOT", false, false);
						}
						Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).oldVelocity), 8f, 8f, 20, 3200f, "ULTRARICOSHOT"));
					}
					if (((ModProjectile)this).Projectile.ai[1] < 10f)
					{
						((ModProjectile)this).Projectile.ai[1] += 1f;
					}
					int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(((who > 1000) ? ((Entity)Main.projectile[who - 1001]).Center : ((who > 0) ? ((Entity)Main.npc[who - 1]).Center : Main.MouseWorld)) - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length(), ((ModProjectile)this).Type, (int)(((ModProjectile)this).Projectile.ai[1] * (float)((ModProjectile)this).Projectile.originalDamage), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, ((ModProjectile)this).Projectile.ai[1], 0f);
					Main.projectile[z].originalDamage = ((ModProjectile)this).Projectile.originalDamage;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				Main.projectile[i].ai[0] = 0f;
				Main.projectile[i].Kill();
				Main.projectile[i].netUpdate = true;
				break;
			}
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		canHitProj.Clear();
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D[] texture = (Texture2D[])(object)new Texture2D[2]
		{
			ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value,
			ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value
		};
		Vector2 endPos = default(Vector2);
		((Vector2)(ref endPos))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		Vector2 startPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 length = endPos - startPos;
		float rotation = Utils.ToRotation(length);
		float distance = ((Vector2)(ref length)).Length();
		for (int i = 0; i < 2; i++)
		{
			Vector2 unitX = Vector2.UnitX;
			double num = ((ModProjectile)this).Projectile.ai[0] / (15f * (float)((ModProjectile)this).Projectile.MaxUpdates) * (float)Math.PI;
			Vector2 val = default(Vector2);
			float laserSize = Utils.RotatedBy(unitX, num, val).Y * ((ModProjectile)this).Projectile.scale;
			if (i > 0)
			{
				lightColor = new Color(200, 200, 200, 0);
			}
			else
			{
				lightColor = Color.Lerp(Color.Gold, Color.Orange, laserSize);
			}
			float num2 = laserSize;
			val = new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
			laserSize = num2 * (0.075f * ((Vector2)(ref val)).Length());
			if (i > 0)
			{
				laserSize *= 0.5f;
			}
			Main.EntitySpriteDraw(texture[0], startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture[0].Width, texture[0].Height - 1), lightColor * laserSize * (float)(i + 1), rotation - (float)Math.PI / 2f, new Vector2((float)texture[0].Width * 0.5f, (float)(texture[0].Height - 1)), new Vector2(((ModProjectile)this).Projectile.scale, 0.25f) * laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[0], startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture[0].Height - 1, texture[0].Width, 1), lightColor * laserSize * (float)(i + 1), rotation - (float)Math.PI / 2f, new Vector2((float)texture[0].Width * 0.5f, 0f), new Vector2(((ModProjectile)this).Projectile.scale * laserSize, distance), (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[0], endPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture[0].Width, texture[0].Height - 1), lightColor * laserSize * (float)(i + 1), rotation + (float)Math.PI / 2f, new Vector2((float)texture[0].Width * 0.5f, (float)(texture[0].Height - 1)), new Vector2(((ModProjectile)this).Projectile.scale, 0.25f) * laserSize, (SpriteEffects)0, 0f);
			lightColor *= 0.5f;
			Main.EntitySpriteDraw(texture[1], startPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[1], startPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[1], endPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture[1], endPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
		}
		return false;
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

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = false;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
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
