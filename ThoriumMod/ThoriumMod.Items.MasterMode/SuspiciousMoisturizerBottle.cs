using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.MasterMode;

public class SuspiciousMoisturizerBottle : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<SuspiciousMoisturizerBottlePro>(), ModContent.BuffType<SuspiciousMoisturizerBottleBuff>());
		((ModItem)this).Item.master = true;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
	}
}
