using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.MasterMode;

public class SwordOfDestiny : PetItemBase
{
	public override void SetDefaults()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<SwordOfDestinyPro>(), ModContent.BuffType<SwordOfDestinyBuff>());
		((ModItem)this).Item.master = true;
		((ModItem)this).Item.UseSound = SoundID.Item71;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
	}
}
