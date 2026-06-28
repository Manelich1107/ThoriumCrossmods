using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CausticRobe : ContestVanityItemBase
{
	private int frontSlot = -1;

	public override int ContestYear => 2024;

	public override string SetCreator => "Cescade";

	public override void Load()
	{
		if (!Main.dedServ)
		{
			frontSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Front", (EquipType)6, (ModItem)null, ((ModType)this).Name + "_Front", (EquipTexture)null);
		}
	}

	public override void SafeSetStaticDefaults()
	{
		Sets.IncludedCapeFront[((ModItem)this).Item.bodySlot] = frontSlot;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 22;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 15);
		obj.AddIngredient(19, 5);
		obj.AddTile(86);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(225, 15);
		obj2.AddIngredient(706, 5);
		obj2.AddTile(86);
		obj2.Register();
	}
}
