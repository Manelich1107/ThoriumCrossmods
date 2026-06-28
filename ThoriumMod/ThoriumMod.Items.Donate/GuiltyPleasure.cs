using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GuiltyPleasure : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override bool CanChangePitch => false;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<Defense>(2);
		Empowerments.AddInfo<DamageReduction>(2);
		Empowerments.AddInfo<InvincibilityFrames>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 28;
		base.InspirationCost = 5;
		((Entity)((ModItem)this).Item).width = 25;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GuiltyPleasurePro>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleGuiltyPleasure, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<AcousticGuitar>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<SoulofPlight>(), 8);
		donatorRecipe.AddIngredient(549, 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
