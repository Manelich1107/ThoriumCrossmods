using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BallnChain : ModItem
{
	public static readonly int DamageReduction = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DamageReduction });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		thoriumPlayer.ballnChain = true;
		player.moveSpeed -= 0.1f;
		player.jumpSpeedBoost -= 0.3f;
	}
}
