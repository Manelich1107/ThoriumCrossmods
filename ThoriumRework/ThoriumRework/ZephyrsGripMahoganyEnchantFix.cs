using FargowiltasSouls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class ZephyrsGripMahoganyEnchantFix : GlobalProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("FargowiltasSouls");
	}

	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		if (!(projectile.ModProjectile is ZephyrsGripPro))
		{
			return projectile.ModProjectile is ZephyrsGripHatchlingPro;
		}
		return true;
	}

	public override void PostAI(Projectile projectile)
	{
		Player player = Main.player[projectile.owner];
		if (AccessoryEffectLoader.HasEffect<MahoganyEffect>(player))
		{
			MahoganyEffect.MahoganyHookAI(projectile, FargoExtensionMethods.FargoSouls(player));
		}
	}

	public override void OnKill(Projectile projectile, int timeLeft)
	{
		Player player = Main.player[projectile.owner];
		if (AccessoryEffectLoader.HasEffect<MahoganyEffect>(player) && AccessoryEffectLoader.HasEffect<ZephyrWings>(player))
		{
			player.wingTime = player.wingTimeMax + player.rocketTimeMax;
		}
	}
}
