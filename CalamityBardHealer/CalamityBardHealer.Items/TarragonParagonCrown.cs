using CalamityBardHealer.Projectiles;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TarragonParagonCrown : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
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
		((ModItem)this).Item.defense = 26;
		((ModItem)this).Item.maxStack = 1;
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
		damage += 0.4f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.3f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 5f;
		player.statLifeMax2 += 20;
		player.lifeRegen += 5;
		player.endurance += 0.05f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 8;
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
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && ++player.GetModPlayer<ThorlamityPlayer>().tarragonHeartbeat > 240)
		{
			player.GetModPlayer<ThorlamityPlayer>().tarragonHeartbeat = 0;
			int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Tarragon Paragon Crown"), player.MountedCenter, ((Entity)player).velocity, ModContent.ProjectileType<TarragonHeartbeat>(), 0, 0f, ((Entity)player).whoAmI, 7f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.3f;
		player.GetModPlayer<CalamityPlayer>().tarraSet = true;
		player.setBonus = Language.GetText("Mods.CalamityBardHealer.Items.TarragonParagonCrown.SetBonus").Format(new object[1] { ModLoader.GetMod("ThoriumMod").Call(new object[2] { "GetHealerHealBonus", player }) }).ToString() + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PostMoonLord.TarragonBreastplate.CommonSetBonus");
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
