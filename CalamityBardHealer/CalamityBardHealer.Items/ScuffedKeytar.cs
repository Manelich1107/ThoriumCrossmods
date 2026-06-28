using System;
using System.Collections.Generic;
using CalamityBardHealer.Projectiles;
using CalamityMod.CustomRecipes;
using CalamityMod.Items;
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

public class ScuffedKeytar : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<EmpowermentProlongation>((byte)2, 0);
		base.Empowerments.AddInfo<FlatDamage>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 62;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.damage = 47;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.75f;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 80, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.ScuffedKeytar>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Piano_Sound;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float rotation = Utils.ToRotation(velocity);
			if (rotation > (float)Math.PI / 2f)
			{
				rotation -= (float)Math.PI;
			}
			else if (rotation < -(float)Math.PI / 2f)
			{
				rotation += (float)Math.PI;
			}
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)((float)Math.PI / 4f * (float)((Entity)player).direction * 0.4f), default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, (float)(-((Entity)player).direction), 0f, rotation);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			Func<bool> condition = default(Func<bool>);
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("MysteriousCircuitry").Type, 15).AddIngredient(calamity.Find<ModItem>("DubiousPlating").Type, 5)
				.AddRecipeGroup("AnyMythrilBar", 10)
				.AddIngredient(548, 20)
				.AddCondition(ArsenalTierGatedRecipe.ConstructRecipeCondition(2, ref condition), condition)
				.AddTile(134)
				.Register();
		}
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-14f, 8f) * player.Directions;
	}

	public override void UseItemFrame(Player player)
	{
		((ModItem)this).HoldItemFrame(player);
	}

	public override void BardModifyTooltips(List<TooltipLine> list)
	{
		CalamityGlobalItem.InsertKnowledgeTooltip(list, 2, false);
	}
}
