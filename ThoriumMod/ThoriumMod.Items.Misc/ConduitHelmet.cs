using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ConduitHelmet : ModItem
{
	public static readonly int Damage = 12;

	public static readonly int DamageReduction = 5;

	public static readonly int CritChance = 10;

	public static readonly int SetBubbleMax = 5;

	private Asset<Texture2D> orbitTexture;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, DamageReduction, CritChance });

	public static LocalizedText SetBonusText { get; private set; }

	public Asset<Texture2D> OrbitTexture => orbitTexture ?? (orbitTexture = ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 90, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 12;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.martianDamage += (float)Damage / 100f;
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		player.GetCritChance(DamageClass.Generic) += CritChance;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<ConduitSuit>())
		{
			return legs.type == ModContent.ItemType<ConduitLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = SetBonusText.Format(new object[1] { SetBubbleMax });
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.conduitSet = true;
		thoriumPlayer.orbital = true;
		thoriumPlayer.orbitalRotation1 = Utils.RotatedBy(thoriumPlayer.orbitalRotation1, -0.10000000149011612, default(Vector2));
		Lighting.AddLight(((Entity)player).Center, 0.2f, 0.35f, 0.7f);
		if (((Entity)player).velocity.X != 0f && thoriumPlayer.circuitStage <= SetBubbleMax)
		{
			thoriumPlayer.circuitCharge++;
			int dust1 = Dust.NewDust(((Entity)player).position - ((Entity)player).velocity * 0.5f, ((Entity)player).width, ((Entity)player).height, 185, 0f, 0f, 100, default(Color), 1f);
			Main.dust[dust1].noGravity = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2860, 30);
		obj.AddTile(134);
		obj.Register();
	}
}
