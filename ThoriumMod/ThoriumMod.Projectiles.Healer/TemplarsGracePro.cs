using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class TemplarsGracePro : ModProjectile
{
	private List<byte> playersHealed;

	private static readonly int maxPlayersHealed = 3;

	public float HealMult => 1f - (float)playersHealed.Count * 0.25f;

	public override void SetDefaults()
	{
		playersHealed = new List<byte>(maxPlayersHealed);
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = maxPlayersHealed;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.alpha = 85;
		((ModProjectile)this).Projectile.light = 0.25f;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * (0.01f * (float)((ModProjectile)this).Projectile.alpha);
	}

	public override void AI()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f) ? 0.25f : (-0.25f));
		if (playersHealed.Count > 0)
		{
			((ModProjectile)this).Projectile.alpha = 85 - playersHealed.Count * 35;
		}
		for (int i = 0; i < maxPlayersHealed - playersHealed.Count; i++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 204, 0f, 0f, 100, default(Color), 0.8f);
			obj.velocity *= 0.2f;
			obj.noGravity = true;
		}
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.ThoriumHeal(7, 30f, onHealEffects: true, bonusHealing: false, delegate(Player healer, Player target, ref int heals, ref int selfHeals)
		{
			heals = (int)((float)(heals + healer.GetThoriumPlayer().healBonus) * HealMult);
			playersHealed.Add((byte)((Entity)target).whoAmI);
		}, (Player target) => !playersHealed.Contains((byte)((Entity)target).whoAmI));
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 204, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1f).noGravity = true;
		}
		return true;
	}
}
