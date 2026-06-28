using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class ScubaCurva : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<FlatDamage>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 17;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bard_Horn;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ScubaCurvaPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, -3f);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		position.Y = ((Entity)player).Center.Y - 2f;
		velocity.X = 5.35f * (float)((Entity)player).direction;
		velocity.Y = 0f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 10);
		obj.AddIngredient(ModContent.ItemType<DepthScale>(), 6);
		obj.AddTile(16);
		obj.Register();
	}
}
