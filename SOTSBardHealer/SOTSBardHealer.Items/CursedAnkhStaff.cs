using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace SOTSBardHealer.Items;

public class CursedAnkhStaff : ThoriumItem, VoidHybrid
{
	public int VoidCost => 8;

	public override void SetDefaults()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		base.healType = (HealType)1;
		base.healAmount = 12;
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
		base.healDisplay = true;
		base.isHealer = true;
		base.radiantLifeCost = 2;
		((ModItem)this).Item.damage = 28;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 86;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.useStyle = 14;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 25, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CursedAnkh>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (player.ownedProjectileCounts[type] == 0 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position + new Vector2(12f, -40f), velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("CursedMatter").Type, 8).AddIngredient(sots.Find<ModItem>("RoyalRubyShard").Type, 10)
				.AddTile(16)
				.Register();
		}
	}

	public override bool MagicPrefix()
	{
		return true;
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-12f, 8f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-12f, 8f) * player.Directions;
	}
}
