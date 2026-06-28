using Microsoft.Xna.Framework;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class UnbreakableCombatUkulelePro3 : BardProjectile, ILocalizedModType, IModType
{
	public int onFives = 0;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
	}

	public override void SetBardDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		((ModProjectile)this).Projectile.alpha = 255;
		((Entity)((ModProjectile)this).Projectile).width = 128;
		((Entity)((ModProjectile)this).Projectile).height = 128;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
	}

	public override void AI()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.damage = 1500;
		((ModProjectile)this).Projectile.knockBack = 5f;
		onFives++;
		if (onFives % 6 == 0)
		{
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).width = ((Entity)projectile).width + 128;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).height = ((Entity)projectile2).height + 128;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
			for (int i = 0; i < 144; i++)
			{
				Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2((float)(64 * (onFives / 5)), 0f), (double)MathHelper.ToRadians(2.5f * (float)(i + 1)), default(Vector2));
				Dust dust = Dust.NewDustPerfect(position, 286, (Vector2?)Vector2.Zero, 0, default(Color), 1.5f);
				dust.noGravity = true;
			}
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref RagnarokModSounds.TSS, (Vector2?)null, (SoundUpdateCallback)null);
	}
}
