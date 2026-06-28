using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MistyTotemPlaced : TotemCallerProjBase
{
	public override Vector3 LightColor => new Vector3(0.2f, 0.2f, 0.5f);

	public override float AttackDistance => 225f;

	public override int AttackCooldown => 90;

	public override void SafeSetStaticDefaults()
	{
	}

	public override void Shoot(NPC target)
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int type = ModContent.ProjectileType<MistyTotemPro>();
			int damage = ((ModProjectile)this).Projectile.damage;
			int yOff = 10;
			float y = ((Entity)((ModProjectile)this).Projectile).Top.Y + (float)yOff;
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, y, 1.5f, -4.75f, type, damage, 1f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, y, 0.85f, -4.75f, type, damage, 1f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, y, 0f, -4.75f, type, damage, 1f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, y, -0.85f, -4.75f, type, damage, 1f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, y, -1.5f, -4.75f, type, damage, 1f, Main.myPlayer, 0f, 0f, 0f);
		}
		SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 29, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 75, default(Color), 2f);
			Main.dust[DustID].noGravity = true;
			int DustID2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 132, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 75, default(Color), 0.75f);
			Main.dust[DustID2].noGravity = true;
		}
	}
}
