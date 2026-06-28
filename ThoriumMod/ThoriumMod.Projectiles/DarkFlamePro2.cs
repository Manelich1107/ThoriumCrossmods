using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class DarkFlamePro2 : ThoriumProjectile
{
	public bool homing;

	private readonly HashSet<int> hitTargets = new HashSet<int>();

	private readonly HashSet<int> foundTargets = new HashSet<int>();

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 50;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		forwardRotation = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/DarkFlamePro2_Effect", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			float scaleDown = 1f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			float alphaDown = 1f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			if (k > 2)
			{
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, Color.White * alphaDown * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 3;
		height = ((Entity)((ModProjectile)this).Projectile).height / 3;
		return true;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (hitTargets.Contains(((Entity)target).whoAmI))
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<DecayingFlesh>(), 300, false);
		for (int k = 0; k < 8; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 255, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 8; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 54, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 1.25f);
			Main.dust[dust2].noGravity = true;
		}
	}

	public override void AI()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.HandleChaining(hitTargets, foundTargets, 15, (NPC npc2) => !npc2.IsBoss()))
		{
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		if (!Spawned)
		{
			Spawned = true;
			for (int k = 0; k < 10; k++)
			{
				int num367 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 255, default(Color), 1.5f);
				Main.dust[num367].noGravity = true;
			}
		}
		float num477 = ((Entity)player).Center.X;
		float num478 = ((Entity)player).Center.Y;
		float num479 = 1500f;
		bool flag17 = false;
		for (int num480 = 0; num480 < Main.maxNPCs; num480++)
		{
			NPC npc = Main.npc[num480];
			if (npc.CanBeChasedBy((object)null, false) && !hitTargets.Contains(((Entity)npc).whoAmI) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) < num479 * num479)
			{
				float num481 = ((Entity)npc).position.X + (float)(((Entity)npc).width / 2);
				float num482 = ((Entity)npc).position.Y + (float)(((Entity)npc).height / 2);
				float num483 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num482);
				if (num483 < num479)
				{
					num479 = num483;
					num477 = num481;
					num478 = num482;
					flag17 = true;
				}
			}
		}
		if (flag17)
		{
			float num488 = 12f;
			Vector2 vector38 = default(Vector2);
			((Vector2)(ref vector38))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num489 = num477 - vector38.X;
			float num490 = num478 - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num489) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num490) / 21f;
			homing = true;
		}
		else
		{
			homing = false;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = ((((ModProjectile)this).Projectile.frame < 4) ? ((ModProjectile)this).Projectile.frame : 0);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 255, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 10; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 54, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 125, default(Color), 1.25f);
			Main.dust[dust2].noGravity = true;
		}
	}
}
