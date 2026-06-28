using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class Trombone : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<FlatDamage>(1);
		Empowerments.AddInfo<CriticalStrikeChance>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		base.InspirationCost = 3;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.scale = 0.8f;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = ThoriumSounds.Trombone_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TromboneLaser>();
		((ModItem)this).Item.shootSpeed = 2f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, -6f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3783, 2);
		obj.AddIngredient(ModContent.ItemType<PharaohsBreath>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
