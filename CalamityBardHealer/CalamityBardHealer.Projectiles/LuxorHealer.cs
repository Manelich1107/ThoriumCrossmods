using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace CalamityBardHealer.Projectiles;

public class LuxorHealer : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 12;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 12)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = (int)((float)((ModProjectile)this).Projectile.frameCounter / 3f);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft > 15)
			{
				((ModProjectile)this).Projectile.timeLeft = 15;
			}
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * ((float)((ModProjectile)this).Projectile.timeLeft / 15f);
		}
		else if (Main.netMode > 0)
		{
			if (((ModProjectile)this).Projectile.ai[1] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				float maxRange = 1600f;
				for (int i = 0; i < 255; i++)
				{
					if (i != ((ModProjectile)this).Projectile.owner && !Main.player[i].dead && ((Entity)Main.player[i]).active && ((Entity)Main.player[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == Main.player[((ModProjectile)this).Projectile.owner].team)
					{
						maxRange = ((Entity)Main.player[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[1] = i + 1;
					}
				}
				if (((ModProjectile)this).Projectile.ai[1] > 0f)
				{
					((ModProjectile)this).Projectile.ai[0] = 1f;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				if (Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1].dead || !((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1]).active)
				{
					((ModProjectile)this).Projectile.ai[0] = (((ModProjectile)this).Projectile.ai[1] = 0f);
				}
				else
				{
					Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
					if (((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Hitbox) && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1], 1 + PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).healBonus, 120) && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
					{
						((ModProjectile)this).Projectile.ai[1] = -1f;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
					else if (((ModProjectile)this).Projectile.timeLeft < 90 && ((ModProjectile)this).Projectile.timeLeft > 15)
					{
						((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((float)(-(((ModProjectile)this).Projectile.timeLeft - 90)) / 60f, 1f))) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f || ((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			if (((ModProjectile)this).Projectile.ai[1] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				float maxRange2 = 1600f;
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					if (Main.npc[j].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[j]).Center, 0, 0) && ((Entity)Main.npc[j]).Distance(Main.MouseWorld) < maxRange2)
					{
						maxRange2 = ((Entity)Main.npc[j]).Distance(Main.MouseWorld);
						((ModProjectile)this).Projectile.ai[1] = j + 1;
					}
				}
				if (((ModProjectile)this).Projectile.ai[1] > 0f)
				{
					((ModProjectile)this).Projectile.ai[0] = 2f;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				if (!Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1].CanBeChasedBy((object)this, false))
				{
					((ModProjectile)this).Projectile.ai[0] = (((ModProjectile)this).Projectile.ai[1] = 0f);
				}
				else if (((ModProjectile)this).Projectile.timeLeft < 90 && ((ModProjectile)this).Projectile.timeLeft > 15)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((float)(-(((ModProjectile)this).Projectile.timeLeft - 90)) / 60f, 1f))) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f || ((ModProjectile)this).Projectile.timeLeft > 90 || ((ModProjectile)this).Projectile.timeLeft < 15)
		{
			if (((ModProjectile)this).Projectile.localAI[0] == 0f)
			{
				int assignedRng;
				for (assignedRng = ((Entity)((ModProjectile)this).Projectile).whoAmI; assignedRng > 18; assignedRng -= 18)
				{
				}
				assignedRng -= 9;
				if (assignedRng > 0)
				{
					((ModProjectile)this).Projectile.localAI[0] = -1f;
				}
				else if (assignedRng < 0)
				{
					((ModProjectile)this).Projectile.localAI[0] = 1f;
				}
				else
				{
					((ModProjectile)this).Projectile.localAI[0] = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Math.PI / 8f * (0f - ((ModProjectile)this).Projectile.localAI[0])), default(Vector2));
			}
			else
			{
				((ModProjectile)this).Projectile.localAI[1] += ((ModProjectile)this).Projectile.localAI[0];
			}
			if (((ModProjectile)this).Projectile.localAI[1] < -9f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 0f - ((ModProjectile)this).Projectile.localAI[0];
				((ModProjectile)this).Projectile.localAI[1] = -9f;
			}
			else if (((ModProjectile)this).Projectile.localAI[1] > 9f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 0f - ((ModProjectile)this).Projectile.localAI[0];
				((ModProjectile)this).Projectile.localAI[1] = 9f;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(MathHelper.ToRadians(((ModProjectile)this).Projectile.localAI[1]) * 0.5f), default(Vector2));
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Color teal = Color.Teal;
		((Color)(ref teal)).A = 0;
		lightColor = teal;
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		Vector2 origin = new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f;
		SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.rotation >= -(float)Math.PI / 2f && ((ModProjectile)this).Projectile.rotation < (float)Math.PI / 2f) ? 2 : 0);
		Rectangle frame = default(Rectangle);
		((Rectangle)(ref frame))._002Ector(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]);
		for (int i = 0; i < 4; i++)
		{
			Vector2 offset = Utils.RotatedBy(Vector2.UnitX, (double)(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) + (float)i * ((float)Math.PI / 2f)), default(Vector2)) * 3f * fade - Main.screenPosition;
			for (int k = 1; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				int frames;
				for (frames = ((ModProjectile)this).Projectile.frame - k; frames < 0; frames += Main.projFrames[((ModProjectile)this).Projectile.type] + 1)
				{
				}
				float gradient = (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f + offset, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * frames, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.Lerp(lightColor, new Color(55, 55, 55, 0), MathHelper.SmoothStep(1f, 0f, gradient) * fade) * MathHelper.SmoothStep(1f, 0f, gradient) * fade, ((ModProjectile)this).Projectile.oldRot[k], origin, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1.25f, 0.75f, gradient) * fade * fade, (SpriteEffects)((((ModProjectile)this).Projectile.oldRot[k] >= -(float)Math.PI / 2f && ((ModProjectile)this).Projectile.oldRot[k] < (float)Math.PI / 2f) ? 2 : 0), 0f);
			}
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + offset, (Rectangle?)frame, lightColor * fade, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale * fade, spriteEffects, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + offset, (Rectangle?)frame, new Color(100, 100, 100, 0) * fade, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale * fade, spriteEffects, 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		((ModProjectile)this).Projectile.ai[0] = -1f;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.timeLeft >= 15 && ((ModProjectile)this).Projectile.ai[0] != -1f && ((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			return null;
		}
		return false;
	}
}
