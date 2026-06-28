using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.NPCItems;

public class AncientCheeseBlock : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<AncientRat>(), ModContent.BuffType<AncientRatBuff>());
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
