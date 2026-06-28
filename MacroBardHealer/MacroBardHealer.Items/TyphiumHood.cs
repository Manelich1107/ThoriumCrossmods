using Macrocosm.Common.Players;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace MacroBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TyphiumHood : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateEquip(Player player)
	{
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.techPointsMax++;
		player.GetCritChance(DamageClass.Throwing) += 10f;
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
		((ModItem)this).CreateRecipe(1).AddIngredient<TyphiumBar>(8).AddTile(412)
			.Register();
	}
}
