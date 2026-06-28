using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumHyperDisc : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		BangarangSupport.RegisterBoomerang(((ModItem)this).Type, new BoomerangInfo(((ModItem)this).Item.shoot, -1));
	}

	public override void SetDefaults()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 104;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.crit = 6;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TerrariumHyperDiscPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 8);
		obj.AddTile(412);
		obj.Register();
	}
}
