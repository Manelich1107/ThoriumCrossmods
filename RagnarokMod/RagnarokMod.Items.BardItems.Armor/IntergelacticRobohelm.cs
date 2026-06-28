using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IntergelacticRobohelm : BardItem
{
	public override void SetBardDefaults()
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
		((ModItem)this).Item.defense = 24;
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
		player.endurance += 0.12f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.2f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 20f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.2f;
		thoriumPlayer.inspirationRegenBonus += 0.15f;
		thoriumPlayer.bardResourceMax2 += 6;
		thoriumPlayer.bardResourceDropBoost += 0.15f;
		thoriumPlayer.bardBuffDuration += 180;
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
		item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		if (item.ModItem != null)
		{
			ModItem modItem = item.ModItem;
			if (modItem != null && player.GetRagnarokModPlayer().asteroidexhaustioncounter == 0)
			{
				modItem.UpdateArmorSet(player);
				player.setBonus = player.setBonus.Replace(" four ", " two ");
				player.setBonus += "\nHitting an enemy with an asteroid has an 5% chance to apply a random empowerment on level 1 to 3\nPressing the 'Armor Ability' key will exhaust the asteroids to replenish 100 inspiration and apply all resource empowerments on level 4";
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
			player.GetRagnarokModPlayer().intergelacticBard = true;
		}
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		empPool.Clear();
		if (player.GetRagnarokModPlayer().asteroidexhaustioncounter > 0)
		{
			empPool.Add<ResourceRegen>((byte)4);
			empPool.Add<ResourceMaximum>((byte)4);
			empPool.Add<EmpowermentProlongation>((byte)4);
			empPool.Add<ResourceGrabRange>((byte)4);
			empPool.Add<ResourceConsumptionChance>((byte)4);
			return;
		}
		switch (player.GetRagnarokModPlayer().intergelacticBardcurrentemp)
		{
		case 1:
			empPool.Add<AttackSpeed>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 2:
			empPool.Add<CriticalStrikeChance>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 3:
			empPool.Add<Damage>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 4:
			empPool.Add<FlatDamage>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 5:
			empPool.Add<AquaticAbility>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 6:
			empPool.Add<FlightTime>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 7:
			empPool.Add<JumpHeight>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 8:
			empPool.Add<MovementSpeed>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 9:
			empPool.Add<DamageReduction>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 10:
			empPool.Add<Defense>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 11:
			empPool.Add<InvincibilityFrames>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 12:
			empPool.Add<LifeRegeneration>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 13:
			empPool.Add<ResourceMaximum>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 14:
			empPool.Add<ResourceConsumptionChance>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 15:
			empPool.Add<ResourceGrabRange>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 16:
			empPool.Add<ResourceRegen>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		case 17:
			empPool.Add<EmpowermentProlongation>((byte)player.GetRagnarokModPlayer().intergelacticBardcurrentemplevel);
			break;
		}
	}

	public override void AddRecipes()
	{
		Mod CatalystMod = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref CatalystMod))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient<StatigelHeadBard>(1).AddIngredient(CatalystMod.Find<ModItem>("MetanovaBar").Type, 6)
				.AddTile(412)
				.Register();
		}
	}
}
