using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SOTSBardHealer.Projectiles;

public class AncientHarp : BardProjectile
{
	private bool runOnce = true;

	private float Direction1;

	private float Direction2;

	public override string Texture => "SOTS/Projectiles/Pyramid/GasBlast";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 80;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 80 * (((ModProjectile)this).Projectile.extraUpdates + 1);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		target.immune[((Entity)player).whoAmI] = 0;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		int width = (int)(20f * ((ModProjectile)this).Projectile.scale);
		hitbox = new Rectangle((int)((Entity)((ModProjectile)this).Projectile).Center.X - width / 2, (int)((Entity)((ModProjectile)this).Projectile).Center.Y - width / 2, width, width);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return false;
	}

	public override bool PreAI()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if (runOnce)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft += Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().bardBounceBonus * 20;
			Direction1 = ((ModProjectile)this).Projectile.ai[1];
			Direction2 = Direction1;
			runOnce = false;
		}
		float veloMult = 1.01f;
		float rotateMod = 0.9f;
		Vector2 temp = ((Entity)((ModProjectile)this).Projectile).velocity;
		((Entity)((ModProjectile)this).Projectile).velocity = Collision.TileCollision(((Entity)((ModProjectile)this).Projectile).Center - new Vector2(4f, 4f), ((Entity)((ModProjectile)this).Projectile).velocity, 8, 8, true, true, 1);
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).Center = ((Entity)projectile2).Center + ((Entity)((ModProjectile)this).Projectile).velocity;
		if (((Entity)((ModProjectile)this).Projectile).velocity != temp)
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != temp.X)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - temp.X;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != temp.Y)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - temp.Y;
			}
			Direction2 = 0f - Direction2;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).velocity = ((Entity)projectile3).velocity * veloMult;
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.ToRadians(rotateMod * Direction2), default(Vector2));
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 16f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 16f;
		}
		return ((ModProjectile)this).PreAI();
	}

	public override void AI()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
		{
			PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
			MovementVector = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity),
			UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.OrangeRed).X * 255f)
		}, (int?)null);
	}
}
