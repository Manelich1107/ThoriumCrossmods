using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Wind;

public class CrimslimeOboePro : BardProjectile, ILocalizedModType, IModType
{
	private bool Stuck;

	private int stuckNPC = -1;

	private Vector2 stickOffset;

	private int explodeTimer;

	public const int ExplodeDelay = 2;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.scale = 0.75f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.ignoreWater = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		SpawnImpactDust();
		if (!Stuck)
		{
			Vector2 impactDirection = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
			Stuck = true;
			stuckNPC = ((Entity)target).whoAmI;
			float npcSize = (float)(((Entity)target).width + ((Entity)target).height) * 0.25f;
			float embedDepth = MathHelper.Clamp(npcSize * 0.15f, 6f, 20f);
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).Center = ((Entity)projectile).Center + impactDirection * embedDepth;
			stickOffset = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)target).Center;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.friendly = false;
			((ModProjectile)this).Projectile.timeLeft = 180;
			((ModProjectile)this).Projectile.aiStyle = 0;
			((ModProjectile)this).Projectile.penetrate = -1;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override void AI()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (Stuck)
		{
			if (stuckNPC < 0 || !((Entity)Main.npc[stuckNPC]).active)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			NPC target = Main.npc[stuckNPC];
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center + stickOffset;
			explodeTimer++;
			if (explodeTimer >= 120)
			{
				Explode();
			}
			return;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		for (int i = 0; i < 4; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity * -0.2f;
			int dustIndex = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 117, offset.X, offset.Y, 150, default(Color), 1f * ((ModProjectile)this).Projectile.scale);
			Main.dust[dustIndex].noGravity = true;
			Dust obj = Main.dust[dustIndex];
			obj.velocity *= 0.5f;
		}
		((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false);
	}

	private void Explode()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		Vector2 oldCenter = ((Entity)((ModProjectile)this).Projectile).Center;
		int explosionSize = 80;
		((Entity)((ModProjectile)this).Projectile).width = explosionSize;
		((Entity)((ModProjectile)this).Projectile).height = explosionSize;
		((Entity)((ModProjectile)this).Projectile).Center = oldCenter;
		((ModProjectile)this).Projectile.Damage();
		for (int i = 0; i < 25; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 4f, 4f);
			Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 117, (Vector2?)velocity, 0, default(Color), 1.5f);
			dust.noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		((ModProjectile)this).Projectile.Kill();
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		SpawnImpactDust();
		return true;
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
			int dustIndex = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 117, velocity.X, velocity.Y, 100, default(Color), 1.2f * ((ModProjectile)this).Projectile.scale);
			Main.dust[dustIndex].noGravity = false;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 117, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1.5f).noGravity = true;
		}
	}
}
