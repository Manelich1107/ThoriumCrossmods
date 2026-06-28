using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Steel;

[LegacyName(new string[] { "SteelMallet" })]
public class SteelHammer : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 21;
		((ModItem)this).Item.useAnimation = 27;
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.hammer = 60;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}
}
