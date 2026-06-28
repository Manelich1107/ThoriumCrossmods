using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Dread;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DreadSkull : ModItem
{
	public static readonly int CritChance = 10;

	public static readonly int AttackSpeed = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { CritChance, AttackSpeed });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 16, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 18;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<DreadChestPlate>())
		{
			return legs.type == ModContent.ItemType<DreadGreaves>();
		}
		return false;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetCritChance(DamageClass.Melee) += CritChance;
		player.GetAttackSpeed(DamageClass.Melee) += (float)AttackSpeed / 100f;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ((object)SetBonusText).ToString();
		player.maxRunSpeed += 3f;
		player.runAcceleration += 0.08f;
		if (((Entity)player).velocity.X > 0f || ((Entity)player).velocity.X < 0f)
		{
			ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
			damage += 0.35f;
			player.GetCritChance(DamageClass.Melee) += 26f;
			for (int k = 0; k < 2; k++)
			{
				int dust1 = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y) - ((Entity)player).velocity * 0.5f, ((Entity)player).width, ((Entity)player).height, 65, 0f, 0f, 0, default(Color), 1.75f);
				int dust2 = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y) - ((Entity)player).velocity * 0.5f, ((Entity)player).width, ((Entity)player).height, 75, 0f, 0f, 0, default(Color), 1f);
				Main.dust[dust1].noGravity = true;
				Main.dust[dust2].noGravity = true;
				Main.dust[dust1].noLight = true;
				Main.dust[dust2].noLight = true;
			}
		}
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DreadSoul>(), 8);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
