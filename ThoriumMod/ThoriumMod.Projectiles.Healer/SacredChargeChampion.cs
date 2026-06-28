using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class SacredChargeChampion : ModProjectile
{
	public int TargetIndex => (int)((ModProjectile)this).Projectile.ai[0];

	public int RawHeal
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void AI()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Player target = Main.player[TargetIndex];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!thoriumPlayer.HasSacredChargeTarget || thoriumPlayer.sacredChargeTarget != ((Entity)target).whoAmI || !((Entity)target).active || target.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.035f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center;
		((ModProjectile)this).Projectile.gfxOffY = target.gfxOffY;
		if (RawHeal <= 0)
		{
			return;
		}
		int heal = (int)((float)(RawHeal + thoriumPlayer.healBonus) * 0.25f);
		RawHeal = 0;
		if (target.statLife < target.statLifeMax2)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealNoBonus>(), 0, 0f, Main.myPlayer, (float)heal, (float)((Entity)target).whoAmI, 0f);
			}
			for (int u = 0; u < 5; u++)
			{
				int num28 = Main.rand.Next(3);
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, num28 switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
	}
}
