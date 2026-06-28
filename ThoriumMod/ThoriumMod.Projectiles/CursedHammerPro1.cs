using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class CursedHammerPro1 : ModProjectile
{
	private HashSet<int> playersAppliedTo = new HashSet<int>();

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 60;
		((Entity)((ModProjectile)this).Projectile).height = 60;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 14;
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity / 1.02f;
		for (int k = 0; k < 3; k++)
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 100, default(Color), 1f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0.2f;
			Main.dust[num234].noGravity = true;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (!((Entity)target).active || target.dead || target == player || (target.hostile && (target.team != player.team || target.team == 0)) || !(((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 900f) || target.GetThoriumPlayer().accOvercomingGrief)
			{
				continue;
			}
			if (!playersAppliedTo.Contains(i))
			{
				playersAppliedTo.Add(i);
				if (Main.myPlayer == ((Entity)target).whoAmI)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<CursedHammerPro2>(), 0, 0f, ((Entity)target).whoAmI, 0f, 0f, 0f);
					target.AddBuff(ModContent.BuffType<CursedHurl>(), 30, false, false);
				}
			}
			((Entity)target).velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 1.25f;
		}
	}
}
