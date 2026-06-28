using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DarkNexusMask : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "DarkNexusRobe", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "DarkNexusLeggings", (EquipType)2);
		}
		return false;
	}

	public override void UpdateVanitySet(Player player)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		modPlayer.setVanityDarkNexus = true;
		if (modPlayer.setVanityDarkNexusTimer2 <= 0)
		{
			modPlayer.setVanityDarkNexusTimer += 0.005f;
			if (modPlayer.setVanityDarkNexusTimer >= 0.75f)
			{
				modPlayer.setVanityDarkNexusTimer2 = 1;
			}
		}
		else
		{
			modPlayer.setVanityDarkNexusTimer -= 0.005f;
			if (modPlayer.setVanityDarkNexusTimer <= 0f)
			{
				modPlayer.setVanityDarkNexusTimer2 = 0;
			}
		}
		Lighting.AddLight(((Entity)player).Center, modPlayer.setVanityDarkNexusTimer, 0f, 0f);
	}
}
