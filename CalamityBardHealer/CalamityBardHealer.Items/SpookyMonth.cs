using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace CalamityBardHealer.Items;

public class SpookyMonth : BardItem
{
	private int bigSkull = -1;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)3, 0);
		base.Empowerments.AddInfo<Damage>((byte)4, 0);
		base.Empowerments.AddInfo<FlatDamage>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 102;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 7;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.reuseDelay = 35;
		((ModItem)this).Item.damage = 555;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2.5f;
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
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 13f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.SpookyMonth>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bard_Horn;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (player.itemAnimation == player.itemAnimationMax && bigSkull++ >= 4)
		{
			bigSkull = 0;
		}
		if (bigSkull < 4 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (bigSkull == 3)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 72f, velocity, ModContent.ProjectileType<SpookyMonthBig>(), damage * 7, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				bigSkull++;
			}
			else
			{
				float rotOff = (float)Main.rand.Next(-99, 100) * 0.015f;
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 72f, Utils.RotatedBy(velocity, (double)(rotOff * -0.25f), default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, rotOff, (float)(-Main.rand.Next(20)) - 1f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("CadaverCornet").Type, 1).AddIngredient(thorium.Find<ModItem>("BoneTrumpet").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("HotHorn").Type, 1)
				.AddIngredient(calamity.Find<ModItem>("CosmiliteBar").Type, 8)
				.AddIngredient(calamity.Find<ModItem>("NightmareFuel").Type, 20)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}
}
