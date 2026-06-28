using Microsoft.Xna.Framework;
using Spooky.Core;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace SpookyBardHealer.Items;

public class Colonoschord : BardItem, ICauldronOutput
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Defense>((byte)2, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 66;
		((Entity)((ModItem)this).Item).height = 94;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.damage = 35;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("Spooky").Find<ModRarity>("SentientRarity").Type;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 11f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.Colonoschord>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = SoundID.Item26;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[type] == 0)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Main.projectile[p].spriteDirection = ((Entity)player).direction;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<Tapeworm>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("Nocturne").Type, 1).AddIngredient(spooky.Find<ModItem>("SentientHeart").Type, 1)
				.AddTile((int)((ModBlockType)spooky.Find<ModTile>("Cauldron")).Type)
				.Register();
		}
	}
}
