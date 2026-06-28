using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class CrystalHydraulophone : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<Defense>((byte)2, 0);
		base.Empowerments.AddInfo<InvincibilityFrames>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.useStyle = 12;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.damage = 17;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.CrystalHydraulophone>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Item item = ((ModItem)this).Item;
		SoundStyle value = default(SoundStyle);
		((SoundStyle)(ref value))._002Ector("CalamityBardHealer/Sounds/CrystalHydraulophone", (SoundType)0);
		((SoundStyle)(ref value)).SoundLimitBehavior = (SoundLimitBehavior)1;
		((SoundStyle)(ref value)).MaxInstances = 5;
		item.UseSound = value;
		((ModItem)this).Item.scale = 0.9f;
		((BardItem)this).InspirationCost = 1;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		int j = Main.rand.Next(3);
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = -1; i <= 1; i++)
			{
				if (i != 0)
				{
					j += i;
					if (j > 2)
					{
						j = 0;
					}
					else if (j < 0)
					{
						j = 2;
					}
					if (j > 1)
					{
						((Vector2)(ref position))._002Ector(12f);
					}
					else if (j < 1)
					{
						((Vector2)(ref position))._002Ector(24f, 10f);
					}
					else
					{
						((Vector2)(ref position))._002Ector(36f, 8f);
					}
					position *= ((ModItem)this).Item.scale;
					int p = Projectile.NewProjectile((IEntitySource)(object)source, player.MountedCenter + Utils.RotatedBy(position * player.Directions, (double)player.fullRotation, default(Vector2)), -Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians((float)i * 5f) + player.fullRotation), default(Vector2)) * player.gravDir * ((Vector2)(ref velocity)).Length(), type, damage, knockback, ((Entity)player).whoAmI, 0f, 30f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("PearlShard").Type, 4).AddIngredient(calamity.Find<ModItem>("SeaPrism").Type, 8)
				.AddIngredient(calamity.Find<ModItem>("Navystone").Type, 4)
				.AddTile(16)
				.Register();
		}
	}

	public override void UseItemFrame(Player player)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		float attackTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
		if (attackTime < 0.3f && attackTime > 0.1f)
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
		}
		else if (attackTime < 0.8f && attackTime > 0.5f)
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
		}
		else
		{
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)3;
		}
		player.compositeBackArm.rotation -= Utils.RotatedBy(Vector2.UnitY, (double)(attackTime * (float)Math.PI), default(Vector2)).X * ((float)Math.PI / 4f) / 3f * (float)((Entity)player).direction;
		((ModItem)this).HoldItemFrame(player);
	}

	public override void HoldItemFrame(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-4f, 4f) * player.Directions;
	}
}
