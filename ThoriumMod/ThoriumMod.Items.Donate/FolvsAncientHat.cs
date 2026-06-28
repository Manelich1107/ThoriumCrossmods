using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "FolvHat" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FolvsAncientHat : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "FolvsAncientRobe", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "FolvsAncientLeggings", (EquipType)2);
		}
		return false;
	}

	public override void UpdateVanitySet(Player player)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		modPlayer.setVanityFolv = true;
		if (modPlayer.setVanityFolvTimer2 <= 0)
		{
			modPlayer.setVanityFolvTimer += 0.01f;
			if (modPlayer.setVanityFolvTimer >= 0.75f)
			{
				modPlayer.setVanityFolvTimer2 = 1;
			}
			return;
		}
		modPlayer.setVanityFolvTimer -= 0.01f;
		if (modPlayer.setVanityFolvTimer <= 0f)
		{
			if (modPlayer.setVanityFolvStage > 0)
			{
				modPlayer.setVanityFolvStage = 0;
			}
			else
			{
				modPlayer.setVanityFolvStage = 1;
			}
			modPlayer.setVanityFolvTimer2 = 0;
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleFolvsClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 8);
		donatorRecipe.AddIngredient(154, 15);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
