using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "DeepDarkShellShieldCosmetic" })]
[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DeepDarkShellShield : SoulsItem
{
	public override bool Eternity => true;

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
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 8;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<ThoriumPlayer>().MetalShieldMax = 20;
		player.noKnockback = true;
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.DeepDarkShellShield>(player, ((ModItem)this).Item);
	}
}
