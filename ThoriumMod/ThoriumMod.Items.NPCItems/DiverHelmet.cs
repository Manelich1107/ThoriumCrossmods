using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DiverHelmet : ModItem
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
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.vanity = true;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.front = frontSlot;
	}
}
