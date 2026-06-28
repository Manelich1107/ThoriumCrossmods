using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SneezePriestGreaves : ModItem
{
	public static int SneezePriestLegs = -1;

	public override void Load()
	{
		if (Main.netMode != 2)
		{
			EquipLoader.AddEquipTexture(((ModType)this).Mod, $"{((ModItem)this).Texture}_{(EquipType)8}", (EquipType)8, (ModItem)(object)this, (string)null, (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		SneezePriestLegs = ((ModItem)this).Item.legSlot;
		if (Main.netMode != 2)
		{
			Sets.IsABelt[EquipLoader.GetEquipSlot(((ModType)this).Mod, ((ModType)this).Name, (EquipType)8)] = true;
		}
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 4;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.buyPrice(0, 15, 0, 0);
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
		damage += 0.2f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.15f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus++;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("EbonLeggings").Type, 1).AddIngredient(spooky.Find<ModItem>("SnotGlob").Type, 12)
				.AddTile(16)
				.Register();
		}
	}
}
