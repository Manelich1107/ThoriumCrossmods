using Microsoft.Xna.Framework;
using Spooky.Content.Items.SpookyHell.Armor;
using Spooky.Content.NPCs.Boss.Orroboro;
using SpookyBardHealer.Buffs;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GoreEarVisor : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHead[EquipLoader.GetEquipSlot(((ModType)this).Mod, ((ModType)this).Name, (EquipType)0)] = false;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 12;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.value = Item.buyPrice(0, 4, 0, 0);
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 6;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardBuffDuration += 480;
		player.setBonus = Language.GetTextValue("Mods.SpookyBardHealer.Items.GoreEarVisor.SetBonus");
		if (Main.myPlayer == ((Entity)player).whoAmI && !player.HasBuff(ModContent.BuffType<OrroBoroLeechCooldown>()) && ThoriumHotkeySystem.ArmorKey.JustPressed)
		{
			for (int i = 0; i < 6; i++)
			{
				int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Gore Witch Hat"), player.MountedCenter, Utils.ToRotationVector2(MathHelper.ToRadians(60f) * (float)i) * 8f, ModContent.ProjectileType<OrroBoroLeech>(), DefenseStat.op_Implicit(player.statDefense), 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			SoundEngine.PlaySound(ref OrroHead.SpitSound, (Vector2?)player.MountedCenter, (SoundUpdateCallback)null);
			player.AddBuff(ModContent.BuffType<OrroBoroLeechCooldown>(), 3600, true, false);
		}
		player.GetModPlayer<SpookiumPlayer>().GoreWitchHat = true;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.1f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.2f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.2f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.inspirationRegenBonus += 0.15f;
		player.aggro -= 75;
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
