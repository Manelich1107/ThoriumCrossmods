using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Riff;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs.RiffTypes;

public class ToxicWavesRiff : Riff
{
	public override float Range => 1200f;

	public override int CooldownTicks => 5400;

	public override void SetStaticDefaults()
	{
		base.Empowerments.Add<Defense>((byte)3);
		base.Empowerments.Add<LifeRegeneration>((byte)3);
		base.Empowerments.Add<DamageReduction>((byte)3);
	}

	public override void SafeOnStart(Player bardPlayer, Player target)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(((Entity)bardPlayer).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<ToxicWavesVortex>(), 0, 0f, ((Entity)target).whoAmI, (float)((Entity)target).whoAmI, 0f, 0f);
	}
}
