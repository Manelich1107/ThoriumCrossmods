using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.MasterMode;

public class RottenMeat : PetItemBase
{
	public override void SetDefaults()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<RottenMeatPro>(), ModContent.BuffType<RottenMeatBuff>());
		((ModItem)this).Item.master = true;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.UseSound = SoundID.Item42;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
	}
}
