using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class RichLeaf : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<HolyGoat>(), ModContent.BuffType<HolyGoatBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
	}
}
