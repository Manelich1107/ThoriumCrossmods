using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CyberPunkHeadset : BardItem
{
	public static readonly int Damage = 5;

	public static readonly int CritChance = 4;

	public static readonly int InspirationRegeneration = 10;

	public static readonly int SetEmpowermentLevel = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, CritChance, InspirationRegeneration });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 11;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += (float)Damage / 100f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += CritChance;
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<CyberPunkSuit>())
		{
			return legs.type == ModContent.ItemType<CyberPunkLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = SetBonusText.Format(new object[1] { MiscHelper.TenToRoman(SetEmpowermentLevel) });
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.setCyberPunk = true;
		ApplyEmpowerments(player);
		Player affectedPlayer = player;
		if (Main.netMode == 1)
		{
			affectedPlayer = Main.LocalPlayer;
		}
		ThoriumPlayer affectedBard = affectedPlayer.GetThoriumPlayer();
		switch (thoriumPlayer.GetCyberPunkValue())
		{
		case 0:
			Lighting.AddLight(((Entity)player).Center, 0.45f, 0.1f, 0.1f);
			SetFade(affectedBard.GetEmpTimer<FlatDamage>());
			SetFade(affectedBard.GetEmpTimer<Damage>());
			break;
		case 1:
			Lighting.AddLight(((Entity)player).Center, 0.15f, 0.45f, 0.15f);
			SetFade(affectedBard.GetEmpTimer<MovementSpeed>());
			SetFade(affectedBard.GetEmpTimer<FlightTime>());
			break;
		case 2:
			Lighting.AddLight(((Entity)player).Center, 0.35f, 0.1f, 0.45f);
			SetFade(affectedBard.GetEmpTimer<ResourceMaximum>());
			SetFade(affectedBard.GetEmpTimer<ResourceRegen>());
			break;
		case 3:
			Lighting.AddLight(((Entity)player).Center, 0.2f, 0.35f, 0.65f);
			SetFade(affectedBard.GetEmpTimer<Defense>());
			SetFade(affectedBard.GetEmpTimer<DamageReduction>());
			break;
		}
	}

	private static void SetFade(EmpowermentTimer timer)
	{
		if (timer.level >= SetEmpowermentLevel)
		{
			timer.fade = false;
		}
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		byte empowermentLevel = Convert.ToByte(SetEmpowermentLevel);
		switch (player.GetThoriumPlayer().GetCyberPunkValue())
		{
		case 0:
			empPool.Add<Damage>(empowermentLevel);
			empPool.Add<FlatDamage>(empowermentLevel);
			break;
		case 1:
			empPool.Add<FlightTime>(empowermentLevel);
			empPool.Add<MovementSpeed>(empowermentLevel);
			break;
		case 2:
			empPool.Add<ResourceMaximum>(empowermentLevel);
			empPool.Add<ResourceRegen>(empowermentLevel);
			break;
		case 3:
			empPool.Add<Defense>(empowermentLevel);
			empPool.Add<DamageReduction>(empowermentLevel);
			break;
		}
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		duration = 60;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<StrangePlating>(), 3);
		obj.AddIngredient(1225, 6);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/CyberPunkHeadset_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
