using System;
using MacroBardHealer.Projectiles;
using Macrocosm.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace MacroBardHealer.Items;

public class ApolliumHarp : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<LifeRegeneration>((byte)3, 0);
		base.Empowerments.AddInfo<DamageReduction>((byte)3, 0);
		base.Empowerments.AddInfo<Defense>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 18;
		((ModItem)this).Item.damage = 144;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = 10000;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 6f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::MacroBardHealer.Projectiles.ApolliumHarp>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = SoundID.Item26;
		((BardItem)this).InspirationCost = 1;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = -1; i <= 1; i++)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)(Utils.NextFloat(Main.rand, -0.01f, 0.01f) + (float)Math.PI / 16f * (float)i), default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, Utils.NextFloat(Main.rand, -1f, 1f), 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override void UseItemFrame(Player player)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (ModLoader.HasMod("Look") && player.compositeFrontArm.enabled && player.itemAnimation > 0)
		{
			float attackTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)((attackTime > 0.66f || attackTime < 0.33f) ? 3 : 2);
			player.compositeFrontArm.rotation -= attackTime * ((float)Math.PI / 4f) * 0.1f * (float)((Entity)player).direction * player.gravDir;
		}
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2(-16f, 4f) * player.Directions, (double)player.itemRotation, default(Vector2));
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<ApolliumBar>(12).AddTile(412)
			.Register();
	}
}
