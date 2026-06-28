using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public abstract class PlagueDoctorVialProjBase : ModProjectile
{
	/// <summary>
	/// The reaction ID passed into and handled in ReactionGas
	/// </summary>
	public virtual int ReactionID => 0;

	public virtual int ExplosionProj => 0;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		ProjectileExtras.ThrowingKnifeAI(((ModProjectile)this).Projectile);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		int explosionProj = ExplosionProj;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && explosionProj > 0)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, explosionProj, ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile gas = Main.projectile[i];
			if (((Entity)gas).active && gas.type == ModContent.ProjectileType<ReactionGas>() && ((Entity)gas).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 40000f && gas.ModProjectile is ReactionGas reactionGas)
			{
				reactionGas.Reaction = ReactionID;
			}
		}
	}
}
