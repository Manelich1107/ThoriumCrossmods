using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class ObsidianStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 26;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.mana = 14;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.UseSound = SoundID.Item73;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ObsidianStaffPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleObsidianStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(173, 20);
		donatorRecipe.AddIngredient(175, 6);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
