using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ProtogenMask : ThoriumItem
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
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "ProtogenSuit", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "ProtogenLeggings", (EquipType)2);
		}
		return false;
	}

	public override void UpdateVanitySet(Player player)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		modPlayer.setVanityProtogen = true;
		if (modPlayer.setVanityProtogenTimer2 <= 0)
		{
			modPlayer.setVanityProtogenTimer += 0.005f;
			if (modPlayer.setVanityProtogenTimer >= 0.75f)
			{
				modPlayer.setVanityProtogenTimer2 = 1;
			}
		}
		else
		{
			modPlayer.setVanityProtogenTimer -= 0.005f;
			if (modPlayer.setVanityProtogenTimer <= 0f)
			{
				modPlayer.setVanityProtogenTimer2 = 0;
			}
		}
		float ratio = modPlayer.setVanityProtogenTimer / 2f;
		Lighting.AddLight(((Entity)player).position, 0f, ratio, ratio);
	}
}
