using CalamityBardHealer.Projectiles;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TarragonChapeau : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 24;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("Turquoise").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 24, 0, 0);
		((ModItem)this).Item.defense = 16;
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
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.1f;
		player.endurance += 0.05f;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("UelibloomBar").Type, 7).AddIngredient(calamity.Find<ModItem>("DivineGeode").Type, 6)
				.AddTile(412)
				.Register();
		}
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && ++player.GetModPlayer<ThorlamityPlayer>().tarragonBeat > 60)
		{
			player.GetModPlayer<ThorlamityPlayer>().tarragonBeat = 0;
			int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Tarragon Chapeau"), player.MountedCenter + Utils.NextVector2Circular(Main.rand, 160f, 160f), ((Entity)player).velocity, ModContent.ProjectileType<TarragonQuarterRest>(), DefenseStat.op_Implicit(player.statDefense * (1f + player.endurance) * 2f), 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Tarragon Chapeau"), ((Entity)Main.projectile[z]).Center + Utils.NextVector2Circular(Main.rand, 160f, 160f), ((Entity)player).velocity, ModContent.ProjectileType<TarragonQuarterRest>(), DefenseStat.op_Implicit(player.statDefense * (1f + player.endurance) * 2f), 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		player.GetModPlayer<CalamityPlayer>().tarraSet = true;
		player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.TarragonChapeau.SetBonus") + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PostMoonLord.TarragonBreastplate.CommonSetBonus");
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawOutlines = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return true;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("TarragonBreastplate").Type)
		{
			return legs.type == calamity.Find<ModItem>("TarragonLeggings").Type;
		}
		return false;
	}
}
