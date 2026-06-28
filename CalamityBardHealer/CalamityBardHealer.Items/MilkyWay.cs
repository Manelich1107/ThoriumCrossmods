using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class MilkyWay : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.crit = 46;
		((ModItem)this).Item.damage = 290;
		base.scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 112;
		((Entity)((ModItem)this).Item).height = 102;
		((ModItem)this).Item.scale = 1.2f;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CosmicPurple").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 28, 0, 0);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.MilkyWay>();
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = -1;
			p = ((player.altFunctionUse != 2) ? Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f) : Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * -320f, type, damage, knockback, ((Entity)player).whoAmI, (float)(Main.rand.Next(2, 5) + 1) * 0.1f, (float)player.itemTime, 0f));
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<Syzygy>(), 1).AddIngredient(calamity.Find<ModItem>("CosmiliteBar").Type, 8)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}
}
