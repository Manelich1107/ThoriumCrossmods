using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class HoneySucklePro : ModProjectile
{
	private List<byte> playersHealed;

	private static readonly int maxPlayersHealed = 2;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		playersHealed = new List<byte>(maxPlayersHealed);
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = maxPlayersHealed;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 6;
	}

	public override void AI()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.025f;
		if (((ModProjectile)this).Projectile.timeLeft < 590)
		{
			for (int num363 = 0; num363 < 2; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 153, 0f, 0f, 100, default(Color), 1.35f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0.1f;
				Main.dust[num366].noGravity = true;
			}
		}
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.ThoriumHeal(6, 20f, onHealEffects: true, bonusHealing: true, delegate(Player healer, Player target, ref int heals, ref int selfHeals)
		{
			target.AddPVPBuff(48, 120);
			playersHealed.Add((byte)((Entity)target).whoAmI);
		}, (Player target) => !playersHealed.Contains((byte)((Entity)target).whoAmI));
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 153, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-1, 2), 50, default(Color), 1f).noGravity = false;
		}
		return true;
	}
}
