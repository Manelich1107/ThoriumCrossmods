using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Thrower;

public class VoltHatchetPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects effects = (SpriteEffects)(!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f));
		Texture2D texture2D = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Thrower/VoltHatchetPro_Effect", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = new Color(255, 255, 255, 50) * 0.4f * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f, effects, 0f);
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] = 1f;
		((ModProjectile)this).Projectile.NetSync();
		if (Utils.NextBool(Main.rand, 5))
		{
			target.AddBuff(ModContent.BuffType<Paralyzed>(), 60, false);
			SoundEngine.PlaySound(ref ThoriumSounds.ParalyzeSound, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 113, 0f, 0f, 100, default(Color), 1.25f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-50, 51);
				int num8 = Main.rand.Next(-50, 51);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
			}
		}
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.3f, 0.35f);
		if (((ModProjectile)this).Projectile.soundDelay == 0)
		{
			((ModProjectile)this).Projectile.soundDelay = 8;
			SoundEngine.PlaySound(ref SoundID.Item7, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
			float num31 = ((Entity)((ModProjectile)this).Projectile).position.X;
			float num32 = ((Entity)((ModProjectile)this).Projectile).position.Y;
			bool flag = false;
			if (((ModProjectile)this).Projectile.ai[1] > 10f)
			{
				for (int i = 0; i < 200; i++)
				{
					NPC npc = Main.npc[i];
					if (npc.CanBeChasedBy((object)null, false))
					{
						float num34 = ((Entity)npc).Center.X;
						float num35 = ((Entity)npc).Center.Y;
						if (Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num34) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num35) < 800f && Collision.CanHit(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2), ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)), 1, 1, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
						{
							num31 = num34;
							num32 = num35;
							flag = true;
						}
					}
				}
			}
			if (!flag)
			{
				num31 = ((Entity)((ModProjectile)this).Projectile).Center.X + ((Entity)((ModProjectile)this).Projectile).velocity.X * 100f;
				num32 = ((Entity)((ModProjectile)this).Projectile).Center.Y + ((Entity)((ModProjectile)this).Projectile).velocity.Y * 100f;
				if (((ModProjectile)this).Projectile.ai[1] >= 30f)
				{
					((ModProjectile)this).Projectile.ai[0] = 1f;
					((ModProjectile)this).Projectile.ai[1] = 0f;
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
			float num37 = 15f;
			float num38 = 0.25f;
			Vector2 vector = ((Entity)((ModProjectile)this).Projectile).Center;
			float num39 = num31 - vector.X;
			float num40 = num32 - vector.Y;
			float num41 = (float)Math.Sqrt(num39 * num39 + num40 * num40);
			if (num41 > 0f)
			{
				num41 = num37 / num41;
			}
			num39 *= num41;
			num40 *= num41;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < num39)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num38;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && num39 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num38 * 2f;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.X > num39)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num38;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && num39 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num38 * 2f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num40)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num38;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && num40 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num38 * 2f;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num40)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num38;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && num40 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num38 * 2f;
				}
			}
		}
		else
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			float num42 = 15f;
			float num43 = 1.25f;
			Vector2 vector2 = ((Entity)((ModProjectile)this).Projectile).Center;
			float num44 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) - vector2.X;
			float num45 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height / 2) - vector2.Y;
			float num46 = (float)Math.Sqrt(num44 * num44 + num45 * num45);
			if (num46 > 3000f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			if (num46 > 0f)
			{
				num46 = num42 / num46;
			}
			num44 *= num46;
			num45 *= num46;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < num44)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && num44 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num43;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.X > num44)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && num44 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num43;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num45)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && num45 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num43;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num45)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && num45 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num43;
				}
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Rectangle rectangle = ((ModProjectile)this).Projectile.getRect();
				Rectangle value2 = default(Rectangle);
				((Rectangle)(ref value2))._002Ector((int)((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X, (int)((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y, ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width, ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height);
				if (((Rectangle)(ref rectangle)).Intersects(value2))
				{
					((ModProjectile)this).Projectile.Kill();
				}
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.4f * (float)((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] = 1f;
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		return false;
	}
}
