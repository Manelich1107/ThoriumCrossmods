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
public class IntergelacticProtectorHelm : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CatalystMod");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 26;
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
		((ModItem)this).Item.defense = 27;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.44f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.33f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.11f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 11f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 4;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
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
		player.setBonus = player.setBonus + "\n" + Language.GetTextValue("Mods.CalamityBardHealer.Items.IntergelacticProtectorHelm.SetBonus", (object)player.GetModPlayer<ThoriumPlayer>().healBonus);
		IntergelacticHeadMelee.SetBonus(player, ((ModItem)this).Item);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.22f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 6;
		player.GetModPlayer<ThorlamityPlayer>().intergelacticHealer = true;
	}

	public override void AddRecipes()
	{
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<StatigelFoxMask>(), 1).AddIngredient(catalyst.Find<ModItem>("MetanovaBar").Type, 6)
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
