using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.String;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.BardItems.String;

public class UnbreakableCombatUkulele : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<LifeRegeneration>((byte)3, 0);
		base.Empowerments.AddInfo<Defense>((byte)5, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 1000;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.scale = 1f;
		((ModItem)this).Item.useTime = 15;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 20f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.UseSound = ThoriumSounds.SuperGuitarNoise;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<UnbreakableCombatUkulelePro1>();
		((ModItem)this).Item.shootSpeed = 20f;
		((ModItem)this).Item.holdStyle = 5;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, 11f);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-10f, 11f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = new Vector2(-10f, 11f) * player.Directions;
		player.itemLocation += offset;
	}

	public override float UseTimeMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 2f : 1f;
	}

	public override float UseAnimationMultiplier(Player player)
	{
		return (player.altFunctionUse == 2) ? 2f : 1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanShoot(Player player)
	{
		return player.ownedProjectileCounts[ModContent.ProjectileType<UnbreakableCombatUkulelePro2>()] <= 0;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.25f, velocity.Y * 1.25f, ModContent.ProjectileType<UnbreakableCombatUkulelePro2>(), (int)((double)damage * 1.25), 3f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<ArmoredShell>(), 12);
		recipe.AddIngredient(ModContent.ItemType<Ukulele>(), 1);
		recipe.AddIngredient(ModContent.ItemType<RuinousSoul>(), 8);
		recipe.AddIngredient(ModContent.ItemType<ExodiumCluster>(), 30);
		recipe.AddTile(412);
		recipe.Register();
	}
}
