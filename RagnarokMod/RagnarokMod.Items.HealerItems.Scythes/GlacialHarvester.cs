using System;
using CalamityMod;
using CalamityMod.Cooldowns;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class GlacialHarvester : ScytheItem
{
	public class GlacialSlamCooldown : CooldownHandler
	{
		public static string ID => "GlacialSlamCooldown";

		public override bool ShouldDisplay => true;

		public override bool SavedWithPlayer => true;

		public override bool PersistsThroughDeath => true;

		public override LocalizedText DisplayName => Language.GetText("Mods.RagnarokMod.Items.HealerItems.Scythes.GlacialHarvester.Cooldown");

		public override string Texture => "RagnarokMod/Items/HealerItems/Scythes/GlacialHarvester";

		public override Color OutlineColor => Color.LightSkyBlue;

		public override Color CooldownStartColor => Color.LightCyan;

		public override Color CooldownEndColor => Color.LightSteelBlue;

		public override void DrawExpanded(SpriteBatch spriteBatch, Vector2 position, float opacity, float scale)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			Texture2D value = ModContent.Request<Texture2D>(((CooldownHandler)this).Texture, (AssetRequestMode)2).Value;
			Texture2D value2 = ModContent.Request<Texture2D>(((CooldownHandler)this).OutlineTexture, (AssetRequestMode)2).Value;
			Texture2D value3 = ModContent.Request<Texture2D>(((CooldownHandler)this).ChargeBarTexture, (AssetRequestMode)2).Value;
			spriteBatch.End();
			spriteBatch.Begin((SpriteSortMode)1, BlendState.AlphaBlend, (SamplerState)null, (DepthStencilState)null, (RasterizerState)null, (Effect)null, Main.UIScaleMatrix);
			((CooldownHandler)this).ApplyBarShaders(opacity);
			spriteBatch.Draw(value3, position, (Rectangle?)null, Color.White * opacity, 0f, Utils.Size(value3) * 0.5f, scale, (SpriteEffects)0, 0f);
			spriteBatch.End();
			spriteBatch.Begin((SpriteSortMode)0, (BlendState)null, (SamplerState)null, (DepthStencilState)null, (RasterizerState)null, (Effect)null, Main.UIScaleMatrix);
			spriteBatch.Draw(value2, position, (Rectangle?)null, ((CooldownHandler)this).OutlineColor * opacity, 0f, Utils.Size(value2) * 0.5f, scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(value, position, (Rectangle?)null, Color.White * opacity, 0f, Utils.Size(value) * 0.5f, scale / 2f, (SpriteEffects)0, 0f);
		}

		public override void DrawCompact(SpriteBatch spriteBatch, Vector2 position, float opacity, float scale)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			Texture2D value = ModContent.Request<Texture2D>(((CooldownHandler)this).Texture, (AssetRequestMode)2).Value;
			Texture2D value2 = ModContent.Request<Texture2D>(((CooldownHandler)this).OutlineTexture, (AssetRequestMode)2).Value;
			Texture2D value3 = ModContent.Request<Texture2D>(((CooldownHandler)this).OverlayTexture, (AssetRequestMode)2).Value;
			Color outlineColor = ((CooldownHandler)this).OutlineColor;
			spriteBatch.Draw(value2, position, (Rectangle?)null, outlineColor * opacity, 0f, Utils.Size(value2) * 0.5f, scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(value, position, (Rectangle?)null, Color.White * opacity, 0f, Utils.Size(value) * 0.5f, scale / 2f, (SpriteEffects)0, 0f);
			int num = (int)Math.Ceiling((float)value3.Height * (1f - base.instance.Completion));
			Rectangle? val = new Rectangle(0, num, value3.Width, value3.Height - num);
			spriteBatch.Draw(value3, position + Vector2.UnitY * (float)num * scale, val, outlineColor * opacity * 0.9f, 0f, Utils.Size(value) * 0.25f, scale, (SpriteEffects)0, 0f);
		}
	}

	public int SlamCooldown = 300;

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 50;
		base.scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 54;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPinkBuyPrice;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GlacialHarvesterPro>();
		((ModItem)this).Item.shootSpeed = 0f;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.knockBack = 4f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			RagnarokModPlayer ragnarokPlayer = player.GetRagnarokModPlayer();
			if (CalamityUtils.Calamity(player).cooldowns.ContainsKey(GlacialSlamCooldown.ID))
			{
				return false;
			}
			CalamityUtils.AddCooldown(player, GlacialSlamCooldown.ID, SlamCooldown, true);
			((ModItem)this).Item.useTime = 16;
			((ModItem)this).Item.useAnimation = 16;
			((ModItem)this).Item.channel = false;
			((ModItem)this).Item.noMelee = true;
		}
		else
		{
			((ModItem)this).Item.useTime = 30;
			((ModItem)this).Item.useAnimation = 30;
			((ModItem)this).Item.channel = true;
			((ModItem)this).Item.noMelee = false;
		}
		return ((ThoriumItem)this).CanUseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile p = Main.projectile[i];
				if (((Entity)p).active && p.owner == ((Entity)player).whoAmI && p.type == ModContent.ProjectileType<GlacialSlam>())
				{
					return false;
				}
			}
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<GlacialSlam>(), damage * 3, knockback * 4f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			Projectile p2 = Main.projectile[j];
			if (((Entity)p2).active && p2.type == type && p2.owner == ((Entity)player).whoAmI)
			{
				return false;
			}
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.5f);
	}
}
