using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "GigaNeedle" })]
public class TheGigaNeedle : ThoriumItem
{
	public static readonly int HealAmount = 4;

	public override void SetDefaults()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.Ally;
		healAmount = HealAmount;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 27, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheGigaNeedlePro>();
		((ModItem)this).Item.shootSpeed = 4f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Blood>(), 4);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 8);
		obj.AddTile(16);
		obj.Register();
	}
}
