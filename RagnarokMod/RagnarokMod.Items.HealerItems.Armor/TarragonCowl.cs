using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.HealerItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TarragonCowl : ThoriumItem
{
	private readonly Mod calamity = ModLoader.GetMod("CalamityMod");

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.defense = 12;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		ModItem tarragonb = default(ModItem);
		calamity.TryFind<ModItem>("TarragonBreastplate", ref tarragonb);
		ModItem tarragonl = default(ModItem);
		calamity.TryFind<ModItem>("TarragonLeggings", ref tarragonl);
		return body.type == tarragonb.Type && legs.type == tarragonl.Type;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus");
		CalamityPlayer calamityPlayer = CalamityUtils.Calamity(player);
		calamityPlayer.tarraSet = true;
		player.GetRagnarokModPlayer().tarraHealer = true;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int type = ModContent.ProjectileType<GuardianHealer>();
			if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] < 1)
			{
				Projectile.NewProjectile(((Entity)player).GetSource_FromThis("tarraHealer"), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		player.endurance += 0.05f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= 0.6f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += 1f;
		thoriumPlayer.healBonus += 7;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 15f;
		player.statManaMax2 += 60;
		player.manaCost *= 0.8f;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<UelibloomBar>(), 7);
		recipe.AddIngredient(ModContent.ItemType<DivineGeode>(), 6);
		recipe.AddTile(412);
		recipe.Register();
	}
}
