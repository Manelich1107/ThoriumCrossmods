using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HexingWig : ThoriumItem
{
	private int frontSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			frontSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Front", (EquipType)6, (ModItem)null, ((ModType)this).Name + "_Front", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(frontSlot, (EquipType)6, (EquipType)0);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.vanity = true;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.front = frontSlot;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorVanities.toggleHexingClothes, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(225, 5);
		donatorRecipe.AddIngredient(521, 5);
		donatorRecipe.AddTile(86);
		donatorRecipe.Register();
	}
}
