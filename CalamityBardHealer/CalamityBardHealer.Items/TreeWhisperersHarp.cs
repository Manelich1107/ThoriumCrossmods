using System;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class TreeWhisperersHarp : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<DamageReduction>((byte)3, 0);
		base.Empowerments.AddInfo<Defense>((byte)3, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)3, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 78;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.damage = 189;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 24, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("Turquoise").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<WhisperingTrunk>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = SoundID.Item26;
		((BardItem)this).InspirationCost = 2;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 64f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("Nocturne").Type, 1).AddIngredient(calamity.Find<ModItem>("AnahitasArpeggio").Type, 1)
				.AddIngredient(calamity.Find<ModItem>("UelibloomBar").Type, 7)
				.AddTile(412)
				.Register();
		}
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
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += Utils.RotatedBy(new Vector2(22f, 4f) * -player.Directions, (double)player.itemRotation, default(Vector2));
	}
}
