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
public class HardlightMask : ModItem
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
		((Entity)((ModItem)this).Item).height = 20;
		Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 21;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= 0.33f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += 0.46f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 10f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 6;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Keybind");
		foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys((InputMode)0))
		{
			player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Press") + key + Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Support") + Language.GetTextValue("Mods.RedemptionBardHealer.Items.HardlightMask.SetBonus");
		}
		if (Redemption.RedeSpecialAbility.JustPressed && !pressed && Main.myPlayer == ((Entity)player).whoAmI)
		{
			int who = Main.myPlayer;
			if (Main.netMode > 0)
			{
				int lowestLife = int.MaxValue;
				for (int i = 0; i < 255; i++)
				{
					if (((Entity)Main.player[i]).active && !Main.player[i].dead && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].statLife < lowestLife && Main.player[i].team == player.team)
					{
						who = i;
						lowestLife = Main.player[i].statLife;
					}
				}
			}
			int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)player).Top - Vector2.UnitY * 640f, Vector2.UnitY, ModContent.ProjectileType<HardlightHealingDrone>(), 0, 0f, ((Entity)player).whoAmI, (float)who, (float)player.GetModPlayer<ThoriumPlayer>().healBonus, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			pressed = true;
		}
		if (!player.HasBuff(ModContent.BuffType<HardlightCooldown>()))
		{
			pressed = false;
		}
		player.GetModPlayer<BuffPlayer>().hardlightBonus = 6;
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
