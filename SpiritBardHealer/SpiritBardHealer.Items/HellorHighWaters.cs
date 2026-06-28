using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SpiritBardHealer.Projectiles;
using SpiritMod.Projectiles.Clubs;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Items;

public class HellorHighWaters : ModItem
{
	private int MinDamage = 108;

	private int MaxDamage = 516;

	private const int ChargeTime = 24;

	private const float Acceleration = 18f;

	private const float MinKnockback = 10f;

	private const float MaxKnockback = 20f;

	public override void SetDefaults()
	{
		Mod thorium = default(Mod);
		bool retiered = ModLoader.TryGetMod("ThoriumRework", ref thorium) && (bool)thorium.Call(new object[1] { "ArePrimordialsRetiered" });
		MinDamage = (retiered ? 222 : 108);
		MaxDamage = (retiered ? 888 : 516);
		((ModItem)this).Item.damage = MinDamage;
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
		((Entity)((ModItem)this).Item).width = 90;
		((Entity)((ModItem)this).Item).height = 90;
		((ModItem)this).Item.crit = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.HellorHighWaters>();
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
			clubProj.SetStats((int)(24f * MathHelper.Max(0.15f, 2f - speedMult)), 18f, (int)((StatModifier)(ref meleeDMG)).ApplyTo((float)MinDamage), (int)((StatModifier)(ref meleeDMG)).ApplyTo((float)MaxDamage), (float)(int)((StatModifier)(ref meleeKB)).ApplyTo(10f), (float)(int)((StatModifier)(ref meleeKB)).ApplyTo(20f));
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
				line.Text = $"{(int)((StatModifier)(ref meleeStat)).ApplyTo((float)MinDamage)}-{(int)((StatModifier)(ref meleeStat)).ApplyTo((float)MaxDamage)}" + (object)Language.GetText("LegacyTooltip.2");
			}
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("OceanEssence").Type, 3).AddTile(412)
				.Register();
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
