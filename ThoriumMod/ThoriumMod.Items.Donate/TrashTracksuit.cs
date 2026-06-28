using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TrashTracksuit : ThoriumItem
{
	private int frontSlot = -1;

	private int backSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			frontSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Front", (EquipType)6, (ModItem)null, ((ModType)this).Name + "_Front", (EquipTexture)null);
			backSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Back", (EquipType)5, (ModItem)null, ((ModType)this).Name + "_Back", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(frontSlot, (EquipType)6, (EquipType)1);
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(backSlot, (EquipType)5, (EquipType)1);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.vanity = true;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.front = frontSlot;
		player.back = backSlot;
	}
}
