using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.MagicItems;

[LegacyName(new string[] { "TimeBook" })]
public class TimeGate : ModItem
{
	public override void SetDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 75;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item67;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TimeGatePro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(531, 1);
		obj.AddIngredient(ModContent.ItemType<DarkMatter>(), 8);
		obj.AddIngredient(3783, 2);
		obj.AddTile(101);
		obj.Register();
	}
}
