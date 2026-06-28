using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "Cymbals" })]
public class FrostwindCymbals : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override bool CanChangePitch => false;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<JumpHeight>(2);
		Empowerments.AddInfo<FlightTime>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 52;
		base.InspirationCost = 4;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 15;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FrostwindCymbalsPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(520, 6);
		obj.AddIngredient(521, 6);
		obj.AddIngredient(2161, 1);
		obj.AddTile(134);
		obj.Register();
	}
}
