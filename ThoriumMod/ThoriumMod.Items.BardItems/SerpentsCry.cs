using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.BardItems;

public class SerpentsCry : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<FlatDamage>(3);
		Empowerments.AddInfo<Damage>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 48;
		base.InspirationCost = 3;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = ThoriumSounds.Tuba_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SerpentsCryPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, -6f);
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(((Entity)player).direction * 26), ((Entity)player).Center.Y - 6f, (float)((Entity)player).direction * 2.5f, -8.5f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AbyssalChitin>(), 10);
		obj.AddTile(134);
		obj.Register();
	}
}
