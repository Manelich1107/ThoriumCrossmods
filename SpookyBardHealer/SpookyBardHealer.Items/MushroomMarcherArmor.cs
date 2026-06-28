using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MushroomMarcherArmor : ModItem
{
	public static int MushroomMarcherLegs = -1;

	public override void Load()
	{
		if (Main.netMode != 2)
		{
			EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)8}", (EquipType)8, (ModItem)(object)this, (string)null, (EquipTexture)null);
			EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)2}", (EquipType)2, (ModItem)(object)this, (string)null, (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		if (Main.netMode != 2)
		{
			MushroomMarcherLegs = EquipLoader.GetEquipSlot(((ModType)this).Mod, ((ModType)this).Name, (EquipType)8);
			Sets.IsABelt[MushroomMarcherLegs] = true;
		}
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 4;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.buyPrice(0, 1, 0, 0);
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.05f;
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("SpookyGlowshroom").Type, 30).AddTile(18)
				.Register();
		}
	}
}
