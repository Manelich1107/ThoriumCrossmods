using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritBardHealer.Projectiles;
using SpiritMod;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace SpiritBardHealer.Items;

public class Transfusion : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		SpiritGlowmask.AddGlowMask(((ModItem)this).Item.type, ((ModItem)this).Texture + "_Glow");
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		base.healType = (HealType)1;
		base.healAmount = 12;
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
		base.healDisplay = true;
		base.isHealer = true;
		base.radiantLifeCost = 6;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((Entity)((ModItem)this).Item).width = 56;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 45, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item8;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.Transfusion>();
		((ModItem)this).Item.shootSpeed = 9f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Vector2 val = Vector2.Normalize(velocity);
			Vector2 size = ((Entity)((ModItem)this).Item).Size;
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position + val * (((Vector2)(ref size)).Length() - 16f), velocity, type, 0, 0f, -1, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spirit.Find<ModItem>("DreamstrideEssence").Type, 9).AddIngredient(thorium.Find<ModItem>("UnholyShards").Type, 3)
				.AddTile(16)
				.Register();
		}
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModItem)this).Item).position, 0.42f, 0.02f, 0.13f);
		GlowmaskUtils.DrawItemGlowMaskWorld(spriteBatch, ((ModItem)this).Item, ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2).Value, rotation, scale);
	}
}
