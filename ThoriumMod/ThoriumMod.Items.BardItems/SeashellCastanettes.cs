using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class SeashellCastanettes : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override bool CanChangePitch => false;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<AquaticAbility>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 18;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 22, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SeashellCastanettessPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(275, 6);
		obj.AddIngredient(2625, 2);
		obj.AddTile(16);
		obj.Register();
	}
}
