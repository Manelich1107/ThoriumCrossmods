using CalamityBardHealer.Buffs;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BloodflareSirenSkull : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("PureGreen").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 26, 0, 0);
		((ModItem)this).Item.defense = 26;
		((ModItem)this).Item.maxStack = 1;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.1f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 10f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.12f;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("BloodstoneCore").Type, 11).AddIngredient(calamity.Find<ModItem>("RuinousSoul").Type, 2)
				.AddTile(412)
				.Register();
		}
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		ModKeybind armorKey = ThoriumHotkeySystem.ArmorKey;
		if (Main.myPlayer == ((Entity)player).whoAmI && !player.HasBuff(ModContent.BuffType<AlluringSong>()) && !player.HasBuff(ModContent.BuffType<AlluringSongCD>()) && armorKey.JustPressed)
		{
			player.AddBuff(ModContent.BuffType<AlluringSong>(), 300, true, false);
		}
		player.crimsonRegen = true;
		player.GetModPlayer<CalamityPlayer>().bloodflareSet = true;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardBuffDuration += 240;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.08f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 5f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.05f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardResourceMax2 += 4;
		string assignedKeys = "";
		for (int i = 0; i < armorKey.GetAssignedKeys((InputMode)0).Count; i++)
		{
			assignedKeys = ((i >= armorKey.GetAssignedKeys((InputMode)0).Count - 1) ? (assignedKeys + armorKey.GetAssignedKeys((InputMode)0)[i]) : (assignedKeys + armorKey.GetAssignedKeys((InputMode)0)[i] + ", "));
		}
		player.setBonus = Language.GetText("Mods.CalamityBardHealer.Items.BloodflareSirenSkull.SetBonus").Format(new object[1] { assignedKeys }).ToString() + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PostMoonLord.BloodflareBodyArmor.CommonSetBonus");
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return true;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("BloodflareBodyArmor").Type)
		{
			return legs.type == calamity.Find<ModItem>("BloodflareCuisses").Type;
		}
		return false;
	}
}
