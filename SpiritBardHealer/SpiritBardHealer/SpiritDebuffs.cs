using Terraria;
using Terraria.ModLoader;

namespace SpiritBardHealer;

public class SpiritDebuffs : ModSystem
{
	public override void PostSetupContent()
	{
		Mod thorium = default(Mod);
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("AcidBurn").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("Afflicted").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("BloodCorrupt").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("CryoCrush").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("DoomDestiny").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("FesteringWounds").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				spirit.Find<ModBuff>("SurgingAnguish").Type
			});
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			Recipe.Create(spirit.Find<ModItem>("SpiritBar").Type, 2).AddIngredient(thorium.Find<ModItem>("ThoriumBar").Type, 2).AddIngredient(spirit.Find<ModItem>("SoulShred").Type, 1)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
			Recipe.Create(spirit.Find<ModItem>("EnchantedLeaf").Type, 1).AddIngredient(thorium.Find<ModItem>("LivingLeaf").Type, 10).AddIngredient(spirit.Find<ModItem>("StarPowder").Type, 1)
				.AddTile(304)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("UnholyShards").Type, 10).AddIngredient(spirit.Find<ModItem>("DreamstrideEssence").Type, 1).Register();
			Recipe.Create(spirit.Find<ModItem>("DreamstrideEssence").Type, 1).AddIngredient(thorium.Find<ModItem>("UnholyShards").Type, 5).AddIngredient(thorium.Find<ModItem>("SpiritDroplet").Type, 2)
				.Register();
			Recipe.Create(spirit.Find<ModItem>("SoulShred").Type, 1).AddIngredient(thorium.Find<ModItem>("SpiritDroplet").Type, 20).AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
			Recipe.Create(spirit.Find<ModItem>("FrigidFragment").Type, 1).AddIngredient(thorium.Find<ModItem>("IcyShard").Type, 1).AddTile((int)((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("IcyShard").Type, 1).AddIngredient(spirit.Find<ModItem>("FrigidFragment").Type, 1).AddTile((int)((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type)
				.Register();
		}
	}

	public override void PostAddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spirit = default(Mod);
		if (!ModLoader.TryGetMod("ThoriumMod", ref thorium) || !ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			return;
		}
		Mod spirit2 = default(Mod);
		for (int i = 0; i < Recipe.numRecipes; i++)
		{
			ModItem modItem = Main.recipe[i].createItem.ModItem;
			if (modItem != null && ((object)modItem).GetType().Namespace.Contains("SpiritMod.Items.Sets.BloodcourtSet"))
			{
				Main.recipe[i].AddIngredient(thorium.Find<ModItem>("UnholyShards").Type, 2);
				continue;
			}
			ModItem modItem2 = Main.recipe[i].createItem.ModItem;
			if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "TerrariumParticleSprinters")
			{
				Main.recipe[i].AddIngredient(ModLoader.TryGetMod("SpiritReforged", ref spirit2) ? spirit2.Find<ModItem>("CraneFeather").Type : spirit.Find<ModItem>("SwiftRune").Type, 1);
				continue;
			}
			ModItem modItem3 = Main.recipe[i].createItem.ModItem;
			if (!(((modItem3 != null) ? ((ModType)modItem3).Mod.Name : null) == "ThoriumMod"))
			{
				continue;
			}
			ModItem modItem4 = Main.recipe[i].createItem.ModItem;
			if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "GraniteHelmet")
			{
				Main.recipe[i].AddIngredient(spirit.Find<ModItem>("GraniteHelm").Type, 1);
				continue;
			}
			ModItem modItem5 = Main.recipe[i].createItem.ModItem;
			if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "GraniteChestGuard")
			{
				Main.recipe[i].AddIngredient(spirit.Find<ModItem>("GraniteChest").Type, 1);
				continue;
			}
			ModItem modItem6 = Main.recipe[i].createItem.ModItem;
			if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "GraniteGreaves")
			{
				Main.recipe[i].AddIngredient(spirit.Find<ModItem>("GraniteLegs").Type, 1);
			}
		}
	}
}
