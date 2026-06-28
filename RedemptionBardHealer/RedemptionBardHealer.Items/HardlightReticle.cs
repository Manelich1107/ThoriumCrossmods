using Microsoft.Xna.Framework;
using Redemption;
using Redemption.Buffs.Cooldowns;
using Redemption.Globals.Players;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace RedemptionBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HardlightReticle : ModItem
{
	private bool pressed;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.DrawHead[EquipLoader.GetEquipSlot(((ModType)this).Mod, ((ModType)this).Name, (EquipType)0)] = false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.13f;
		player.ThrownCost33 = true;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.techPointsMax += 2;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Keybind");
		foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys((InputMode)0))
		{
			player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Press") + key + Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Support") + Language.GetTextValue("Mods.RedemptionBardHealer.Items.HardlightReticle.SetBonus");
		}
		if (Redemption.RedeSpecialAbility.JustPressed && !pressed && Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)player).Top - new Vector2(960f * (float)((Entity)player).direction, 360f), Vector2.UnitX * 16f * (float)((Entity)player).direction, ModContent.ProjectileType<HardlightBomberDrone>(), DefenseStat.op_Implicit(player.statDefense), 10f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			pressed = true;
		}
		if (!player.HasBuff(ModContent.BuffType<HardlightCooldown>()))
		{
			pressed = false;
		}
		player.GetModPlayer<BuffPlayer>().hardlightBonus = 7;
		player.GetModPlayer<BuffPlayer>().MetalSet = true;
	}

	public override void AddRecipes()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(mor.Find<ModItem>("CyberPlating").Type, 8).AddTile(134)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod mor = default(Mod);
		if (!ModLoader.TryGetMod("Redemption", ref mor))
		{
			return false;
		}
		if (head.type == ((ModItem)this).Type && body.type == mor.Find<ModItem>("HardlightPlate").Type)
		{
			return legs.type == mor.Find<ModItem>("HardlightBoots").Type;
		}
		return false;
	}
}
