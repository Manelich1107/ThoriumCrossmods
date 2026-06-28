using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VampireHunterVest : ThoriumItem
{
	private int waistSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			waistSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Waist", (EquipType)8, (ModItem)null, ((ModType)this).Name + "_Waist", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(waistSlot, (EquipType)8, (EquipType)1);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
		((ModItem)this).Item.vanity = true;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.waist = waistSlot;
	}
}
