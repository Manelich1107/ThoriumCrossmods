using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MusicPlayerNotActivated : MusicPlayerItemBase
{
	public override bool UsesDefaultDisplayName => true;

	public override LocalizedText Tooltip => LocalizedText.Empty;

	public override void SafeSetBardDefaults()
	{
		accessoryType = AccessoryType.Normal;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.vanity = true;
	}

	public override void SafeUpdateVanity(Player player, EquipType type)
	{
		SpawnNoteEffect(player);
	}
}
