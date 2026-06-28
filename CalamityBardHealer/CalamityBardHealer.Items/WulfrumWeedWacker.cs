using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class WulfrumWeedWacker : ScytheItem
{
	internal Vector2? oldVelocity;

	private int swingDirection;

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 9;
		base.scytheSoulCharge = 1;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 66;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.noUseGraphic = false;
		((ModItem)this).Item.useTime = 44;
		((ModItem)this).Item.useAnimation = 44;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.WulfrumWeedWacker>();
		((ModItem)this).Item.scale = 1.1f;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (swingDirection != -1 && swingDirection != 1)
		{
			swingDirection = 1;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float attackTime = ((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize((Vector2)(((_003F?)oldVelocity) ?? (Main.MouseWorld - player.MountedCenter))), type, damage, knockback, ((Entity)player).whoAmI, attackTime, attackTime, 0f);
			((Entity)Main.projectile[z]).direction = swingDirection;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		swingDirection = -swingDirection;
		oldVelocity = null;
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("WulfrumMetalScrap").Type, 10).AddTile(16)
				.Register();
		}
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-6f, 12f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = Vector2.Zero;
	}

	public override bool MeleePrefix()
	{
		return true;
	}
}
