using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.BardPro.String;

public class CorroslimeBassPro : BardProjectile, ILocalizedModType, IModType
{
	public static int MaxSplits = 2;

	public static int ProjperSplit = 3;

	public int SplitCount = 0;

	public int collide;

	public int collideMax = 2;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.ignoreWater = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 420;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SpawnImpactDust();
		return ((ModProjectile)this).Projectile.Bounce(oldVelocity, collideMax + PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).bardBounceBonus, ref collide);
	}

	public void SplitProjectile()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (SplitCount >= MaxSplits)
		{
			return;
		}
		float totalSpread = 40f;
		float startAngle = (0f - totalSpread) / 2f;
		for (int i = 0; i < ProjperSplit; i++)
		{
			float angleOffset = ((ProjperSplit != 1) ? MathHelper.ToRadians(startAngle + totalSpread / (float)(ProjperSplit - 1) * (float)i) : 0f);
			Vector2 newVelocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)angleOffset, default(Vector2));
			Projectile newProj = Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, newVelocity, ((ModProjectile)this).Projectile.type, ((ModProjectile)this).Projectile.damage / 3 * 2, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			newProj.scale = ((ModProjectile)this).Projectile.scale * 0.75f;
			if (newProj.ModProjectile is CorroslimeBassPro child)
			{
				child.SplitCount = SplitCount + 1;
			}
		}
		((ModProjectile)this).Projectile.Kill();
	}

	private void SpawnImpactDust()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		int dustAmount = (int)(12f * ((ModProjectile)this).Projectile.scale);
		for (int i = 0; i < dustAmount; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 3f, 3f) * ((ModProjectile)this).Projectile.scale;
			int dustIndex = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 14, velocity.X, velocity.Y, 100, default(Color), 1.2f * ((ModProjectile)this).Projectile.scale);
			Main.dust[dustIndex].noGravity = false;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		SpawnImpactDust();
	}

	public override void AI()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		float gravity = 0.25f;
		float maxFallSpeed = 10f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += gravity;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > maxFallSpeed)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = maxFallSpeed;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.2f;
		int dustAmount = (int)(2f * ((ModProjectile)this).Projectile.scale);
		for (int i = 0; i < dustAmount; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity * -0.2f;
			int dustIndex = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 14, offset.X, offset.Y, 150, default(Color), 1f * ((ModProjectile)this).Projectile.scale);
			Main.dust[dustIndex].noGravity = true;
			Dust obj = Main.dust[dustIndex];
			obj.velocity *= 0.5f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 14, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1.5f).noGravity = true;
		}
	}
}
