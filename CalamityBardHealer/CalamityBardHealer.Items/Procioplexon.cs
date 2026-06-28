using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class Procioplexon : ScytheItem
{
	private int swingDirection;

	internal int spin;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityEntropy");
	}

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 5500;
		base.scytheSoulCharge = 4;
		((Entity)((ModItem)this).Item).width = 90;
		((Entity)((ModItem)this).Item).height = 154;
		((ModItem)this).Item.value = 12000;
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			((ModItem)this).Item.rare = entropy.Find<ModRarity>("AbyssalBlue").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.noUseGraphic = false;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.scale = 1.25f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.Procioplexon>();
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
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (swingDirection != -1 && swingDirection != 1)
		{
			swingDirection = 1;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float attackTime = ((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize(Main.MouseWorld - player.MountedCenter), type, damage, knockback, ((Entity)player).whoAmI, attackTime, attackTime, player.GetAdjustedItemScale(((ModItem)this).Item));
			((Entity)Main.projectile[z]).direction = swingDirection;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		swingDirection = -swingDirection;
		if (++spin > 3)
		{
			spin = 1;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<PhoenicianBeak>(), 1).AddIngredient(entropy.Find<ModItem>("WyrmTooth").Type, 10)
				.AddIngredient(calamity.Find<ModItem>("ShadowspecBar").Type, 5)
				.AddTile((int)((ModBlockType)entropy.Find<ModTile>("AbyssalAltarTile")).Type)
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
		player.itemLocation += new Vector2(-24f, 36f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = Vector2.Zero;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool MeleePrefix()
	{
		return true;
	}
}
