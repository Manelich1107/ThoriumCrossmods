using CalamityBardHealer.Buffs;
using CalamityBardHealer.Projectiles;
using CalamityMod.CalPlayer;
using CalamityMod.CalPlayer.Dashes;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AuricTeslaFeatheredHeadwear : ModItem
{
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
		((ModItem)this).Item.defense = 37;
		((ModItem)this).Item.maxStack = 1;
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
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		player.crimsonRegen = true;
		player.GetModPlayer<CalamityPlayer>().bloodflareSet = true;
		player.GetModPlayer<CalamityPlayer>().tarraSet = true;
		player.GetModPlayer<CalamityPlayer>().godSlayer = true;
		player.GetModPlayer<CalamityPlayer>().auricSet = true;
		if (Main.myPlayer == ((Entity)player).whoAmI && !player.HasBuff(ModContent.BuffType<AlluringSong>()) && !player.HasBuff(ModContent.BuffType<AlluringSongCD>()) && ThoriumHotkeySystem.ArmorKey.JustPressed)
		{
			player.AddBuff(ModContent.BuffType<AlluringSong>(), 300, true, false);
		}
		if (player.GetModPlayer<CalamityPlayer>().godSlayerDashHotKeyPressed || (player.dashDelay != 0 && player.GetModPlayer<CalamityPlayer>().LastUsedDashID == GodslayerArmorDash.ID))
		{
			player.GetModPlayer<CalamityPlayer>().DeferredDashID = GodslayerArmorDash.ID;
			player.dash = 0;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && ++player.GetModPlayer<ThorlamityPlayer>().tarragonBeat > 60)
		{
			player.GetModPlayer<ThorlamityPlayer>().tarragonBeat = 0;
			int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Tarragon Chapeau"), player.MountedCenter + Utils.NextVector2Circular(Main.rand, 320f, 320f), ((Entity)player).velocity, ModContent.ProjectileType<TarragonQuarterRest>(), DefenseStat.op_Implicit(player.statDefense * (1f + player.endurance) * 3f), 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Tarragon Chapeau"), ((Entity)Main.projectile[z]).Center + Utils.NextVector2Circular(Main.rand, 160f, 160f), ((Entity)player).velocity, ModContent.ProjectileType<TarragonQuarterRest>(), DefenseStat.op_Implicit(player.statDefense * (1f + player.endurance) * 3f), 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardBuffDuration += 300;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.inspirationRegenBonus += 0.2f;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardResourceDropBoost += 0.45f;
		player.thorns += 3f;
		player.ignoreWater = true;
		player.AddBuff(ModContent.BuffType<global::CalamityBardHealer.Buffs.CalamityBell>(), 2, true, false);
		player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.AuricTeslaFeatheredHeadwear.SetBonus");
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<TarragonChapeau>(), 1).AddIngredient(ModContent.ItemType<BloodflareSirenSkull>(), 1)
				.AddIngredient(ModContent.ItemType<GodSlayerDeathsingerCowl>(), 1)
				.AddIngredient(calamity.Find<ModItem>("AuricBar").Type, 12)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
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
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("AuricTeslaBodyArmor").Type)
		{
			return legs.type == calamity.Find<ModItem>("AuricTeslaCuisses").Type;
		}
		return false;
	}
}
