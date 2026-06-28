using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SpiritBardHealer.Projectiles;
using SpiritMod.Projectiles.Clubs;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Items;

public class LodestoneMegaMace : ModItem
{
	private const int ChargeTime = 44;

	private const float Acceleration = 17f;

	private const int MinDamage = 48;

	private const int MaxDamage = 164;

	private const float MinKnockback = 10f;

	private const float MaxKnockback = 20f;

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.knockBack = 10f;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.useTime = 320;
		((ModItem)this).Item.useAnimation = 320;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.shootSpeed = 1f;
		((Entity)((ModItem)this).Item).width = 84;
		((Entity)((ModItem)this).Item).height = 84;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.LodestoneMegaMace>();
	}

	public override bool? CanAutoReuseItem(Player player)
	{
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, 0f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		StatModifier meleeDMG = player.GetTotalDamage(DamageClass.Melee);
		StatModifier meleeKB = player.GetTotalKnockback(DamageClass.Melee);
		ModProjectile modProjectile = Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).ModProjectile;
		ClubProj clubProj = (ClubProj)(object)((modProjectile is ClubProj) ? modProjectile : null);
		if (clubProj != null)
		{
			float speedMult = player.GetTotalAttackSpeed(DamageClass.Melee);
			clubProj.SetStats((int)(44f * MathHelper.Max(0.15f, 2f - speedMult)), 17f, (int)((StatModifier)(ref meleeDMG)).ApplyTo(48f), (int)((StatModifier)(ref meleeDMG)).ApplyTo(164f), (float)(int)((StatModifier)(ref meleeKB)).ApplyTo(10f), (float)(int)((StatModifier)(ref meleeKB)).ApplyTo(20f));
		}
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		StatModifier meleeStat = Main.LocalPlayer.GetTotalDamage(DamageClass.Melee);
		foreach (TooltipLine line in tooltips)
		{
			if (line.Mod == "Terraria" && line.Name == "Damage")
			{
				line.Text = $"{(int)((StatModifier)(ref meleeStat)).ApplyTo(48f)}-{(int)((StatModifier)(ref meleeStat)).ApplyTo(164f)}" + (object)Language.GetText("LegacyTooltip.2");
			}
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("LodeStoneIngot").Type, 18).AddTile(134)
				.Register();
		}
	}
}
