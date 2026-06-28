using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SoulReaverPro2 : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = 19;
		((ModProjectile)this).Projectile.scale = 1.2f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 49;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.7f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (target.type == 488)
		{
			return;
		}
		int soulReaverType = ModContent.ProjectileType<SoulReaverPro>();
		int spawnType = ModContent.ProjectileType<SoulReaverPro3>();
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile soulReavers = Main.projectile[i];
			if (((Entity)soulReavers).active && soulReavers.owner == ((ModProjectile)this).Projectile.owner && soulReavers.type == soulReaverType && soulReavers.ai[1] == (float)((Entity)target).whoAmI)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), spawnType, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				soulReavers.Kill();
			}
		}
	}

	public override void AI()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 125, default(Color), 1.5f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
