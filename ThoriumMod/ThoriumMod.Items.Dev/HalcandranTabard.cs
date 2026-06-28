using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HalcandranTabard : DevItemBase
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

	public override void SafeSetStaticDefaults()
	{
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(frontSlot, (EquipType)6, (EquipType)1);
		ThoriumEquipTextureSystem.MapEquipTextureToDyeSlot(backSlot, (EquipType)5, (EquipType)1);
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		player.front = frontSlot;
		player.back = backSlot;
	}
}
