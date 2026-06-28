using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ZRemoved;

public class SoulGem : ThoriumItem
{
	public static readonly int Endurance = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Endurance });

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.accessory = true;
		isCheat = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.aggro -= 800;
		player.yoyoString = true;
		player.endurance += (float)Endurance / 100f;
		player.GetThoriumPlayer().accSoulGem = true;
	}
}
