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

public class PurgedSoul : ModProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Rogue/LostSoulFriendly";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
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
				12,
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
		((ModProjectile)this).Projectile.ArmorPenetration = 150;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 12)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = (int)((float)((ModProjectile)this).Projectile.frameCounter / 3f);
		if (((ModProjectile)this).Projectile.ai[1] < 0f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft > 295 && ((ModProjectile)this).Projectile.ai[1] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				float maxRange = 3200f;
				for (int i = 0; i < 255; i++)
				{
					if (i != ((ModProjectile)this).Projectile.owner && !Main.player[i].dead && ((Entity)Main.player[i]).active && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.player[i]).Center, 0, 0) && ((Entity)Main.player[i]).Distance(Main.MouseWorld) < maxRange && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == Main.player[((ModProjectile)this).Projectile.owner].team)
					{
						maxRange = ((Entity)Main.player[i]).Distance(Main.MouseWorld);
						((ModProjectile)this).Projectile.ai[1] = i + 1;
					}
				}
				if (((ModProjectile)this).Projectile.ai[1] > 0f)
				{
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
					if (((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Hitbox))
					{
						if (HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1], 9, 120) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
						{
							((ModProjectile)this).Projectile.ai[1] = -1f;
							((ModProjectile)this).Projectile.Kill();
							((ModProjectile)this).Projectile.netUpdate = true;
						}
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((((ModProjectile)this).Projectile.ai[0] += 1f) / 60f, 1f) * 0.75f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
					}
				}
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 295 && ((ModProjectile)this).Projectile.ai[1] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float maxRange2 = 3200f;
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
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			if (!Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1].CanBeChasedBy((object)this, false))
			{
				((ModProjectile)this).Projectile.ai[0] = (((ModProjectile)this).Projectile.ai[1] = 0f);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((((ModProjectile)this).Projectile.ai[0] += 1f) / 60f, 1f) * 0.75f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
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
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			int healAmount = (int)(ModContent.GetInstance<BalanceConfig>().healing * 3f);
			PlayerHelper.HealLife(Main.player[((ModProjectile)this).Projectile.owner], healAmount, Main.player[((ModProjectile)this).Projectile.owner], true, true);
			PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).mostRecentHeal = healAmount;
			PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).mostRecentHealer = ((ModProjectile)this).Projectile.owner;
		}
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("WhisperingDeath").Type, 180, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		lightColor = ((((ModProjectile)this).Projectile.ai[2] == 0f) ? new Color(255, 55, 55, 255) : new Color(200, 200, 255, 255));
		Vector2 origin = new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) * 0.5f;
		for (int k = 1; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			int frames;
			for (frames = ((ModProjectile)this).Projectile.frame - k; frames < 0; frames += Main.projFrames[((ModProjectile)this).Projectile.type] + 1)
			{
			}
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * frames, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.Lerp(lightColor, new Color(55, 55, 55, 0), MathHelper.Lerp(1f, 0f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * fade) * MathHelper.Lerp(1f, 0f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * fade, ((ModProjectile)this).Projectile.oldRot[k], origin, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1.25f, 0.75f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * fade, (SpriteEffects)((((ModProjectile)this).Projectile.oldRot[k] >= -(float)Math.PI / 2f && ((ModProjectile)this).Projectile.oldRot[k] < (float)Math.PI / 2f) ? 2 : 0), 0f);
		}
		SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.rotation >= -(float)Math.PI / 2f && ((ModProjectile)this).Projectile.rotation < (float)Math.PI / 2f) ? 2 : 0);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor * fade, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale * fade, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), ((((ModProjectile)this).Projectile.ai[2] == 0f) ? new Color(100, 0, 0, 0) : new Color(100, 100, 100, 0)) * fade, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale * fade + Utils.RotatedBy(Vector2.UnitX, (double)(Main.GlobalTimeWrappedHourly * (float)Math.PI), default(Vector2)).Y * 0.1f, spriteEffects, 0f);
		return false;
	}
}
