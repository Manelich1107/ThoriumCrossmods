using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;
using ThoriumRework.Buffs;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class SoulofEternity : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		return item.ModItem is EternitySoul;
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		PlayerHelper.GetThoriumPlayer(player).MetalShieldMax = 40;
		int combatTime = BannerofWar.combatTime[((Entity)player).whoAmI];
		BannerofWar.combatTime[((Entity)player).whoAmI] += ((!PlayerHelper.GetThoriumPlayer(player).OutOfCombat && combatTime < 300) ? 1 : ((PlayerHelper.GetThoriumPlayer(player).OutOfCombat && combatTime > 0) ? (-1) : 0));
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)combatTime / 1500f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.healBonus += (int)((float)combatTime / 60f);
		if (player.ZoneSkyHeight && player.suffocateDelay < 5)
		{
			player.buffImmune[68] = true;
		}
		player.buffImmune[ModContent.BuffType<GraniteSurge>()] = true;
		player.buffImmune[ModContent.BuffType<Bubbled>()] = true;
		player.buffImmune[ModContent.BuffType<VampiresCurseBuff>()] = true;
		AccessoryEffectLoader.AddEffect<BannerofWar>(player, item);
		AccessoryEffectLoader.AddEffect<BandofCratons>(player, item);
		AccessoryEffectLoader.AddEffect<StarScoutReticle>(player, item);
		AccessoryEffectLoader.AddEffect<QueenJellyPin>(player, item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.VampireCape>(player, item);
		AccessoryEffectLoader.AddEffect<ZephyrWings>(player, item);
		AccessoryEffectLoader.AddEffect<UndyingGaze>(player, item);
		AccessoryEffectLoader.AddEffect<BeholderTentacles>(player, item);
		AccessoryEffectLoader.AddEffect<StriderMouthguard>(player, item);
		AccessoryEffectLoader.AddEffect<BeholderTentacles2>(player, item);
		AccessoryEffectLoader.AddEffect<StriderMouthguard2>(player, item);
		AccessoryEffectLoader.AddEffect<DeepDarkShellShield>(player, item);
		if (ZephyrWings.zephyrResetTimer[((Entity)player).whoAmI] > 0)
		{
			ZephyrWings.zephyrResetTimer[((Entity)player).whoAmI]++;
		}
		if (player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()))
		{
			player.endurance = 1f;
			player.stealth = 1f;
		}
	}
}
