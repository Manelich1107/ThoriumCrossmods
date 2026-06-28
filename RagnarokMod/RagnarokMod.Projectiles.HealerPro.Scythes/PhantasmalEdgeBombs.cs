using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class PhantasmalEdgeBombs : ModProjectile, ILocalizedModType, IModType
{
	public int timer = 0;

	public int deathCounter = 0;

	public bool fireballReleased = false;

	public override string Texture => "CalamityMod/Projectiles/Magic/FatesRevealFlame";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 2000000;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.scale = 1.2f;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 1f, 0.25f, 0.25f);
		int inc = ((ModProjectile)this).Projectile.frameCounter + 1;
		((ModProjectile)this).Projectile.frameCounter = inc;
		if (inc > 4)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			inc = ((ModProjectile)this).Projectile.frame + 1;
			((ModProjectile)this).Projectile.frame = inc;
			if (inc >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		Player owner = default(Player);
		bool ownerExists = ((ModProjectile)this).Projectile.TryGetOwner(ref owner);
		if (!fireballReleased && ownerExists && owner.channel)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)owner).velocity + new Vector2(Utils.NextFloat(Main.rand) - 0.5f, Utils.NextFloat(Main.rand) - 0.5f);
		}
		if (timer <= 45)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 5;
		}
		else if (!fireballReleased && ownerExists && !owner.channel)
		{
			fireballReleased = true;
			((Entity)((ModProjectile)this).Projectile).velocity = new Vector2(Utils.NextFloat(Main.rand) - 0.5f, Utils.NextFloat(Main.rand) - 0.5f);
		}
		if (fireballReleased)
		{
			((ModProjectile)this).Projectile.friendly = true;
			NPC npc = ((ModProjectile)this).Projectile.FindNearestNPCIgnoreTiles(500f);
			if (npc != null)
			{
				((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 15f, 0.15f);
			}
			if (npc == null && deathCounter >= 120 && Main.rand.Next(1, 9) == 8)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			deathCounter++;
		}
		timer++;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 84);
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((ModProjectile)this).Projectile.maxPenetrate = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.Damage();
		for (int i = 0; i < 3; i++)
		{
			int firespeck = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 100, default(Color), 1.5f);
			Main.dust[firespeck].position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedByRandom(Vector2.UnitY, 3.1415927410125732) * (float)Main.rand.NextDouble() * (float)((Entity)((ModProjectile)this).Projectile).width / 2f;
		}
		for (int j = 0; j < 10; j++)
		{
			int morefirespec = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 0, default(Color), 2.5f);
			Main.dust[morefirespec].position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedByRandom(Vector2.UnitY, 3.1415927410125732) * (float)Main.rand.NextDouble() * (float)((Entity)((ModProjectile)this).Projectile).width / 2f;
			Main.dust[morefirespec].noGravity = true;
			Dust dust = Main.dust[morefirespec];
			dust.velocity *= 2f;
		}
		for (int k = 0; k < 5; k++)
		{
			int finalfirefleck = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 60, 0f, 0f, 0, default(Color), 1.5f);
			Main.dust[finalfirefleck].position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Utils.RotatedByRandom(Vector2.UnitX, 3.1415927410125732), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) * (float)((Entity)((ModProjectile)this).Projectile).width / 2f;
			Main.dust[finalfirefleck].noGravity = true;
			Dust dust2 = Main.dust[finalfirefleck];
			dust2.velocity *= 2f;
		}
	}
}
