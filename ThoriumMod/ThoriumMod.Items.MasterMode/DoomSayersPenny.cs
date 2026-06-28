using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.MasterMode;

public class DoomSayersPenny : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<DoomSayersPennySlagPro>(), ModContent.BuffType<DoomSayersPennyBuff>());
		((ModItem)this).Item.master = true;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
	}
}
