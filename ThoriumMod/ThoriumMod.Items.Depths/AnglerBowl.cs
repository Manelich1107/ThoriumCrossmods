using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.LightPets;

namespace ThoriumMod.Items.Depths;

public class AnglerBowl : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<AnglerBowlPro>(), ModContent.BuffType<AnglerBowlBuff>());
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
	}
}
