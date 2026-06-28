using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AstroBeetleHusk : ModItem
{
	public static readonly int DamageReduction = 5;

	public static readonly int LifeShield = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { DamageReduction, LifeShield });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		thoriumPlayer.MetalShieldMax = LifeShield;
	}
}
