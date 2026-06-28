using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LotusPro2 : HomingLotusPro
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool HomingOnPlayer => true;

	public override float Distance => 750f;

	public override float Speed => 4f;

	public override bool PlayerCanBeHomedInOn(Player healer, Player player)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (base.PlayerCanBeHomedInOn(healer, player))
		{
			return Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)player).Center, 1, 1);
		}
		return false;
	}

	public override void GetSpawnDustParams(out int type, out Color color)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		type = 254;
		color = default(Color);
	}

	public override void GetDustParams(out int type, out Color color, out float velocityMult)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		type = 86;
		color = default(Color);
		velocityMult = 0f;
	}

	public override void Heal()
	{
		((ModProjectile)this).Projectile.ThoriumHeal(1, 30f, onHealEffects: true, bonusHealing: true, null, null, -1, ignoreHealer: false);
	}
}
