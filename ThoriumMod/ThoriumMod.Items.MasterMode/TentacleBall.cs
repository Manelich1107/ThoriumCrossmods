using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.LightPets;

namespace ThoriumMod.Items.MasterMode;

public class TentacleBall : PetItemBase
{
	public override void SetDefaults()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<TentacleBallPro>(), ModContent.BuffType<TentacleBallBuff>());
		((ModItem)this).Item.master = true;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
	}
}
