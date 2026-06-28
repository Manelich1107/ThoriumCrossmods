using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class Syringe : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
	}

	public override void SetDefaults()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.Ally;
		healAmount = 4;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.damage = 0;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 5);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SyringePro>();
		((ModItem)this).Item.shootSpeed = 9f;
		((ModItem)this).Item.ammo = ((ModItem)this).Item.type;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(100);
		obj.AddIngredient(ModContent.ItemType<Blood>(), 1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 2);
		obj.AddTile(18);
		obj.Register();
	}
}
