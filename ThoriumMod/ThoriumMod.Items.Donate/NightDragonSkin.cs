using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NightDragonSkin : ThoriumItem
{
	private int backSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			backSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Back", (EquipType)5, (ModItem)null, ((ModType)this).Name + "_Back", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.IncludedCapeBack[((ModItem)this).Item.bodySlot] = backSlot;
		Sets.IncludedCapeBackFemale[((ModItem)this).Item.bodySlot] = backSlot;
		if (backSlot != -1)
		{
			Sets.DrawInTailLayer[backSlot] = true;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.vanity = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleNightDragonClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 10);
		donatorRecipe.AddIngredient(521, 6);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
