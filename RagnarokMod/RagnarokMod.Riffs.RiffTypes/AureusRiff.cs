using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Riffs;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs.RiffTypes;

public class AureusRiff : Riff
{
	public override float Range => 1200f;

	public override int CooldownTicks => 10800;

	public override void SetStaticDefaults()
	{
		base.Empowerments.Add<FlightTime>((byte)2);
		base.Empowerments.Add<DamageReduction>((byte)3);
		base.Empowerments.Add<LifeRegeneration>((byte)2);
		base.Empowerments.Add<MovementSpeed>((byte)1);
		base.Empowerments.Add<AttackSpeed>((byte)2);
		base.Empowerments.Add<Damage>((byte)2);
	}

	public override void SafeUpdate(Player bardPlayer, Player target)
	{
	}

	public override void SafeOnStart(Player bardPlayer, Player target)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (target == bardPlayer)
		{
			Projectile.NewProjectile(((Entity)bardPlayer).GetSource_FromThis((string)null), ((Entity)bardPlayer).Center, Vector2.Zero, ModContent.ProjectileType<StellarAurora>(), 0, 0f, ((Entity)bardPlayer).whoAmI, (float)((Entity)bardPlayer).whoAmI, 0f, 0f);
		}
	}
}
