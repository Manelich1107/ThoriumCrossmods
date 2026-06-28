using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SunnySandals : ContestVanityItemBase
{
	public static int legSlotFemale = -1;

	public override int ContestYear => 2024;

	public override string SetCreator => "sun_dew";

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlotFemale = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "Female_Legs", (EquipType)2, (ModItem)null, ((ModItem)this).Texture + "Female_Legs", (EquipTexture)null);
		}
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 1;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		if (!male)
		{
			equipSlot = legSlotFemale;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 15);
		obj.AddIngredient(63, 3);
		obj.AddTile(86);
		obj.Register();
	}
}
