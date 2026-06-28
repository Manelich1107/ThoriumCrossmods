using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Ragnarok.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items;

public class FaceMelterOverride : BardItem, ILocalizedModType, IModType
{
	public override string Texture => "CalamityMod/Items/Weapons/Magic/FaceMelter";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<Damage>((byte)4, 0);
		base.Empowerments.AddInfo<AttackSpeed>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		((BardItem)this).InspirationCost = 1;
		((ModItem)this).Item.damage = 180;
		((Entity)((ModItem)this).Item).width = 56;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		CalamityUtils.Calamity(((ModItem)this).Item).donorItem = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MelterNote1>();
		((ModItem)this).Item.UseSound = SoundID.Item47;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shootSpeed = 20f;
		((ModItem)this).Item.holdStyle = 5;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-17f, 10f);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-17f, 10f) * player.Directions;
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
		Vector2 offset = new Vector2(-17f, 10f) * player.Directions;
		player.itemLocation += offset;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanPlayInstrument(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useTime = 20;
			((ModItem)this).Item.useAnimation = 20;
		}
		else
		{
			((ModItem)this).Item.useTime = 5;
			((ModItem)this).Item.useAnimation = 10;
		}
		return ((BardItem)this).CanPlayInstrument(player);
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<MelterAmpOverride>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		if (Main.rand.Next(2) == 0)
		{
			damage = (int)((float)damage * 1.5f);
			type = ModContent.ProjectileType<MelterNote1>();
		}
		else
		{
			velocity.X *= 1.5f;
			velocity.Y *= 1.5f;
			type = ModContent.ProjectileType<MelterNote2>();
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(1305, 1).AddIngredient(4715, 1)
			.AddIngredient<CosmiliteBar>(8)
			.AddIngredient<NightmareFuel>(20)
			.AddTile<CosmicAnvil>()
			.Register();
	}
}
