using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HexingDress : ThoriumItem
{
	private int legSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Legs", (EquipType)2, (ModItem)null, ((ModType)this).Name + "_Legs", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
		if (legSlot != -1)
		{
			Sets.HidesBottomSkin[legSlot] = true;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.vanity = true;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		robes = true;
		equipSlot = legSlot;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleHexingClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 8);
		donatorRecipe.AddIngredient(521, 8);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
