using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpiritualistRobe : ModItem
{
	private int legSlot = -1;

	private int waistSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Legs", (EquipType)2, (ModItem)null, ((ModType)this).Name + "_Legs", (EquipTexture)null);
			waistSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Waist", (EquipType)8, (ModItem)null, ((ModType)this).Name + "_Waist", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		if (legSlot != -1)
		{
			Sets.HidesBottomSkin[legSlot] = true;
		}
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(waistSlot, (EquipType)8, (EquipType)1);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.vanity = true;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		robes = true;
		equipSlot = legSlot;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.waist = waistSlot;
	}
}
