using System;
using System.Collections.Generic;
using System.IO;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Auric;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BossThePrimordials.Dream;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.HealerItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AuricTeslaHealerHead : ThoriumItem
{
	private bool darkAura;

	public override LocalizedText DisplayName => (ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing")) ? ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "DisplayNameEclipse", (Func<string>)null) : ((ModItem)this).DisplayName;

	private bool toggleEnabled
	{
		get
		{
			return darkAura && (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"));
		}
		set
		{
			darkAura = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.defense = 27;
		((ModItem)this).Item.rare = ModContent.RarityType<BurnishedAuric>();
		base.isHealer = true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		if (!toggleEnabled)
		{
			tooltips.RemoveAll((TooltipLine x) => x.Name == "Tooltip0");
			base.isDarkHealer = false;
		}
		else
		{
			base.isDarkHealer = true;
		}
		tooltips.Add(new TooltipLine(((ModType)this).Mod, "Toggle", ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "ToggleTooltip")));
		((ThoriumItem)this).ModifyTooltips(tooltips);
	}

	public override bool CanRightClick()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Utils.PressingShift(Main.keyState) && (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"));
	}

	public override void RightClick(Player player)
	{
		toggleEnabled = !toggleEnabled;
		((ModItem)this).Item.NetStateChanged();
	}

	public override bool ConsumeItem(Player player)
	{
		return false;
	}

	public override void SaveData(TagCompound tag)
	{
		tag.Add("toggleEffect", (object)toggleEnabled);
	}

	public override void LoadData(TagCompound tag)
	{
		toggleEnabled = tag.GetBool("toggleEffect");
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(toggleEnabled);
	}

	public override void NetReceive(BinaryReader reader)
	{
		toggleEnabled = reader.ReadBoolean();
	}

	public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			CalamityUtils.DrawInventoryDot(spriteBatch, position, new Vector2(16f, 16f) * Main.inventoryScale, toggleEnabled);
		}
	}

	public override void UpdateInventory(Player player)
	{
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<AuricTeslaBodyArmor>() && legs.type == ModContent.ItemType<AuricTeslaCuisses>();
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus");
		}
		else
		{
			player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonusHelheim");
		}
		CalamityPlayer modPlayer = CalamityUtils.Calamity(player);
		if (ModLoader.HasMod("ThoriumRework"))
		{
			modPlayer.tarraSet = true;
		}
		modPlayer.bloodflareSet = true;
		modPlayer.silvaSet = true;
		modPlayer.auricSet = true;
		player.thorns += 3f;
		player.ignoreWater = true;
		player.crimsonRegen = true;
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			player.GetRagnarokModPlayer().auricHealerSet = true;
			PlayerHelper.GetThoriumPlayer(player).darkAura = darkAura;
		}
		else
		{
			player.GetRagnarokModPlayer().tarraHealer = true;
		}
		player.GetRagnarokModPlayer().silvaHealer = true;
		player.GetRagnarokModPlayer().bloodflareHealer = true;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.5f;
		if (Main.myPlayer == ((Entity)player).whoAmI && ModLoader.HasMod("ThoriumRework"))
		{
			int type = ModContent.ProjectileType<GuardianHealer>();
			if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] < 1)
			{
				Projectile.NewProjectile(((Entity)player).GetSource_FromThis("tarraHealer"), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		RagnarokModPlayer modPlayer = player.GetRagnarokModPlayer();
		modPlayer.auricBoost = true;
		player.moveSpeed += 0.05f;
		player.manaCost *= 0.75f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= 0.8f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += 1.7f;
		thoriumPlayer.healBonus += 10;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 25f;
		player.statManaMax2 += 100;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			recipe.AddIngredient<DreamWeaversHood>(1);
			recipe.AddIngredient<DreamWeaversHelmet>(1);
		}
		else
		{
			recipe.AddIngredient<TarragonCowl>(1);
		}
		recipe.AddIngredient<BloodflareHeadHealer>(1);
		recipe.AddIngredient<SilvaHeadHealer>(1);
		if (ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			recipe.AddIngredient<ShadowspecBar>(12);
		}
		else
		{
			recipe.AddIngredient<AuricBar>(12);
		}
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}
}
