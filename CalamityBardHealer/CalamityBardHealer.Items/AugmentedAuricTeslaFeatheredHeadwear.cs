using System.Collections.Generic;
using CalamityBardHealer.Buffs;
using CalamityMod.CalPlayer;
using CalamityMod.CalPlayer.Dashes;
using CatalystMod;
using CatalystMod.Items.Armor.Intergelactic;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[ExtendsFromMod(new string[] { "CatalystMod" })]
[JITWhenModsEnabled(new string[] { "CatalystMod" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AugmentedAuricTeslaFeatheredHeadwear : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CatalystMod");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 28;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		((ModItem)this).Item.defense = 43;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.25f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 20f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.12f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardHomingSpeedBonus += 0.2f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardHomingRangeBonus += 0.2f;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardBounceBonus += 3;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.crimsonRegen = true;
		player.GetModPlayer<CalamityPlayer>().bloodflareSet = true;
		player.GetModPlayer<CalamityPlayer>().godSlayer = true;
		player.GetModPlayer<CalamityPlayer>().auricSet = true;
		player.GetModPlayer<ThorlamityPlayer>().intergelacticBard = true;
		if (Main.myPlayer == ((Entity)player).whoAmI && !player.HasBuff(ModContent.BuffType<AlluringSong>()) && !player.HasBuff(ModContent.BuffType<AlluringSongCD>()) && ThoriumHotkeySystem.ArmorKey.JustPressed)
		{
			player.AddBuff(ModContent.BuffType<AlluringSong>(), 300, true, false);
		}
		if (player.GetModPlayer<CalamityPlayer>().godSlayerDashHotKeyPressed || (player.dashDelay != 0 && player.GetModPlayer<CalamityPlayer>().LastUsedDashID == GodslayerArmorDash.ID))
		{
			player.GetModPlayer<CalamityPlayer>().DeferredDashID = GodslayerArmorDash.ID;
			player.dash = 0;
		}
		try
		{
			using List<string>.Enumerator enumerator = CatalystPlayer.AsteroidVisToggleKey.GetAssignedKeys((InputMode)0).GetEnumerator();
			if (enumerator.MoveNext())
			{
				string key = enumerator.Current;
				player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.AugmentedAuricTeslaFeatheredHeadwear.SetBonus", (object)Language.GetTextValue("Mods.CatalystMod.Common.BoundKey", (object)key));
			}
			else
			{
				player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.AugmentedAuricTeslaFeatheredHeadwear.SetBonus", (object)Language.GetTextValue("Mods.CatalystMod.Common.UnboundKey"));
			}
		}
		catch
		{
		}
		IntergelacticHeadMelee.SetBonus(player, ((ModItem)this).Item);
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardBuffDuration += 300;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.inspirationRegenBonus += 0.2f;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardResourceDropBoost += 0.45f;
		player.thorns += 3f;
		player.ignoreWater = true;
		player.AddBuff(ModContent.BuffType<CalamityBell>(), 2, true, false);
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.HasMod("CatalystMod") && ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<IntergelacticCloche>(), 1).AddIngredient(ModContent.ItemType<BloodflareSirenSkull>(), 1)
				.AddIngredient(ModContent.ItemType<GodSlayerDeathsingerCowl>(), 1)
				.AddIngredient(calamity.Find<ModItem>("AuricBar").Type, 12)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		if (((ModItem)this).Item.social)
		{
			return;
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name == "Defense")
			{
				m.Text = ((ModItem)this).Item.defense - 6 + "[c/70f4f4:(+6)]" + (object)Lang.tip[25];
				break;
			}
		}
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return false;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("AuricTeslaBodyArmor").Type && CatalystHelpers.Catalyst(body).augmented && legs.type == calamity.Find<ModItem>("AuricTeslaCuisses").Type)
		{
			return CatalystHelpers.Catalyst(legs).augmented;
		}
		return false;
	}
}
