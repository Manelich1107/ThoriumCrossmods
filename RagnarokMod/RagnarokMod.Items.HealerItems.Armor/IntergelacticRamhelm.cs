using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.HealerItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IntergelacticRamhelm : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		Mod CatalystMod = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref CatalystMod))
		{
			((ModItem)this).Item.rare = CatalystMod.Find<ModRarity>("SuperbossRarity").Type;
			((ModItem)this).Item.value = 1500000;
		}
		else
		{
			((ModItem)this).Item.value = 1;
			((ModItem)this).Item.rare = 1;
		}
		((ModItem)this).Item.defense = 18;
	}

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CatalystMod");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod CatalystMod = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref CatalystMod))
		{
			return body.type == CatalystMod.Find<ModItem>("IntergelacticBreastplate").Type && legs.type == CatalystMod.Find<ModItem>("IntergelacticGreaves").Type;
		}
		return false;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		player.endurance += 0.12f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= 0.4f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += 0.7f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 15f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.15f;
		player.manaCost *= 0.9f;
		player.statManaMax2 += 60;
		thoriumPlayer.healBonus += 5;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		Mod CatalystMod = default(Mod);
		if (!ModLoader.TryGetMod("CatalystMod", ref CatalystMod))
		{
			return;
		}
		Item item = new Item();
		item.SetDefaults(CatalystMod.Find<ModItem>("IntergelacticHeadMelee").Type);
		item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		if (item.ModItem != null)
		{
			ModItem modItem = item.ModItem;
			if (modItem != null && player.GetRagnarokModPlayer().asteroidexhaustioncounter == 0)
			{
				modItem.UpdateArmorSet(player);
				player.setBonus = player.setBonus.Replace(" four ", " two ");
				player.setBonus += "\nHitting an enemy with an asteroid has an 5% chance to drop a heart\nPressing the 'Armor Ability' key will use up the asteroids to replenish 50 health and grants you a lifeshield of 100";
			}
			if (player.GetRagnarokModPlayer().asteroidexhaustioncounter != 0)
			{
				player.setBonus += "\nThe power of your asteroids is currently exhausted";
			}
			player.noKnockback = true;
			player.buffImmune[32] = true;
			player.buffImmune[33] = true;
			player.buffImmune[46] = true;
			player.buffImmune[47] = true;
			player.buffImmune[156] = true;
			player.buffImmune[31] = true;
			player.buffImmune[197] = true;
			player.buffImmune[47] = true;
			player.buffImmune[CatalystMod.Find<ModBuff>("AstralBlight").Type] = true;
			player.GetRagnarokModPlayer().intergelacticHealer = true;
		}
	}

	public override void AddRecipes()
	{
		Mod CatalystMod = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref CatalystMod))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient<StatigelHeadHealer>(1).AddIngredient(CatalystMod.Find<ModItem>("MetanovaBar").Type, 6)
				.AddTile(412)
				.Register();
		}
	}
}
