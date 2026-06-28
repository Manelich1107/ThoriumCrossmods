using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class BardBee : BardProjectile
{
	protected float dustScale = 1f;

	public int targetEnemy;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.scale = 1.1f;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.friendly = true;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 2f;
		((ModProjectile)this).Projectile.spriteDirection = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)) ? 1 : (-1));
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			int numDusts = 15;
			for (int i = 0; i < numDusts; i++)
			{
				Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)) * new Vector2(3f, 9f), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, 153, (Vector2?)Utils.SafeNormalize(offset, -Vector2.UnitY), 0, default(Color), 1f);
				obj.scale = 1.25f;
				obj.noGravity = true;
			}
		}
		NPC target = null;
		if (((ModProjectile)this).Projectile.ai[0] > 0f && ((ModProjectile)this).Projectile.ai[0] <= 200f)
		{
			target = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (!target.CanBeChasedBy((object)null, false) || !target.GetThoriumGlobalNPC().debuffHoneyRecorder || !Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)target).Center, 0, 0))
			{
				target = null;
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
		}
		((ModProjectile)this).Projectile.ai[1] -= 1f;
		if (target == null && ((ModProjectile)this).Projectile.ai[1] <= 0f)
		{
			((ModProjectile)this).Projectile.ai[1] = 10f;
			target = ((ModProjectile)this).Projectile.FindNearestNPC(500f, absoluteDistance: true, ignoreDontTakeDamage: false, (NPC t) => ((Entity)t).whoAmI != (int)((ModProjectile)this).Projectile.ai[0] - 1 && t.GetThoriumGlobalNPC().debuffHoneyRecorder);
			if (target != null)
			{
				((ModProjectile)this).Projectile.ai[0] = ((Entity)target).whoAmI + 1;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		if (target != null)
		{
			targetEnemy = ((Entity)target).whoAmI;
			WindHomingCommon(Main.npc[targetEnemy], 384f, null, null, skipCondition: true);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f) || !(((ModProjectile)this).Projectile.ai[0] <= 200f))
		{
			return false;
		}
		return null;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (((Entity)target).whoAmI == ((Entity)Main.npc[targetEnemy]).whoAmI)
		{
			return true;
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 79, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 0, default(Color), 0.5f * dustScale);
		}
	}
}
