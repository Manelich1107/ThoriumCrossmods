using Macrocosm.Common.Players;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace MacroBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TyphiumLeggings : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.defense = 7;
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += 0.1f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.techPointsMax++;
		MacrocosmPlayer modPlayer2 = player.GetModPlayer<MacrocosmPlayer>();
		modPlayer2.SpaceProtection += 1f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (head.ModItem is TyphiumHood && body.ModItem is TyphiumChestplate)
		{
			return legs.ModItem is TyphiumLeggings;
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<TyphiumBar>(12).AddTile(412)
			.Register();
	}
}
