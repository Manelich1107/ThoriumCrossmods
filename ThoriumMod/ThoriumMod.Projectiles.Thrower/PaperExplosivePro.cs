using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class PaperExplosivePro : ThoriumProjectile
{
	public int someTimer;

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

	public int KillTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.ProjFromThrowerTechnique.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 3;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCHit1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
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
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			SoundEngine.PlaySound(ref SoundID.Item19, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 2)
			{
				Gore obj = Gore.NewGoreDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), new Vector2(((Entity)player).Center.X - 24f, ((Entity)player).Center.Y - 24f), default(Vector2), Main.rand.Next(61, 64), 0.75f);
				obj.velocity.X += 0.1f;
				obj.velocity.Y += 0.1f;
			}
		}
		bool killProj = false;
		if (isStickingToTarget == 0f)
		{
			someTimer++;
			if (someTimer >= 20)
			{
				float velXmult = 0.98f;
				float velYmult = 0.35f;
				someTimer = 20;
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * velXmult;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + velYmult;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.035f;
		}
		else if (isStickingToTarget == 1f)
		{
			((ModProjectile)this).Projectile.ignoreWater = true;
			((ModProjectile)this).Projectile.tileCollide = false;
			KillTimer++;
			int projTargetIndex = (int)targetWhoAmI;
			NPC npc = Main.npc[projTargetIndex];
			if (KillTimer >= 60)
			{
				killProj = true;
			}
			else if (projTargetIndex < 0 || projTargetIndex >= 200)
			{
				killProj = true;
			}
			else if (((Entity)npc).active && !npc.dontTakeDamage)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
				((ModProjectile)this).Projectile.gfxOffY = npc.gfxOffY;
			}
			else
			{
				killProj = true;
			}
		}
		else
		{
			KillTimer++;
			if (KillTimer >= 60)
			{
				killProj = true;
			}
		}
		if (killProj)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 12;
		height = 12;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCHit1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		isStickingToTarget = 2f;
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<PaperExplosivePro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.25f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		for (int k = 0; k < 12; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
