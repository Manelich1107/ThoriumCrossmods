using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Thrower;

public class StalkersScissorsPro : ThoriumProjectile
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

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 3;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] = 1f;
		((ModProjectile)this).Projectile.ai[1] = ((Entity)target).whoAmI;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		((ModProjectile)this).Projectile.netUpdate = true;
		((ModProjectile)this).Projectile.friendly = false;
		Point[] stickingJavelins = (Point[])(object)new Point[3];
		int javelinIndex = 0;
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile currentProjectile = Main.projectile[i];
			if (i == ((Entity)((ModProjectile)this).Projectile).whoAmI || !((Entity)currentProjectile).active || currentProjectile.owner != Main.myPlayer || currentProjectile.type != ((ModProjectile)this).Projectile.type || currentProjectile.ai[0] != 1f || currentProjectile.ai[1] != (float)((Entity)target).whoAmI)
			{
				continue;
			}
			stickingJavelins[javelinIndex++] = new Point(i, currentProjectile.timeLeft);
			if (javelinIndex >= stickingJavelins.Length)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit13, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<ThrowingGuideFollowup>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				target.AddBuff(ModContent.BuffType<Gouge>(), 60, false);
				for (int k = 0; k < 25; k++)
				{
					int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 5, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 125, default(Color), 2.15f);
					Main.dust[dust].noGravity = true;
				}
				((ModProjectile)this).Projectile.Kill();
				break;
			}
		}
		Projectile.KillOldestJavelin(((Entity)((ModProjectile)this).Projectile).whoAmI, ((ModProjectile)this).Type, ((Entity)target).whoAmI, stickingJavelins);
		if (javelinIndex >= stickingJavelins.Length)
		{
			for (int j = 0; j < Main.maxProjectiles; j++)
			{
				Projectile scissors = Main.projectile[j];
				if (((Entity)scissors).active && scissors.penetrate < 3 && scissors.owner == ((ModProjectile)this).Projectile.owner && scissors.type == ((ModProjectile)this).Projectile.type)
				{
					scissors.Kill();
				}
			}
		}
		for (int l = 0; l < Main.maxProjectiles; l++)
		{
			Projectile scissors2 = Main.projectile[l];
			if (((Entity)scissors2).active && scissors2.penetrate < 3 && scissors2.owner == ((ModProjectile)this).Projectile.owner && scissors2.ai[1] != ((ModProjectile)this).Projectile.ai[1] && scissors2.type == ((ModProjectile)this).Projectile.type)
			{
				scissors2.Kill();
			}
		}
	}

	public override void AI()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		bool killProj = false;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 20f)
			{
				float velXmult = 0.98f;
				float velYmult = 0.35f;
				((ModProjectile)this).Projectile.ai[1] = 20f;
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * velXmult;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + velYmult;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.ignoreWater = true;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			int projTargetIndex = (int)((ModProjectile)this).Projectile.ai[1];
			if (((ModProjectile)this).Projectile.localAI[0] >= 120f)
			{
				killProj = true;
			}
			else if (projTargetIndex < 0 || projTargetIndex >= 200)
			{
				killProj = true;
			}
			else if (((Entity)Main.npc[projTargetIndex]).active && !Main.npc[projTargetIndex].dontTakeDamage)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[projTargetIndex]).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
				((ModProjectile)this).Projectile.gfxOffY = Main.npc[projTargetIndex].gfxOffY;
			}
			else
			{
				killProj = true;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			if (((ModProjectile)this).Projectile.localAI[0] >= 60f)
			{
				killProj = true;
			}
		}
		if (killProj)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 8; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 1.15f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 8; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 11, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 75, default(Color), 1.25f);
			Main.dust[dust2].noGravity = true;
		}
		return true;
	}
}
