using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class BloodGloryPro1 : ScythePro
{
	public const int HitsTowardsCharges = 2;

	public int Hits
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(160f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 8;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		dustCount = 2;
		dustType = ModContent.DustType<HarbingerDust>();
		dustOffset = new Vector2(-12f, 12f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.8f;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Hits++;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.bloodGloryDonate < 10 && Hits <= 2)
		{
			thoriumPlayer.bloodGloryDonate++;
			for (int i = 0; i < 10; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, dustType, 0f, 0f, 0, default(Color), 1.25f);
				Dust obj = Main.dust[num6];
				obj.noGravity = true;
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-55, 56);
				int num8 = Main.rand.Next(-55, 56);
				obj.position.X += num7;
				obj.position.Y += num8;
				obj.velocity.X = (float)(-num7) * 0.075f;
				obj.velocity.Y = (float)(-num8) * 0.075f;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			int DustID = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.5f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
