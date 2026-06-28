using System.Collections.Generic;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "VampireCapeCosmetic" })]
[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VampireCape : SoulsItem
{
	public override bool Eternity => true;

	public override List<AccessoryEffect> ActiveSkillTooltips => new List<AccessoryEffect> { (AccessoryEffect)(object)AccessoryEffectLoader.GetEffect<global::ThoriumRework.FargoAccessoryEffects.VampireCape>() };

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.buffImmune[30] = true;
		player.buffImmune[ModContent.BuffType<VampiresCurseBuff>()] = true;
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.VampireCape>(player, ((ModItem)this).Item);
	}
}
