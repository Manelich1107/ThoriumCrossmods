using CalamityBardHealer.Projectiles;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BloodflareRitualistMask : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 24;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("PureGreen").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 26, 0, 0);
		((ModItem)this).Item.defense = 37;
		((ModItem)this).Item.maxStack = 1;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.4f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.25f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 15f;
		player.statLifeMax2 += 80;
		player.lifeRegen += 10;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 12;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("BloodstoneCore").Type, 11).AddIngredient(calamity.Find<ModItem>("RuinousSoul").Type, 2)
				.AddTile(412)
				.Register();
		}
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		ModKeybind armorKey = ThoriumHotkeySystem.ArmorKey;
		if (Main.myPlayer == ((Entity)player).whoAmI && armorKey.JustPressed && player.ownedProjectileCounts[ModContent.ProjectileType<BloodflareRitual>()] == 0)
		{
			int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Bloodflare Ritualist Mask"), player.MountedCenter, ((Entity)player).velocity, ModContent.ProjectileType<BloodflareRitual>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			PlayerDeathReason damageSource = PlayerDeathReason.ByOther(13, -1);
			if (Utils.NextBool(Main.rand, 2))
			{
				damageSource = PlayerDeathReason.ByOther(player.Male ? 14 : 15, -1);
			}
			HurtInfo val = default(HurtInfo);
			((HurtInfo)(ref val))._002Ector();
			((HurtInfo)(ref val)).Damage = player.statLifeMax2 / 2;
			val.DamageSource = damageSource;
			val.HitDirection = ((Entity)player).direction;
			val.Dodgeable = false;
			player.Hurt(val, false);
			if (player.statLife <= 0)
			{
				player.KillMe(damageSource, 1.0, 0, false);
			}
			player.lifeRegenCount = 0;
			player.lifeRegenTime = 0f;
			int whoAmI = ((Entity)player).whoAmI;
			((HurtInfo)(ref val))._002Ector();
			((HurtInfo)(ref val)).Damage = player.statLifeMax2 / 2;
			val.DamageSource = damageSource;
			val.HitDirection = ((Entity)player).direction;
			val.Dodgeable = false;
			NetMessage.SendPlayerHurt(whoAmI, val, -1);
		}
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.27f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.11f;
		player.crimsonRegen = true;
		player.GetModPlayer<CalamityPlayer>().bloodflareSet = true;
		string assignedKeys = "";
		for (int i = 0; i < armorKey.GetAssignedKeys((InputMode)0).Count; i++)
		{
			assignedKeys = ((i >= armorKey.GetAssignedKeys((InputMode)0).Count - 1) ? (assignedKeys + armorKey.GetAssignedKeys((InputMode)0)[i]) : (assignedKeys + armorKey.GetAssignedKeys((InputMode)0)[i] + ", "));
		}
		player.setBonus = Language.GetText("Mods.CalamityBardHealer.Items.BloodflareRitualistMask.SetBonus").Format(new object[2]
		{
			assignedKeys,
			player.GetModPlayer<ThoriumPlayer>().healBonus
		}).ToString() + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PostMoonLord.BloodflareBodyArmor.CommonSetBonus");
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return true;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("BloodflareBodyArmor").Type)
		{
			return legs.type == calamity.Find<ModItem>("BloodflareCuisses").Type;
		}
		return false;
	}
}
