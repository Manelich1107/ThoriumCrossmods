using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class BleedingHeartStaffPro2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Sets.SentryShot[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (((Entity)target).whoAmI != (int)((ModProjectile)this).Projectile.ai[0])
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit20, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 118)
		{
			for (int num363 = 0; num363 < 2; num363++)
			{
				int num364 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 200, default(Color), 1.25f);
				Dust obj = Main.dust[num364];
				obj.velocity *= 0.2f;
				Main.dust[num364].noGravity = true;
			}
			for (int i = 0; i < 1; i++)
			{
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num366 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int num367 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 200, default(Color), 1f);
				Main.dust[num367].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num365;
				Main.dust[num367].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num366;
				Dust obj2 = Main.dust[num367];
				obj2.velocity *= 0f;
				Main.dust[num367].noGravity = true;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		for (int u = 0; u < 15; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 150, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
