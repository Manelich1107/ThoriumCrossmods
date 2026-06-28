using Microsoft.Xna.Framework;
using Redemption;
using Redemption.Buffs.Cooldowns;
using Redemption.Globals.Players;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace RedemptionBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HardlightVisage : ModItem
{
	private int beatDropTimer;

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
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.13f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.7f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardResourceMax2 += 4;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardBuffDuration += 120;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Keybind");
		foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys((InputMode)0))
		{
			player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Press") + key + Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Hardlight.Support") + Language.GetTextValue("Mods.RedemptionBardHealer.Items.HardlightVisage.SetBonus");
		}
		if (Redemption.RedeSpecialAbility.JustPressed && beatDropTimer == 0)
		{
			beatDropTimer++;
			SoundEngine.PlaySound(ref ThoriumSounds.BoomBox_Sound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		}
		else if (beatDropTimer > 0)
		{
			beatDropTimer++;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && beatDropTimer == 30)
		{
			int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), player.MountedCenter, ((Entity)player).velocity, ModContent.ProjectileType<HardlightBeatDrop>(), DefenseStat.op_Implicit(player.statDefense * 2f), 0f, ((Entity)player).whoAmI, (float)(player.GetModPlayer<ThoriumPlayer>().bardRangeBoost + 125) * 0.1f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			modPlayer.bardBuffDuration += 600;
			for (byte b = 0; b < 6; b++)
			{
				((BardItem)ModContent.GetInstance<TerrariumAutoharp>()).NetApplyEmpowerments(player, BitsByte.op_Implicit(b));
			}
			ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer2.bardBuffDuration -= 600;
		}
		if (!player.HasBuff(ModContent.BuffType<HardlightCooldown>()))
		{
			beatDropTimer = 0;
		}
		player.GetModPlayer<BuffPlayer>().hardlightBonus = 8;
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
