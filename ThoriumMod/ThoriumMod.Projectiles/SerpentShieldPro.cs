using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class SerpentShieldPro : ModProjectile
{
	private bool spawned;

	private int timer;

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

	public int DamageWhoAmI => (int)((ModProjectile)this).Projectile.ai[2];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.localAI[0] = 30f;
		return false;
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
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 36, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (((Entity)target).whoAmI != DamageWhoAmI)
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		isStickingToTarget = 1f;
		targetWhoAmI = ((Entity)target).whoAmI;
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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.GetThoriumPlayer().accSerpentShield.Active || ((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 302500f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (!spawned)
		{
			spawned = true;
			SoundStyle val = SoundID.NPCDeath26;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.4f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (isStickingToTarget == 1f)
		{
			bool killProj = false;
			int projTargetIndex = (int)((ModProjectile)this).Projectile.ai[1];
			if (projTargetIndex < 0 || projTargetIndex >= 200)
			{
				killProj = true;
			}
			NPC target = Main.npc[projTargetIndex];
			if (((Entity)target).active)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center;
				((ModProjectile)this).Projectile.gfxOffY = target.gfxOffY;
			}
			else
			{
				killProj = true;
			}
			if (killProj)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			target.AddBuff(70, 30, false);
			((ModProjectile)this).Projectile.timeLeft = 10;
			timer++;
			if (timer > 20)
			{
				if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
				{
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<DummyDamage>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
				timer = 0;
			}
			Vector2 toPlayer = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(toPlayer) + 1.57f;
			((ModProjectile)this).Projectile.ignoreWater = true;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X) ? 1 : (-1));
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			if (((ModProjectile)this).Projectile.localAI[0] > 60f)
			{
				((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X <= 0f);
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
				if (((ModProjectile)this).Projectile.localAI[1] != 1f)
				{
					((ModProjectile)this).Projectile.alpha = 0;
					((Entity)((ModProjectile)this).Projectile).velocity = -((Entity)((ModProjectile)this).Projectile).velocity;
					((ModProjectile)this).Projectile.localAI[1] = 1f;
				}
				else
				{
					((ModProjectile)this).Projectile.tileCollide = false;
					float num42 = 10f;
					float num43 = 0.5f;
					Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
					float num44 = ((Entity)player).Center.X - center.X;
					float num45 = ((Entity)player).Center.Y - center.Y;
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
						Rectangle rect = ((ModProjectile)this).Projectile.getRect();
						if (((Rectangle)(ref rect)).Intersects(player.getRect()))
						{
							((ModProjectile)this).Projectile.Kill();
						}
					}
				}
			}
			else
			{
				((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - 1.57f;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 7)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		bool flip = ((ModProjectile)this).Projectile.spriteDirection == 1;
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain", null, flip);
		return true;
	}
}
