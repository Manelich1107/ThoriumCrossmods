using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class PlasmaStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 42;
		((Entity)((ModItem)this).Item).width = 56;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 45, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		Item item = ((ModItem)this).Item;
		SoundStyle item2 = SoundID.Item42;
		((SoundStyle)(ref item2)).PitchVariance = 0.15f;
		item.UseSound = item2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PlasmaStaffPro>();
		((ModItem)this).Item.shootSpeed = 4f;
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().itemPlasmaStaff = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 50f;
		if (MiscHelper.CanHitLine(position, position + muzzleOffset))
		{
			position += muzzleOffset;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.itemPlasmaStaffStack >= 20)
		{
			damage *= 10;
			SoundStyle val = SoundID.Item96;
			val = ((SoundStyle)(ref val)).WithVolumeScale(1.5f);
			val = ((SoundStyle)(ref val)).WithPitchOffset(0.15f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.75f, ModContent.ProjectileType<PlasmaStaffPro4>(), damage, 8f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else if (thoriumPlayer.itemPlasmaStaffStack >= 10)
		{
			damage *= 5;
			SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<PlasmaStaffPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else if (thoriumPlayer.itemPlasmaStaffStack >= 5)
		{
			SoundEngine.PlaySound(ref SoundID.Item9, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<PlasmaStaffPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		thoriumPlayer.itemPlasmaStaffStack = 0;
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePlasmaStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1225, 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<LifePoweredEnergyCell>(), 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/PlasmaStaff_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
