using System.Collections.Generic;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "BeholderTentaclesCosmetic" })]
[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BeholderTentacles : SoulsItem
{
	public override bool Eternity => true;

	public override List<AccessoryEffect> ActiveSkillTooltips => new List<AccessoryEffect> { (AccessoryEffect)(object)AccessoryEffectLoader.GetEffect<BeholderTentacles2>() };

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.waterWalk = true;
		player.waterWalk2 = true;
		player.fireWalk = true;
		player.autoJump = true;
		player.jumpSpeedBoost += 1.6f;
		player.extraFall += 10;
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.BeholderTentacles>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<BeholderTentacles2>(player, ((ModItem)this).Item);
	}
}
