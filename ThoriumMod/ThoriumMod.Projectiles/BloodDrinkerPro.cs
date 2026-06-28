using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class BloodDrinkerPro : ModProjectile
{
	private List<byte> playersHealed;

	private static readonly int maxPlayersHealed = 200;

	public override string Texture => "ThoriumMod/Empty";

	public int HealAmount => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		playersHealed = new List<byte>(maxPlayersHealed);
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = maxPlayersHealed;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 5;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.01f;
		if (((ModProjectile)this).Projectile.timeLeft < 590)
		{
			int num234 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 125, default(Color), 1.35f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0f;
			Main.dust[num234].noGravity = true;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 235, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			Dust obj2 = Main.dust[num366];
			obj2.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.ThoriumHeal(HealAmount, 20f, onHealEffects: false, bonusHealing: false, delegate(Player healer, Player target, ref int heals, ref int selfHeals)
		{
			playersHealed.Add((byte)((Entity)target).whoAmI);
		}, (Player target) => !playersHealed.Contains((byte)((Entity)target).whoAmI));
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 15; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-3, 4), 125, default(Color), 1f).noGravity = false;
		}
		return true;
	}
}
