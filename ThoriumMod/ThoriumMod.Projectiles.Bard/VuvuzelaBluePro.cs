using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class VuvuzelaBluePro : BardProjectile
{
	protected int dustType = 88;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.scale = 1.4f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!((Entity)target).active && ((ModProjectile)this).Projectile.ai[0] < 3f)
		{
			NPC newTarget = ((ModProjectile)this).Projectile.FindNearestNPC(500f, absoluteDistance: false);
			if (newTarget != null)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.SafeNormalize(((Entity)newTarget).Center - ((Entity)((ModProjectile)this).Projectile).Center, -Vector2.UnitY) * ((ModProjectile)this).Projectile.localAI[0];
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.damage *= 2;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.knockBack *= 1.25f;
				((ModProjectile)this).Projectile.ai[0] += 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.penetrate++;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
		((ModProjectile)this).Projectile.light = ((ModProjectile)this).Projectile.scale * 0.5f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f;
		((ModProjectile)this).Projectile.ai[1] += 1f;
		int numDusts = 3;
		for (int i = 0; i < numDusts; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity / (float)numDusts * (float)i;
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - offset, dustType, (Vector2?)Vector2.Zero, 0, default(Color), (((ModProjectile)this).Projectile.ai[0] < 1f) ? 1.2f : 1.8f).noGravity = true;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.99f;
		if (((ModProjectile)this).Projectile.ai[1] > 130f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.scale -= 0.05f;
			if ((double)((ModProjectile)this).Projectile.scale <= 0.2)
			{
				((ModProjectile)this).Projectile.scale = 0.2f;
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		WindHomingCommon();
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < ((((ModProjectile)this).Projectile.ai[0] >= 1f) ? 10 : 5); k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), (((ModProjectile)this).Projectile.ai[0] >= 1f) ? 1.5f : 1.2f).noGravity = true;
		}
	}
}
