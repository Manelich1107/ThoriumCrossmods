using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "ClairvoyantCatalyst" })]
public class TeleologicImposition : ThoriumItem
{
	private static readonly Vector3 lightColor = new Vector3(0.1f, 0.35f, 0.55f);

	public override void SetStaticDefaults()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		Sets.AnimatesAsSoul[((ModItem)this).Item.type] = true;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 14, false));
	}

	public override void SetDefaults()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 145;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 50;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.UseSound = SoundID.Item101;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GlassOrbPro1>();
		((ModItem)this).Item.shootSpeed = 9f;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	private static void OffsetItem(Player player, Rectangle heldItemFrame)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			int offSetX = ((((Entity)player).direction == 1) ? 14 : 22);
			player.itemLocation.X = ((Entity)player).Center.X - (float)heldItemFrame.Width * 0.5f + (float)offSetX;
			player.itemLocation.Y = player.MountedCenter.Y - (float)heldItemFrame.Height * 0.5f;
			player.itemRotation = 0f;
		}
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OffsetItem(player, heldItemFrame);
	}

	public override void HoldStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!player.pulley)
		{
			OffsetItem(player, heldItemFrame);
			Lighting.AddLight(player.RotatedRelativePoint(player.itemLocation + Utils.Size(heldItemFrame) / 2f + ((Entity)player).velocity + new Vector2((float)(((Entity)player).direction * 21), 0f), true, true), lightColor);
		}
	}

	public override void PostUpdate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModItem)this).Item).Center, lightColor);
	}

	public override bool CanUseItem(Player player)
	{
		if (player.ownedProjectileCounts[ModContent.ProjectileType<GlassOrbPro1>()] < 1 && player.ownedProjectileCounts[ModContent.ProjectileType<GlassOrbPro2>()] < 1)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<GlassOrbPro3>()] < 1;
		}
		return false;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		player.itemRotation = 0f;
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(((Entity)player).direction * 34), ((Entity)player).Center.Y, velocity.X, velocity.Y, ModContent.ProjectileType<GlassOrbPro1>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTeleologicImposition, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(170, 20);
		donatorRecipe.AddIngredient(ModContent.ItemType<ConcentratedThorium>(), 8);
		donatorRecipe.AddIngredient(3457, 8);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
