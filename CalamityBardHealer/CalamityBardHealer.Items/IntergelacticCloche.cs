using System.Collections.Generic;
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
public class IntergelacticCloche : ModItem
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
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			((ModItem)this).Item.rare = catalyst.Find<ModRarity>("SuperbossRarity").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 8;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		((ModItem)this).Item.defense = 17;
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
		damage += 0.18f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.18f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 18f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardHomingSpeedBonus += 0.12f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardHomingRangeBonus += 0.12f;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardBounceBonus += 3;
	}

	public override void UpdateArmorSet(Player player)
	{
		try
		{
			using List<string>.Enumerator enumerator = CatalystPlayer.AsteroidVisToggleKey.GetAssignedKeys((InputMode)0).GetEnumerator();
			if (enumerator.MoveNext())
			{
				string key = enumerator.Current;
				player.setBonus = Language.GetTextValue("Mods.CatalystMod.ArmorSetBonus.IntergelacticAll", (object)Language.GetTextValue("Mods.CatalystMod.Common.BoundKey", (object)key));
			}
			else
			{
				player.setBonus = Language.GetTextValue("Mods.CatalystMod.ArmorSetBonus.IntergelacticAll", (object)Language.GetTextValue("Mods.CatalystMod.Common.UnboundKey"));
			}
		}
		catch
		{
		}
		player.setBonus = player.setBonus + "\n" + Language.GetTextValue("Mods.CalamityBardHealer.Items.IntergelacticCloche.SetBonus");
		IntergelacticHeadMelee.SetBonus(player, ((ModItem)this).Item);
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.inspirationRegenBonus += 0.17f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardResourceMax2 += 7;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardBuffDuration += 120;
		player.GetModPlayer<ThorlamityPlayer>().intergelacticBard = true;
	}

	public override void AddRecipes()
	{
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<StatigelEarrings>(), 1).AddIngredient(catalyst.Find<ModItem>("MetanovaBar").Type, 6)
				.AddTile(412)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod catalyst = default(Mod);
		if (!ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			return true;
		}
		if (head.type == ((ModItem)this).Type && body.type == catalyst.Find<ModItem>("IntergelacticBreastplate").Type)
		{
			return legs.type == catalyst.Find<ModItem>("IntergelacticGreaves").Type;
		}
		return false;
	}
}
