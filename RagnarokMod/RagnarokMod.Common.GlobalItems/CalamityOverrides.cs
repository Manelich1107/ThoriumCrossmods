using CalamityMod;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Accessories.Wings;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Melee;
using RagnarokMod.Items;
using RagnarokMod.Items.BardItems.CalamityOverrides;
using RagnarokMod.Items.Materials;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Utilities;

namespace RagnarokMod.Common.GlobalItems;

public class CalamityOverrides : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation)
	{
		ModItem modItem = item.ModItem;
		if (modItem is FaceMelter || modItem is AnahitasArpeggio || modItem is BelchingSaxophone || modItem is DragonRage || modItem is FragmentsOfAnotherWorld)
		{
			return true;
		}
		return false;
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		if (item.type == ModContent.ItemType<FragmentsOfAnotherWorld>())
		{
			ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
			thoriumPlayer.bardResourceMax2 += 2;
			thoriumPlayer.healBonus += 2;
		}
	}

	public override void HoldItem(Item item, Player player)
	{
		if (item.type == ModContent.ItemType<DragonRage>())
		{
			ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
			if ((object)player.HighestClass() == ThoriumDamageBase<HealerDamage>.Instance)
			{
				item.damage = 565;
				item.DamageType = (DamageClass)(object)ModContent.GetInstance<HealerDamage>();
			}
			else
			{
				item.damage = 1075;
				item.DamageType = (DamageClass)(object)ModContent.GetInstance<TrueMeleeDamageClass>();
			}
		}
	}

	public override void AddRecipes()
	{
		((ModItem)ModContent.GetInstance<FaceMelter>()).CreateRecipe(1).AddIngredient<FaceMelterOverride>(1).AddCondition(Condition.InGraveyard)
			.AddTile(16)
			.Register();
		((ModItem)ModContent.GetInstance<FaceMelterOverride>()).CreateRecipe(1).AddIngredient<FaceMelter>(1).AddCondition(Condition.InGraveyard)
			.AddTile(16)
			.Register();
		((ModItem)ModContent.GetInstance<AnahitasArpeggio>()).CreateRecipe(1).AddIngredient<AnahitasArpeggioOverride>(1).AddCondition(Condition.InGraveyard)
			.AddTile(16)
			.Register();
		((ModItem)ModContent.GetInstance<AnahitasArpeggioOverride>()).CreateRecipe(1).AddIngredient<AnahitasArpeggio>(1).AddCondition(Condition.InGraveyard)
			.AddTile(16)
			.Register();
		((ModItem)ModContent.GetInstance<BelchingSaxophone>()).CreateRecipe(1).AddIngredient<BelchingSaxophoneOverride>(1).AddCondition(Condition.InGraveyard)
			.AddTile(16)
			.Register();
		((ModItem)ModContent.GetInstance<BelchingSaxophoneOverride>()).CreateRecipe(1).AddIngredient<BelchingSaxophone>(1).AddCondition(Condition.InGraveyard)
			.AddTile(16)
			.Register();
		GetRecipe finder = new GetRecipe();
		finder.LookFor(ModContent.ItemType<TerrariumParticleSprinters>(), 1);
		foreach (Recipe item in finder.Search())
		{
			RecipeHelper helper = new RecipeHelper(item);
			helper.Remove(5000);
		}
		finder.LookFor(ModContent.ItemType<MoonWalkers>(), 1);
		foreach (Recipe item2 in finder.Search())
		{
			RecipeHelper helper2 = new RecipeHelper(item2);
			helper2.Add(ModContent.ItemType<TerrariumParticleSprinters>(), 1);
		}
		finder.LookFor(ModContent.ItemType<TerraKnife>(), 1);
		foreach (Recipe item3 in finder.Search())
		{
			RecipeHelper helper3 = new RecipeHelper(item3);
			helper3.Add(ModContent.ItemType<LivingShard>(), 12);
		}
		finder.LookFor(ModContent.ItemType<TerraScythe>(), 1);
		foreach (Recipe item4 in finder.Search())
		{
			RecipeHelper helper4 = new RecipeHelper(item4);
			helper4.Add(ModContent.ItemType<LivingShard>(), 12);
		}
		finder.LookFor(ModContent.ItemType<FragmentsOfAnotherWorld>(), 1);
		foreach (Recipe item5 in finder.Search())
		{
			RecipeHelper helper5 = new RecipeHelper(item5);
			helper5.Add(ModContent.ItemType<EldritchShellFragment>(), 1);
		}
		finder.LookFor(259, 1);
		foreach (Recipe item6 in finder.Search())
		{
			RecipeHelper helper6 = new RecipeHelper(item6);
			helper6.Disable();
		}
		SimpleRecipeHandler handler = new SimpleRecipeHandler();
		handler.SimpleRecipe(259, 68, 2, 18);
		handler.SimpleRecipe(259, 1330, 2, 18);
		handler.SimpleRecipe(ModContent.ItemType<AquaPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<ArcanePotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<ArtilleryPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<AssassinPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<BloodPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<BouncingFlamePotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<ConflagrationPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<CreativityPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<EarwormPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<FrenzyPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<GlowingPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<HolyPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<HydrationPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<InspirationReachPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<KineticPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
		handler.SimpleRecipe(ModContent.ItemType<WarmongerPotion>(), 126, 1, ModContent.ItemType<BloodOrb>(), 10, 355);
	}
}
