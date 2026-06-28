using CalamityBardHealer.Projectiles;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AuricTeslaValkyrieVisage : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 24;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		((ModItem)this).Item.defense = 45;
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
		damage += 0.5f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.35f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 10f;
		player.manaCost -= 0.45f;
		player.lifeRegen += 15;
		player.manaRegenBonus += 6;
		player.manaRegenDelayBonus += 4f;
		player.statManaMax2 += 100;
		player.statLifeMax2 += 200;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 18;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		player.crimsonRegen = true;
		player.GetModPlayer<CalamityPlayer>().bloodflareSet = true;
		player.GetModPlayer<CalamityPlayer>().tarraSet = true;
		player.GetModPlayer<CalamityPlayer>().silvaSet = true;
		player.GetModPlayer<CalamityPlayer>().auricSet = true;
		player.GetModPlayer<ThorlamityPlayer>().silvaHealer = true;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (++player.GetModPlayer<ThorlamityPlayer>().tarragonHeartbeat > 120)
			{
				player.GetModPlayer<ThorlamityPlayer>().tarragonHeartbeat = 0;
				int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Tarragon Paragon Crown"), player.MountedCenter, ((Entity)player).velocity, ModContent.ProjectileType<TarragonHeartbeat>(), 0, 0f, ((Entity)player).whoAmI, 7f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
			if (ThoriumHotkeySystem.ArmorKey.JustPressed && player.ownedProjectileCounts[ModContent.ProjectileType<BloodflareRitual>()] == 0)
			{
				int z2 = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Bloodflare Ritualist Mask"), player.MountedCenter, ((Entity)player).velocity, ModContent.ProjectileType<BloodflareRitual>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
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
		}
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.4f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 20f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.16f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.16f;
		player.thorns += 3f;
		player.ignoreWater = true;
		player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.AuricTeslaValkyrieVisage.SetBonus");
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<TarragonParagonCrown>(), 1).AddIngredient(ModContent.ItemType<BloodflareRitualistMask>(), 1)
				.AddIngredient(ModContent.ItemType<SilvaGuardianHelmet>(), 1)
				.AddIngredient(calamity.Find<ModItem>("AuricBar").Type, 12)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return false;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("AuricTeslaBodyArmor").Type)
		{
			return legs.type == calamity.Find<ModItem>("AuricTeslaCuisses").Type;
		}
		return false;
	}
}
