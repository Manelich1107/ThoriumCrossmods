using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class UpDownBalloon : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.jumpBoost = true;
		if (player.controlDown && !player.controlUp)
		{
			player.maxFallSpeed *= (((Entity)player).wet ? 2.25f : 2.5f);
			bool colliding = ((Entity)(object)player).IsOnStandableGround();
			if (((Entity)player).velocity.Y < player.maxFallSpeed && !colliding)
			{
				((Entity)player).velocity.Y += 0.2f;
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleUpDownBalloon, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(159, 1);
		donatorRecipe.AddIngredient(173, 20);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
	}
}
