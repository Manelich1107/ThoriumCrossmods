using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "ExplosionBooties" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ExplosiveBooties : ThoriumItem
{
	private int legSlotFemale = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlotFemale = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "Female_Legs", (EquipType)2, (ModItem)null, ((ModType)this).Name + "Female_Legs", (EquipTexture)null);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.vanity = true;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		if (!male)
		{
			equipSlot = legSlotFemale;
		}
	}
}
