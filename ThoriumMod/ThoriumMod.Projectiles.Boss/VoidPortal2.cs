using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

/// <summary>
/// Spawns the lava cascade spawners
/// </summary>
public class VoidPortal2 : VoidPortalBase
{
	public override void SafeAI(Player player)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation -= 0.12f;
		if (((ModProjectile)this).Projectile.timeLeft == 30)
		{
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			for (int u = 0; u < 15; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 1.2f);
				Main.dust[dust].noGravity = true;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + 6f, ((Entity)((ModProjectile)this).Projectile).Center.Y + 12f, 0f, 15f, ModContent.ProjectileType<VoidFlare>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft == 5)
		{
			SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 850f, 5.35f, 0f, ModContent.ProjectileType<BeholderLavaCascade1>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 850f, -5.35f, 0f, ModContent.ProjectileType<BeholderLavaCascade1>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}
}
