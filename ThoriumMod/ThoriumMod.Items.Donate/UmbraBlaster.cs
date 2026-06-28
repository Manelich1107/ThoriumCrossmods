using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "RedFragmentBlaster" })]
public class UmbraBlaster : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 31;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 64;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item36;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 2f);
	}

	public override bool? UseItem(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item62, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		SoundStyle val = SoundID.Item103;
		val = ((SoundStyle)(ref val)).WithVolumeScale(0.67f);
		val = ((SoundStyle)(ref val)).WithPitchOffset(-0.5f);
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return base.UseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<UmbraBlasterPro>(), damage, knockback, ((Entity)player).whoAmI, (float)type, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleRedFragmentBlaster, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3788, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 10);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/UmbraBlaster_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
