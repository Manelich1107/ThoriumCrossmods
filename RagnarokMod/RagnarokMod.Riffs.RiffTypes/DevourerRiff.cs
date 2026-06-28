using CalamityMod;
using CalamityMod.Projectiles.Boss;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Riff;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs.RiffTypes;

public class DevourerRiff : Riff
{
	public override float Range => 1200f;

	public override int CooldownTicks => 7200;

	public override void SetStaticDefaults()
	{
		base.Empowerments.Add<Damage>((byte)4);
		base.Empowerments.Add<DamageReduction>((byte)4);
		base.Empowerments.Add<ResourceMaximum>((byte)5);
		base.Empowerments.Add<ResourceRegen>((byte)5);
	}

	public override void SafeUpdate(Player bardPlayer, Player target)
	{
		CalamityUtils.Calamity(target).infiniteFlight = true;
	}

	public override void SafeOnStart(Player bardPlayer, Player target)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(((Entity)bardPlayer).GetSource_FromThis((string)null), ((Entity)bardPlayer).Center, Vector2.Zero, ModContent.ProjectileType<DoGTeleportRift>(), 0, 0f, -1, 0f, 0f, 0f);
		Projectile.NewProjectile(((Entity)bardPlayer).GetSource_FromThis((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<DevourerRiffSine>(), 0, 0f, ((Entity)target).whoAmI, (float)((Entity)target).whoAmI, 0f, 0f);
	}
}
