using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FiestaPantaloons : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 12;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.value = Item.buyPrice(0, 5, 0, 0);
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += 0.15f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardBuffDuration += 120;
		player.aggro -= 15;
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("PlantChunk").Type, 16).AddIngredient(154, 12)
				.AddIngredient(150, 3)
				.AddTile(134)
				.Register();
		}
	}
}
