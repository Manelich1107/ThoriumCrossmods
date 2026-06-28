using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Bronze;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class TuningFork : BardItem
{
	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Tuned.EnemyDamageTakenIncrease });

	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<JumpHeight>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 28;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TuningForkPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BronzeAlloyFragments>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
