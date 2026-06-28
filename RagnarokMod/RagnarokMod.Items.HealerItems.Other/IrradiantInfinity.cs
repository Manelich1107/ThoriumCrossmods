using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Other;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.Other;

public class IrradiantInfinity : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Type, (DrawAnimation)new DrawAnimationVertical(6, 8, false));
		Sets.AnimatesAsSoul[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		base.isHealer = true;
		((ModItem)this).Item.damage = 1550;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<IrradiantRed>();
		((ModItem)this).Item.shootSpeed = 18f;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.UseSound = RagnarokModSounds.none;
		((ModItem)this).Item.noUseGraphic = true;
		base.radiantLifeCost = 16;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanUseItem(Player player)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile[] projectile = Main.projectile;
			foreach (Projectile p in projectile)
			{
				if (((Entity)p).active && p.owner == ((Entity)player).whoAmI && (p.type == ModContent.ProjectileType<IrradiantBlue>() || p.type == ModContent.ProjectileType<IrradiantPurple>()))
				{
					return false;
				}
			}
			((ModItem)this).Item.UseSound = RagnarokModSounds.none;
			((ModItem)this).Item.shoot = ModContent.ProjectileType<IrradiantBlue>();
			((ModItem)this).Item.shootSpeed = 0f;
			((ModItem)this).Item.mana = 200;
		}
		else
		{
			Projectile[] projectile2 = Main.projectile;
			foreach (Projectile p2 in projectile2)
			{
				if (((Entity)p2).active && p2.owner == ((Entity)player).whoAmI && p2.type == ModContent.ProjectileType<IrradiantPurple>())
				{
					return false;
				}
			}
			((ModItem)this).Item.UseSound = RagnarokModSounds.Red;
			((ModItem)this).Item.shoot = ModContent.ProjectileType<IrradiantRed>();
			((ModItem)this).Item.shootSpeed = 18f;
			((ModItem)this).Item.mana = 10;
		}
		return ((ThoriumItem)this).CanUseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<IrradiantBlue>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		return true;
	}

	public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Item[((ModItem)this).Type].Value;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.UIScaleMatrix);
		spriteBatch.Draw(texture, position, (Rectangle?)frame, new Color(255, 80, 80) * 0.6f, 0f, origin, scale, (SpriteEffects)0, 0f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.UIScaleMatrix);
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Item[((ModItem)this).Type].Value;
		Rectangle frame = ((Main.itemAnimations[((ModItem)this).Type] != null) ? Main.itemAnimations[((ModItem)this).Type].GetFrame(texture, -1) : texture.Bounds);
		Vector2 origin = Utils.Size(frame) / 2f;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		spriteBatch.Draw(texture, ((Entity)((ModItem)this).Item).Center - Main.screenPosition, (Rectangle?)frame, new Color(255, 80, 80) * 0.6f, rotation, origin, scale, (SpriteEffects)0, 0f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<RuinousSoul>(), 15).AddIngredient(ModContent.ItemType<Necroplasm>(), 15)
			.AddIngredient(ModContent.ItemType<CosmiliteBar>(), 5)
			.AddTile(ModContent.TileType<CosmicAnvil>())
			.Register();
	}
}
