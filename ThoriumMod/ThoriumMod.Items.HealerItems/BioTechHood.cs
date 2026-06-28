using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "LifeWeaverHood" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BioTechHood : ThoriumItem
{
	public static readonly int DamageLoss = 15;

	public static readonly int Damage = 10;

	public static readonly int ManaCost = 12;

	public static readonly int MaxMana = 20;

	public static readonly int BonusHealing = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { DamageLoss, Damage, ManaCost, MaxMana, BonusHealing });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 10;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)DamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += (float)(DamageLoss + Damage) / 100f;
		player.statManaMax2 += MaxMana;
		player.manaRegenBonus += 3;
		player.manaRegenDelayBonus += 2f;
		player.manaCost -= (float)ManaCost / 100f;
		thoriumPlayer.healBonus += BonusHealing;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<BioTechGarment>())
		{
			return legs.type == ModContent.ItemType<BioTechLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().bioTechSet = true;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int type = ModContent.ProjectileType<BiotechProbe>();
			if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] < 1)
			{
				Projectile.NewProjectile(((Entity)player).GetSource_FromThis("bioTechSet"), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 8);
		obj.AddIngredient(ModContent.ItemType<LifePoweredEnergyCell>(), 1);
		obj.AddTile(134);
		obj.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/BioTechHood_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
