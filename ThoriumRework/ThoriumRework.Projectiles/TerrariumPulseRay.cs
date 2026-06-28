using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class TerrariumPulseRay : ModProjectile
{
	public override string Texture => "ThoriumRework/Projectiles/Sparkle";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().TerrariumPulseRifle;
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
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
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
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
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
					if (ultrakill >= 0 && Main.projectile[i].type == ultrakill)
					{
						int countCoins = 0;
						for (int k = 0; k < Main.maxProjectiles; k++)
						{
							if (((Entity)Main.projectile[k]).active && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.projectile[k]).Center, 0, 0) && Main.projectile[k].type == ultrakill && k != i)
							{
								maxRange = ((Entity)Main.projectile[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
								who = k + 1001;
								countCoins++;
							}
						}
						if (countCoins == 1)
						{
							CombatText.NewText(new Rectangle((int)((Entity)Main.LocalPlayer).Center.X - 16, (int)((Entity)Main.LocalPlayer).position.Y + 8, 32, 8), Color.Cyan, "+ULTRARICOSHOT", false, false);
							Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).oldVelocity), 8f, 8f, 20, 3200f, "ULTRARICOSHOT"));
						}
					}
					if (((ModProjectile)this).Projectile.ai[1] < 5f)
					{
						((ModProjectile)this).Projectile.ai[1] += 1f;
					}
					int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Normalize(((who > 1000) ? ((Entity)Main.projectile[who - 1001]).Center : ((who > 0) ? ((Entity)Main.npc[who - 1]).Center : Main.MouseWorld)) - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length(), ((ModProjectile)this).Type, (int)(5f * (float)((ModProjectile)this).Projectile.damage / ((ModProjectile)this).Projectile.ai[1]), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, ((ModProjectile)this).Projectile.ai[1], 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
					if (Main.projectile[i].type == ModContent.ProjectileType<Obliterator>())
					{
						Main.projectile[i].ai[0] = 0f;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, i, 0f, 0f, 0f, 0, 0, 0);
					}
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				Main.projectile[i].Kill();
				break;
			}
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		canHitProj.Clear();
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 2; i++)
		{
			float laserSize = ((ModProjectile)this).Projectile.ai[0] / (15f * (float)((ModProjectile)this).Projectile.MaxUpdates);
			if (i > 0)
			{
				lightColor = new Color(200, 200, 200, 0);
			}
			else
			{
				lightColor = Main.hslToRgb(MathHelper.Lerp(1f, 0f, laserSize), 1f, 0.25f, byte.MaxValue);
			}
			Vector2 unitX = Vector2.UnitX;
			double num = laserSize * (float)Math.PI;
			Vector2 val = default(Vector2);
			float num2 = Utils.RotatedBy(unitX, num, val).Y * ((ModProjectile)this).Projectile.scale * 0.075f;
			val = ((Entity)((ModProjectile)this).Projectile).Size;
			laserSize = num2 * ((Vector2)(ref val)).Length();
			if (i > 0)
			{
				laserSize *= 0.5f;
			}
			Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - ((Entity)((ModProjectile)this).Projectile).Center) - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(laserSize, Vector2.Distance(new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]), ((Entity)((ModProjectile)this).Projectile).Center)), (SpriteEffects)0, 0f);
			lightColor *= 0.5f;
			texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture) * 0.5f, laserSize, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, new Vector2(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]) - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture) * 0.5f, laserSize, (SpriteEffects)0, 0f);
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Projectile p = Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, ((Entity)((ModProjectile)this).Projectile).velocity, (int)((ModProjectile)this).Projectile.ai[2], ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		if (p.penetrate == 1)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		p.usesLocalNPCImmunity = true;
		p.localNPCHitCooldown = -1;
		p.penetrate = 1;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)p).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		p.Damage();
		((Entity)p).Center = ((Entity)((ModProjectile)this).Projectile).Center;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)p).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		p.Kill();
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
