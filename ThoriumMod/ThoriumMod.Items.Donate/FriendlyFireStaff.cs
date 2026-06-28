using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "SpiritFireWand" })]
public class FriendlyFireStaff : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.mana = 15;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 60;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item45;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<FriendlyFireStaffPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleFriendlyFireStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3261, 10);
		donatorRecipe.AddIngredient(ModContent.ItemType<PurifiedShards>(), 15);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
