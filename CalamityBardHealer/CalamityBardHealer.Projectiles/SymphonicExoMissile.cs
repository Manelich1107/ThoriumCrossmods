using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class SymphonicExoMissile : BardProjectile
{
	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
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

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.timeLeft < 270 || ((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			if (((ModProjectile)this).Projectile.ai[0] > 0f && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center) > 16f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).active)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((((ModProjectile)this).Projectile.ai[1] += 1f) / 120f, 1f))) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
			else
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
		else
		{
			if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
			{
				return;
			}
			float maxRange = 1600f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[0] = i + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] > 0f && ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1]).active)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			if (((Entity)((ModProjectile)this).Projectile).Distance(Main.MouseWorld) > 16f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				Vector2 val = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center);
				Vector2 val2 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(val, val2, ((float)(--projectile2.timeLeft) - 270f) / 30f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Main.rand.Next(-10, 11) * 0.0157f), default(Vector2));
		((ModProjectile)this).Projectile.ai[0] = ((Entity)target).whoAmI + 1;
		((ModProjectile)this).Projectile.ai[1] = 0f;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("MiracleBlight").Type, 600, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		float num = ((ModProjectile)this).Projectile.ai[2];
		if (num != 0f)
		{
			if (num != 1f)
			{
				if (num != 2f)
				{
					if (num != 3f)
					{
						if (num != 4f)
						{
							if (num != 5f)
							{
								if (num != 6f)
								{
									if (num != 7f)
									{
										if (num != 8f)
										{
											if (num != 9f)
											{
												if (num == 10f)
												{
													lightColor = new Color(200, 25, 255, 0);
												}
											}
											else
											{
												lightColor = new Color(255, 125, 255, 0);
											}
										}
										else
										{
											lightColor = new Color(125, 75, 255, 0);
										}
									}
									else
									{
										lightColor = new Color(50, 150, 255, 0);
									}
								}
								else
								{
									lightColor = new Color(50, 75, 255, 0);
								}
							}
							else
							{
								lightColor = new Color(0, 255, 255, 0);
							}
						}
						else
						{
							lightColor = new Color(110, 255, 0, 0);
						}
					}
					else
					{
						lightColor = new Color(175, 255, 25, 0);
					}
				}
				else
				{
					lightColor = new Color(250, 215, 0, 0);
				}
			}
			else
			{
				lightColor = new Color(255, 135, 40, 0);
			}
		}
		else
		{
			lightColor = new Color(255, 0, 0, 0);
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(glowTexture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)texture.Width * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, glowTexture.Height / 2, glowTexture.Width, glowTexture.Height / 2), lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)(glowTexture.Width / 2), 0f), new Vector2(0.8f, 1.6f - Utils.RotatedBy(Vector2.UnitY, (double)(((float)((Entity)((ModProjectile)this).Projectile).whoAmI + Main.GlobalTimeWrappedHourly) * ((float)Math.PI * 2f)), default(Vector2)).X * 0.1f) * ((ModProjectile)this).Projectile.scale * 0.9f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(glowTexture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)texture.Width * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, glowTexture.Height / 2, glowTexture.Width, glowTexture.Height / 2), new Color(100, 100, 100, 0), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)(glowTexture.Width / 2), 0f), new Vector2(0.8f, 1.6f + Utils.RotatedBy(Vector2.UnitY, (double)(((float)((Entity)((ModProjectile)this).Projectile).whoAmI + Main.GlobalTimeWrappedHourly) * ((float)Math.PI * 2f)), default(Vector2)).Y * 0.1f) * ((ModProjectile)this).Projectile.scale * 0.7f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
