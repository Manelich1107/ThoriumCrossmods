using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.Riffs;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs.RiffTypes;

public class ShredderRiff : Riff
{
	public override float Range => 1200f;

	public override int CooldownTicks => 5400;

	public override void SetStaticDefaults()
	{
		base.Empowerments.Add<LifeRegeneration>((byte)2);
		base.Empowerments.Add<AttackSpeed>((byte)2);
	}

	public override void SafeUpdate(Player bardPlayer, Player target)
	{
		target.GetRagnarokModPlayer().shredderLifesteal = true;
	}

	public override void SafeOnStart(Player bardPlayer, Player target)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(((Entity)bardPlayer).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<ShredderTendrils>(), 0, 0f, ((Entity)target).whoAmI, (float)((Entity)target).whoAmI, 0f, 0f);
	}
}
