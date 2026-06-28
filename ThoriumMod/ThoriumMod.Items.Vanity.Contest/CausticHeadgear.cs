using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CausticHeadgear : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Cescade";

	public override void SafeSetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 30;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<CausticRobe>())
		{
			return legs.type == ModContent.ItemType<CausticLeggings>();
		}
		return false;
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
