using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossBuriedChampion;

[LegacyName(new string[] { "ChampionsBarrier" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ChampionsRebuttal : ModItem
{
	public static readonly int DamageMax = 300;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DamageMax });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().championsRebuttal = true;
	}
}
