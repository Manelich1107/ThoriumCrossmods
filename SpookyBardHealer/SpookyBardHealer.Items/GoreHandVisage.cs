using Spooky.Content.Items.SpookyHell.Armor;
using SpookyBardHealer.Buffs;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GoreHandVisage : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHead[EquipLoader.GetEquipSlot(((ModType)this).Mod, ((ModType)this).Name, (EquipType)0)] = false;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 9;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.value = Item.buyPrice(0, 4, 0, 0);
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.techPointsMax += 2;
		player.setBonus = Language.GetTextValue("Mods.SpookyBardHealer.Items.GoreHandVisage.SetBonus");
		int p = ModContent.ProjectileType<HandShield>();
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[p] <= 0 && !player.HasBuff(ModContent.BuffType<HandShieldCooldown>()) && ThoriumHotkeySystem.ArmorKey.JustPressed)
		{
			p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Gore Hand Visage"), player.MountedCenter, player.Directions, p, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		player.GetModPlayer<SpookiumPlayer>().GoreHandVisage = true;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.05f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.05f;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.35f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Throwing);
		damage2 += 0.15f;
		player.aggro += 75;
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("ArteryPiece").Type, 12).AddIngredient(spooky.Find<ModItem>("CreepyChunk").Type, 15)
				.AddTile(134)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<GoreBody>())
		{
			return legs.type == ModContent.ItemType<GoreLegs>();
		}
		return false;
	}
}
