using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Granite;

public class GraniteReflector : ModItem
{
	public override void SetStaticDefaults()
	{
		BangarangSupport.RegisterBoomerang(((ModItem)this).Type, new BoomerangInfo(((ModItem)this).Item.shoot, 1));
	}

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraniteReflectorPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
