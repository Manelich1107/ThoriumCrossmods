using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Omni;

[LegacyName(new string[] { "OmniMarkHead", "MasterMarksmansScouterSet" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MasterMarksmansScouter : ThoriumItem
{
	public static readonly int BulletDamage = 24;

	public static readonly int ScoutedDamage = 10;

	public static readonly int SetEradicateChance = 5;

	public static readonly int SetBossLifeRequirement = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { BulletDamage, ScoutedDamage });

	public static LocalizedText SetBonusText { get; private set; }

	public static LocalizedText EradicatedText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
		EradicatedText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Eradicated", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 26;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.bulletDamage += (float)BulletDamage / 100f;
		thoriumPlayer.masterMarksmansScouter = true;
		thoriumPlayer.masterMarksmansScouterVision = true;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int type = ModContent.ProjectileType<MasterMarksmansScouterPro>();
			if (player.ownedProjectileCounts[type] < 1)
			{
				Projectile.NewProjectile(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<AssassinsGuard>())
		{
			return legs.type == ModContent.ItemType<AssassinsWalkers>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[2] { SetEradicateChance, SetBossLifeRequirement });
		player.GetThoriumPlayer().masterMarksmansScouterSet = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
