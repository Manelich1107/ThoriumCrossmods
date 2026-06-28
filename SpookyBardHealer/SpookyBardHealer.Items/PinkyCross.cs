using Microsoft.Xna.Framework;
using Spooky.Core;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace SpookyBardHealer.Items;

public class PinkyCross : ThoriumItem, ICauldronOutput
{
	public override void SetDefaults()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.mana = 6;
		base.radiantLifeCost = 2;
		base.isHealer = true;
		((Entity)((ModItem)this).Item).width = 86;
		((Entity)((ModItem)this).Item).height = 84;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.knockBack = 0.2f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("Spooky").Find<ModRarity>("SentientRarity").Type;
		((ModItem)this).Item.UseSound = SoundID.Item4;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.PinkyCross>();
		((ModItem)this).Item.shootSpeed = 8f;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[type] == 0)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Top, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("PalmCross").Type, 1).AddIngredient(spooky.Find<ModItem>("SentientHeart").Type, 1)
				.AddTile((int)((ModBlockType)spooky.Find<ModTile>("Cauldron")).Type)
				.Register();
		}
	}
}
