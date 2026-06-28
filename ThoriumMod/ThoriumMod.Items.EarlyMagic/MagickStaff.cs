using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.EarlyMagic;

[LegacyName(new string[] { "MagikStaff" })]
public class MagickStaff : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MagickStaffPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Siphon>(), 1);
		obj.AddIngredient(ModContent.ItemType<Ignite>(), 1);
		obj.AddIngredient(ModContent.ItemType<Dissolve>(), 1);
		obj.AddIngredient(ModContent.ItemType<Poison>(), 1);
		obj.AddIngredient(ModContent.ItemType<Stun>(), 1);
		obj.AddIngredient(ModContent.ItemType<Freeze>(), 1);
		obj.AddIngredient(ModContent.ItemType<Confuse>(), 1);
		obj.AddIngredient(ModContent.ItemType<Charm>(), 1);
		obj.AddIngredient(ModContent.ItemType<Pierce>(), 1);
		obj.AddTile(18);
		obj.Register();
	}
}
