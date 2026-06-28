using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class UnstableNucleus : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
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
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Projectile p = enumerator.Current;
				if (((Entity)p).whoAmI == ((Entity)((ModProjectile)this).Projectile).whoAmI || !p.friendly || p.DamageType != ((ModProjectile)this).Projectile.DamageType)
				{
					continue;
				}
				for (int i = 0; i < p.MaxUpdates; i++)
				{
					Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
					if (!((Rectangle)(ref hitbox)).Intersects(new Rectangle((int)((float)((Entity)p).Hitbox.X + ((Entity)p).velocity.X * (float)i), (int)((float)((Entity)p).Hitbox.Y + ((Entity)p).velocity.Y * (float)i), ((Entity)p).Hitbox.Width, ((Entity)p).Hitbox.Height)))
					{
						continue;
					}
					int[] targets = findNearestTargets(1600f, 3);
					if (Main.myPlayer == p.owner)
					{
						for (int j = -1; j <= 1; j++)
						{
							Vector2 velocity = ((Entity)p).velocity;
							double num = (float)j * ((float)Math.PI / 4f);
							val = default(Vector2);
							Vector2 splitVelocity = Utils.RotatedBy(velocity, num, val);
							if (targets[j + 1] >= 0)
							{
								splitVelocity = Vector2.Normalize(((Entity)Main.npc[targets[j + 1]]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)p).velocity)).Length();
							}
							int q = Projectile.NewProjectile(((Entity)p).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, splitVelocity, p.type, p.damage, p.knockBack, p.owner, p.ai[0], p.ai[1], p.ai[2]);
							Main.projectile[q].localAI = p.localAI;
							NetMessage.SendData(27, -1, -1, (NetworkText)null, q, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						for (int k = -1; k <= 1; k++)
						{
							if (k != 0)
							{
								IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
								Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
								Vector2 velocity2 = ((Entity)p).velocity;
								double num2 = (float)k * ((float)Math.PI / 2f);
								val = default(Vector2);
								int q2 = Projectile.NewProjectile(source_FromThis, center, Utils.RotatedBy(velocity2, num2, val), ((ModProjectile)this).Projectile.type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, -2f, (float)p.extraUpdates, (float)p.timeLeft);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, q2, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
					SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)p).position, (SoundUpdateCallback)null);
					p.Kill();
					((ModProjectile)this).Projectile.Kill();
					return;
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < -1f)
		{
			((ModProjectile)this).Projectile.ai[0] = -1f;
			((ModProjectile)this).Projectile.extraUpdates = (int)((ModProjectile)this).Projectile.ai[1];
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft += (int)((ModProjectile)this).Projectile.ai[2];
			((ModProjectile)this).Projectile.ai[1] = (((ModProjectile)this).Projectile.ai[2] = 0f);
		}
		else if (((ModProjectile)this).Projectile.ai[0] < 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float maxRange = 800f;
			Enumerator<NPC> enumerator2 = Main.ActiveNPCs.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				NPC n = enumerator2.Current;
				if (n.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)n).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
				{
					maxRange = ((Entity)n).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					((ModProjectile)this).Projectile.ai[0] = ((Entity)n).whoAmI + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] > 0f)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 0f && ((ModProjectile)this).Projectile.ai[1] > 0f && ((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			Vector2 distanceTo = new Vector2(((ModProjectile)this).Projectile.ai[1], ((ModProjectile)this).Projectile.ai[2]) - ((Entity)((ModProjectile)this).Projectile).Center;
			float num3 = ((Vector2)(ref distanceTo)).Length();
			val = ((Entity)((ModProjectile)this).Projectile).Size;
			if (num3 <= ((Vector2)(ref val)).Length() * 0.5f)
			{
				((ModProjectile)this).Projectile.ai[1] = (((ModProjectile)this).Projectile.ai[2] = 0f);
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = distanceTo * 0.04f;
				if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 24f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 24f;
				}
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity + Vector2.Normalize(((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center);
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
			}
			else
			{
				((ModProjectile)this).Projectile.ai[0] = -1f;
			}
		}
		((ModProjectile)this).Projectile.frame = ((((ModProjectile)this).Projectile.ai[0] != 0f) ? 1 : 0);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			target.AddBuff(mor.Find<ModBuff>("RadiationDebuff").Type, 300, false);
		}
		target.AddBuff(20, 300, false);
	}

	private int[] findNearestTargets(float maxRange, int howMany)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		float maxDist = maxRange;
		int[] blacklist = new int[howMany];
		for (int i = 0; i < blacklist.Length; i++)
		{
			blacklist[i] = -1;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC n = enumerator.Current;
				if (n.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && !Array.Exists(blacklist, (int j) => j == ((Entity)n).whoAmI) && ((Entity)n).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxDist)
				{
					maxDist = ((Entity)n).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					blacklist[i] = ((Entity)n).whoAmI;
				}
			}
			maxDist = maxRange;
		}
		return blacklist;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		int height = texture.Height / 2;
		Random rng = new Random(((Entity)((ModProjectile)this).Projectile).whoAmI);
		float randomness = rng.Next(360);
		float rotationOffset = Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f) + (float)rng.Next(36) * 0.1f * (float)Math.PI;
		if (((Entity)((ModProjectile)this).Projectile).whoAmI % 2 == 0)
		{
			rotationOffset *= -1f;
		}
		Vector2 orbit = default(Vector2);
		((Vector2)(ref orbit))._002Ector((float)height, (float)(height * 3));
		if (((ModProjectile)this).Projectile.frame == 0)
		{
			DrawElectrons(lightColor, behind: true, 0f - randomness, orbit * 0.8f, ((ModProjectile)this).Projectile.rotation - rotationOffset, 4);
			DrawElectrons(lightColor, behind: true, randomness, orbit * 0.6f, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f + rotationOffset, 3);
		}
		DrawElectrons(lightColor, behind: true, 0f - randomness, orbit * 0.4f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f + rotationOffset, 2 + ((ModProjectile)this).Projectile.frame);
		DrawElectrons(lightColor, behind: true, randomness, orbit * 0.2f, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - rotationOffset, 1 + ((ModProjectile)this).Projectile.frame);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, height * ((ModProjectile)this).Projectile.frame, texture.Width, height), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)height) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (((ModProjectile)this).Projectile.frame == 0)
		{
			DrawElectrons(lightColor, behind: false, 0f - randomness, orbit * 0.8f, ((ModProjectile)this).Projectile.rotation - rotationOffset, 4);
			DrawElectrons(lightColor, behind: false, randomness, orbit * 0.6f, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f + rotationOffset, 3);
		}
		DrawElectrons(lightColor, behind: false, 0f - randomness, orbit * 0.4f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f + rotationOffset, 2 + ((ModProjectile)this).Projectile.frame);
		DrawElectrons(lightColor, behind: false, randomness, orbit * 0.2f, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - rotationOffset, 1 + ((ModProjectile)this).Projectile.frame);
		texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteGlow", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, (((ModProjectile)this).Projectile.frame > 0) ? new Color(32, 158, 88, 0) : new Color(54, 193, 59, 0), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * ((((ModProjectile)this).Projectile.frame > 0) ? 0.85f : 1.05f), (SpriteEffects)0, 0f);
		return false;
	}

	private void DrawElectrons(Color lightColor, bool behind, float spin, Vector2 orbit, float rotation, int count)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < count; i++)
		{
			DrawElectron(lightColor, behind, spin - MathHelper.ToDegrees((float)Math.PI * 2f * (float)i / (float)count), orbit, rotation);
		}
	}

	private void DrawElectron(Color lightColor, bool behind, float spin, Vector2 orbit, float rotation)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		float orbitTime = Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) - MathHelper.ToRadians(spin + (float)((Entity)((ModProjectile)this).Projectile).whoAmI * 1.8f);
		Vector2 orbitPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Utils.ToRotationVector2(orbitTime) * orbit, (double)rotation, default(Vector2)) - Main.screenPosition;
		int layerMode = Math.Sign(Utils.ToRotationVector2(orbitTime).X);
		if (behind ? (layerMode < 0) : (layerMode > 0))
		{
			Main.EntitySpriteDraw(texture, orbitPos, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + spin + rotation + orbitTime, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			return null;
		}
		return false;
	}
}
