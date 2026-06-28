using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Thrower;

public class ShadeKusarigamaPro : ModProjectile
{
	public float isStickingToTarget
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public float targetWhoAmI
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!target.GetThoriumGlobalNPC().debuffStunned)
		{
			target.AddBuff(ModContent.BuffType<Stunned>(), 300, false);
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.timeLeft = 600;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		((ModProjectile)this).Projectile.localAI[0] = 30f;
		return false;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 20;
		height = 20;
		return true;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
		{
			((Rectangle)(ref targetHitbox)).Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			for (int k = 0; k < 5; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 54, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 0.8f);
				Main.dust[dust].noGravity = true;
			}
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if (target.GetThoriumGlobalNPC().debuffStunned)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 0.5f;
			return;
		}
		((ModProjectile)this).Projectile.ai[0] = 1f;
		((ModProjectile)this).Projectile.ai[1] = ((Entity)target).whoAmI;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		((ModProjectile)this).Projectile.netUpdate = true;
		((ModProjectile)this).Projectile.friendly = false;
		Point[] stickingJavelins = (Point[])(object)new Point[1];
		int javelinIndex = 0;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile currentProjectile = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)currentProjectile).active && currentProjectile.owner == Main.myPlayer && currentProjectile.type == ((ModProjectile)this).Projectile.type && currentProjectile.ai[0] == 1f && currentProjectile.ai[1] == (float)((Entity)target).whoAmI)
			{
				stickingJavelins[javelinIndex++] = new Point(i, currentProjectile.timeLeft);
				if (javelinIndex >= stickingJavelins.Length)
				{
					break;
				}
			}
		}
		Projectile.KillOldestJavelin(((Entity)((ModProjectile)this).Projectile).whoAmI, ((ModProjectile)this).Type, ((Entity)target).whoAmI, stickingJavelins);
	}

	public override void AI()
	{
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.ignoreWater = true;
			((ModProjectile)this).Projectile.tileCollide = false;
			int projTargetIndex = (int)((ModProjectile)this).Projectile.ai[1];
			if (projTargetIndex < 0 || projTargetIndex >= 200)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			NPC npc = Main.npc[projTargetIndex];
			if (((Entity)npc).active && !npc.dontTakeDamage)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
				((ModProjectile)this).Projectile.gfxOffY = npc.gfxOffY;
			}
			else
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		if (((ModProjectile)this).Projectile.localAI[0] > 30f)
		{
			((ModProjectile)this).Projectile.spriteDirection = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)) ? 1 : (-1));
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - 1.57f;
			if (((ModProjectile)this).Projectile.localAI[1] != 1f)
			{
				((ModProjectile)this).Projectile.alpha = 0;
				((ModProjectile)this).Projectile.friendly = true;
				((Entity)((ModProjectile)this).Projectile).velocity = -((Entity)((ModProjectile)this).Projectile).velocity;
				((ModProjectile)this).Projectile.localAI[1] = 1f;
				return;
			}
			((ModProjectile)this).Projectile.tileCollide = false;
			float num42 = 10f;
			float num43 = 0.5f;
			Vector2 vector2 = default(Vector2);
			((Vector2)(ref vector2))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num44 = ((Entity)player).position.X + (float)(((Entity)player).width / 2) - vector2.X;
			float num45 = ((Entity)player).position.Y + (float)(((Entity)player).height / 2) - vector2.Y;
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
				Rectangle value2 = player.getRect();
				if (((Rectangle)(ref rectangle)).Intersects(value2))
				{
					((ModProjectile)this).Projectile.Kill();
				}
			}
		}
		else
		{
			((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void PostAI()
	{
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		else if (((ModProjectile)this).Projectile.localAI[0] > 30f)
		{
			((ModProjectile)this).Projectile.frame = 1;
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
