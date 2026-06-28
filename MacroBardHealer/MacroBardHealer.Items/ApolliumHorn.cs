using MacroBardHealer.Projectiles;
using Macrocosm.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace MacroBardHealer.Items;

public class ApolliumHorn : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<AttackSpeed>((byte)3, 0);
		base.Empowerments.AddInfo<CriticalStrikeChance>((byte)3, 0);
		base.Empowerments.AddInfo<FlatDamage>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.damage = 128;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = 10000;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::MacroBardHealer.Projectiles.ApolliumHorn>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bard_Horn;
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			position += Utils.RotatedBy(new Vector2(56f, 10f * player.gravDir * (float)((Entity)player).direction), (double)Utils.ToRotation(velocity), default(Vector2));
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, -0.7853981852531433, default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, 0.7853981852531433, default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, 15f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= Utils.RotatedBy(new Vector2((float)(ModLoader.HasMod("Look") ? 3 : 5), (float)(ModLoader.HasMod("Look") ? 1 : 3)) * player.Directions, (double)player.itemRotation, default(Vector2));
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<ApolliumBar>(12).AddTile(412)
			.Register();
	}
}
