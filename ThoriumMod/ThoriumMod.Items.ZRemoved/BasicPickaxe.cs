using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.ZRemoved;

public class BasicPickaxe : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.damage = 200000;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 1;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.pick = 225;
		((ModItem)this).Item.tileBoost = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		isCheat = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}
}
