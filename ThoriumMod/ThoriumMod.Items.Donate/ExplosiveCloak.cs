using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "ExplosionCloak" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ExplosiveCloak : ThoriumItem
{
	private int backSlot = -1;

	private int frontSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			backSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Back", (EquipType)5, (ModItem)null, ((ModType)this).Name + "_Back", (EquipTexture)null);
			frontSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Front", (EquipType)6, (ModItem)null, ((ModType)this).Name + "_Front", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
		Sets.IncludeCapeFrontAndBack[((ModItem)this).Item.bodySlot] = new IncludeCapeFrontAndBackInfo
		{
			backCape = backSlot,
			frontCape = frontSlot
		};
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.vanity = true;
	}
}
