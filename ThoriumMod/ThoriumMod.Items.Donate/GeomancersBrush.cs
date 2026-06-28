using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class GeomancersBrush : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 66;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 12;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 80, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GeomancersBrushPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse == 2)
		{
			mult = 0f;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 4;
			((ModItem)this).Item.UseSound = SoundID.Item24;
			((ModItem)this).Item.noUseGraphic = false;
		}
		else
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.UseSound = SoundID.Item8;
			((ModItem)this).Item.noUseGraphic = true;
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 3f;
		}
		return 1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.itemGeomancersBrushFade = 1.8f;
		MiscHelper.CycleEnum(ref thoriumPlayer.itemGeomancersBrushStage);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleGeomancersBrush, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(2260, 20);
		donatorRecipe.AddIngredient(ModContent.ItemType<Cloth>(), 8);
		donatorRecipe.AddIngredient(520, 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
