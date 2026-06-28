using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AquamarineRobe : ModItem
{
	private int legSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)2}", (EquipType)2, (ModItem)(object)this, (string)null, (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 40, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 1;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		robes = true;
		equipSlot = legSlot;
	}

	public override void UpdateEquip(Player player)
	{
		player.hasGemRobe = true;
		player.statManaMax2 += 40;
		player.manaCost -= 0.08f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(262, 1);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 10);
		obj.AddTile(86);
		obj.Register();
	}
}
