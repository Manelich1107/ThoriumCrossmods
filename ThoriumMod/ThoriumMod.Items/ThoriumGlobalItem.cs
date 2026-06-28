using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Buffs.Thrower;
using ThoriumMod.Core.Handlers.GrabBagNoLuckHandler;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Items.BossViscount;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.DD;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.RangedItems;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Items.Vanity;
using ThoriumMod.NPCs;
using ThoriumMod.Prefixes;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

public class ThoriumGlobalItem : GlobalItem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_CanFillEmptyAmmoSlot _003C0_003E__Item_CanFillEmptyAmmoSlot;

		public static hook_QuickMana _003C1_003E__On_Player_QuickMana;

		public static hook_QuickHeal _003C2_003E__On_Player_QuickHeal;

		public static hook_ApplyLifeAndOrMana _003C3_003E__On_Player_ApplyLifeAndOrMana;
	}

	/// <summary>
	/// Contains only Thorium jackhammers, matching logic used for vanilla sets IsDrill/IsChainsaw
	/// </summary>
	internal static HashSet<int> IsJackhammer;

	public static readonly int WizardSetCritChance = 10;

	public static readonly int MagicSetMana = 60;

	private static bool RunningQuickHeal = false;

	private static bool RunningQuickMana = false;

	public const string Set_AquamarineWizard = "ThoriumMod:AquamarineWizard";

	public const string Set_OpalWizard = "ThoriumMod:OpalWizard";

	public const string Set_AquamarineMagic = "ThoriumMod:AquamarineMagic";

	public const string Set_OpalMagic = "ThoriumMod:OpalMagic";

	public static LocalizedText InvalidMeleeItemForSheathText { get; private set; }

	public static LocalizedText SummoningPotionArtilleryPotionStackingText { get; private set; }

	public override void HoldItem(Item item, Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (item.type != ModContent.ItemType<GuanoGunner>())
		{
			thoriumPlayer.guanoGunner = 1f;
		}
		if (item.type != ModContent.ItemType<GreedfulGurdy>())
		{
			thoriumPlayer.itemGreedfulGurdy = false;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && item.type != ModContent.ItemType<ChargedSplasher>())
		{
			int type = ModContent.ProjectileType<ChargedSplasherPro>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type)
				{
					projectile.Kill();
				}
			}
		}
		if (thoriumPlayer.accTideStone)
		{
			if (item.mana > 0 && item.damage > 0)
			{
				if (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) || item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance))
				{
					thoriumPlayer.accTideStone2 = false;
				}
				else if (item.CountsAsClass(DamageClass.Magic))
				{
					thoriumPlayer.accTideStone2 = true;
				}
			}
			else
			{
				thoriumPlayer.accTideStone2 = false;
			}
		}
		else
		{
			thoriumPlayer.accTideStone2 = false;
		}
	}

	public override float UseSpeedMultiplier(Item item, Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float mult = 1f;
		if (item.axe > 0)
		{
			mult *= 1f + thoriumPlayer.axeSpeed;
		}
		else if (item.hammer > 0)
		{
			mult *= 1f + thoriumPlayer.hammerSpeed;
		}
		else if (item.pick > 0)
		{
			mult *= 1f + thoriumPlayer.pickSpeed;
		}
		return Math.Max(mult, float.Epsilon);
	}

	public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance))
		{
			if (Main.HoverItem != item && thoriumPlayer.clericSetCrosses > 0)
			{
				mult = 0f;
			}
		}
		else
		{
			item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		}
		thoriumPlayer.noManaConsume = false;
		if (((Entity)player).whoAmI == Main.myPlayer && Main.HoverItem != item && thoriumPlayer.manaConsume > 0f && (thoriumPlayer.manaConsume >= 1f || Utils.NextFloat(Main.rand) < thoriumPlayer.manaConsume))
		{
			float itemReduce = player.manaCost;
			float itemMult = 1f;
			if (item.ModItem != null)
			{
				item.ModItem.ModifyManaCost(player, ref itemReduce, ref itemMult);
			}
			if ((float)item.mana * itemReduce * itemMult <= (float)player.statMana && player.statMana != 0)
			{
				mult = 0f;
				thoriumPlayer.noManaConsume = true;
			}
		}
	}

	public override void OnConsumeMana(Item item, Player player, int manaConsumed)
	{
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance))
		{
			if (thoriumPlayer.clericSetCrosses > 0)
			{
				thoriumPlayer.clericSetCrosses--;
				for (int k = 0; k < 15; k++)
				{
					Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 64, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 100, default(Color), 1.75f);
					obj.noGravity = true;
					obj.noLight = true;
				}
			}
		}
		else if (!item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) && item.CountsAsClass(DamageClass.Magic) && item.damage > 0 && manaConsumed > 0)
		{
			if (thoriumPlayer.accMurkyCatalyst)
			{
				thoriumPlayer.magicCast++;
				if (thoriumPlayer.magicCast >= MurkyCatalyst.CastsRequired)
				{
					player.statMana += manaConsumed;
					player.HealMana(manaConsumed);
					SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					thoriumPlayer.magicCast = 0;
					Vector2 offset = default(Vector2);
					for (int i = 0; i < 10; i++)
					{
						((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-35, 36), (float)Main.rand.Next(-35, 36));
						Dust obj2 = Dust.NewDustDirect(((Entity)player).position + offset, ((Entity)player).width, ((Entity)player).height, 90, 0f, 0f, 0, default(Color), 1.25f);
						obj2.noGravity = true;
						obj2.velocity = -offset * 0.05f;
					}
				}
			}
			else if (thoriumPlayer.smotheringBand)
			{
				thoriumPlayer.magicCast++;
				if (thoriumPlayer.magicCast >= SmotheringBand.CastsRequired)
				{
					player.statMana += manaConsumed;
					SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					thoriumPlayer.magicCast = 0;
					Vector2 offset2 = default(Vector2);
					for (int j = 0; j < 5; j++)
					{
						((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-35, 36), (float)Main.rand.Next(-35, 36));
						Dust obj3 = Dust.NewDustDirect(((Entity)player).position + offset2, ((Entity)player).width, ((Entity)player).height, 90, 0f, 0f, 0, default(Color), 1f);
						obj3.noGravity = true;
						obj3.velocity = -offset2 * 0.05f;
					}
				}
			}
			if (thoriumPlayer.nagaManaEffect && !player.HasBuff(ModContent.BuffType<Aquamancer>()))
			{
				thoriumPlayer.manaSpent += manaConsumed;
				if (thoriumPlayer.manaSpent >= NagaSkinMask.SetRequiredMana)
				{
					player.AddBuff(ModContent.BuffType<Aquamancer>(), 120, true, false);
					SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					thoriumPlayer.manaSpent = 0;
					for (int l = 0; l < 20; l++)
					{
						Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 176, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 2f).noGravity = true;
					}
				}
			}
			if (thoriumPlayer.setWhiteKnight)
			{
				thoriumPlayer.setWhiteKnightTimer = 300;
				if (thoriumPlayer.setWhiteKnightValue < player.statManaMax2 * 2)
				{
					thoriumPlayer.setWhiteKnightValue += (int)Math.Round((float)manaConsumed * ((float)WhiteKnightMask.SetManaPercentageStored / 100f));
					if (thoriumPlayer.setWhiteKnightValue >= player.statManaMax2 * 2)
					{
						thoriumPlayer.setWhiteKnightValue = player.statManaMax2 * 2;
					}
				}
			}
		}
		if (thoriumPlayer.noManaConsume)
		{
			CombatText.NewText(((Entity)player).Hitbox, new Color(225, 200, 255), ((object)ThoriumPlayer.FreebieText).ToString(), false, true);
			player.netMana = true;
			thoriumPlayer.noManaConsume = false;
		}
	}

	public override bool CanUseItem(Item item, Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.accManaInjectionKit && IsManaPotion(item) && player.statMana < GetManaInjectionKitManaPotionCost(item))
		{
			return false;
		}
		if (thoriumPlayer.transformation)
		{
			if (item.healLife > 0 || item.healMana > 0)
			{
				return true;
			}
			Color[] drink = Sets.DrinkParticleColors[item.type];
			Color[] food = Sets.FoodParticleColors[item.type];
			if (item.buffTime > 0 && item.buffType > 0 && ((drink != null && drink.Length != 0) || (food != null && food.Length != 0)) && !Main.lightPet[item.buffType] && !Main.vanityPet[item.buffType])
			{
				return true;
			}
			if (item.shoot > 0 && Main.projHook[item.shoot])
			{
				return true;
			}
			if (item.ModItem is ThoriumItem thoriumItem)
			{
				return thoriumItem.isTransformation;
			}
			return false;
		}
		return ((GlobalItem)this).CanUseItem(item, player);
	}

	public override void UseAnimation(Item item, Player player)
	{
		if (item.damage > 0 && player.HasAmmo(item) && (item.mana <= 0 || player.statMana >= item.mana) && !Sets.gunProj[item.type])
		{
			IEntitySource source = player.GetSource_ItemUse(item, (string)null);
			HandleIllumiteSetBonus(item, player, source, player.GetWeaponDamage(item, false), player.GetWeaponKnockback(item, item.knockBack), item.shootSpeed);
		}
	}

	public void HandleIllumiteSetBonus(Item item, Player player, IEntitySource source, int damage, float knockback, float speed)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!thoriumPlayer.setIllumite)
		{
			return;
		}
		if (ThoriumCacheHandler.RocketAmmoIDCache.Contains(item.useAmmo))
		{
			thoriumPlayer.rocketsFired++;
			if (thoriumPlayer.rocketsFired >= 3)
			{
				Vector2 velocity = Utils.SafeNormalize(Main.MouseWorld - ((Entity)player).Center, Vector2.UnitY) * ((speed > 0f) ? speed : 10f) * 2f;
				Projectile.NewProjectile(source, ((Entity)player).Center, velocity, ModContent.ProjectileType<IllumiteMissile>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				thoriumPlayer.rocketsFired = 0;
			}
		}
		if (Sets.IsBullet[item.useAmmo])
		{
			thoriumPlayer.bulletsFired++;
			if (thoriumPlayer.bulletsFired >= 5)
			{
				Vector2 velocity2 = Utils.SafeNormalize(Main.MouseWorld - ((Entity)player).Center, Vector2.UnitY) * ((speed > 0f) ? speed : 10f) * 1.5f;
				int type = ModContent.ProjectileType<IllumiteBullet>();
				Projectile.NewProjectile(source, ((Entity)player).Center, velocity2, type, damage, knockback, ((Entity)player).whoAmI, 0f, 1f, 0f);
				Projectile.NewProjectile(source, ((Entity)player).Center, velocity2, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				thoriumPlayer.bulletsFired = 0;
			}
		}
		if (Sets.IsArrow[item.useAmmo])
		{
			thoriumPlayer.arrowsFired++;
			if (thoriumPlayer.arrowsFired >= 4)
			{
				int illumiteShot = ModContent.ProjectileType<IllumiteShot>();
				Vector2 velocity3 = Vector2.Normalize(Main.MouseWorld - ((Entity)player).Center) * ((speed > 0f) ? speed : 10f) * 1.5f;
				float spread = 0.25f;
				float baseSpeed = (float)Math.Sqrt(velocity3.X * velocity3.X + velocity3.Y * velocity3.Y);
				double num = Math.Atan2(velocity3.X, velocity3.Y);
				double randomAngle = num + (double)(0.25f * spread);
				double randomAngle2 = num;
				double randomAngle3 = num - (double)(0.25f * spread);
				float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), illumiteShot, damage, knockback, ((Entity)player).whoAmI, 0f, 1f, 0f);
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), illumiteShot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle2), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle2), illumiteShot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				thoriumPlayer.arrowsFired = 0;
			}
		}
	}

	/// <summary>
	/// Returns true if the original projectile should be replaced
	/// </summary>
	public bool HandleNuclearOption(Item item, Player player, Vector2 position, Vector2 direction, IEntitySource source, int damage, float knockback)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI || !ThoriumCacheHandler.RocketAmmoIDCache.Contains(item.useAmmo))
		{
			return false;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.accNuclearOption)
		{
			thoriumPlayer.accNuclearOptionFired++;
			if (thoriumPlayer.accNuclearOptionFired >= 5)
			{
				Projectile.NewProjectile(source, position, direction * 1.5f, ModContent.ProjectileType<TheNuclearOptionPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				thoriumPlayer.accNuclearOptionFired = 0;
				return true;
			}
		}
		return false;
	}

	public override bool? UseItem(Item item, Player player)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int x = Player.tileTargetX;
			int y = Player.tileTargetY;
			Tile tile = ((Tilemap)(ref Main.tile))[x, y];
			if ((item.type == 213 || item.type == 5295) && ((Tile)(ref tile)).HasTile && ((Entity)player).DistanceSQ(Main.MouseWorld) < 10000f)
			{
				int type = ModContent.TileType<global::ThoriumMod.Tiles.MarineKelp>();
				int type2 = ModContent.TileType<MarineKelp2>();
				if ((((Tile)(ref tile)).TileType == type || ((Tile)(ref tile)).TileType == type2) && ((Tile)(ref tile)).TileFrameX / global::ThoriumMod.Tiles.MarineKelp.GrowthSize > 0)
				{
					WorldGen.KillTile(x, y, false, false, false);
					Tile val = ((Tilemap)(ref Main.tile))[x, y];
					if (!((Tile)(ref val)).HasTile && Main.netMode == 1)
					{
						NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)x, (float)y, 0f, 0, 0, 0);
					}
				}
			}
			if (IsHealingPotion(item))
			{
				HealingPotionEffects(item, player.statLife, player.statMana, player);
				return true;
			}
			if (IsManaPotion(item))
			{
				ManaPotionEffects(item, player.statLife, player.statMana, player);
				return true;
			}
			if (item.type == 2328)
			{
				player.ClearBuff(ModContent.BuffType<ArtilleryBuff>());
				return true;
			}
		}
		return ((GlobalItem)this).UseItem(item, player);
	}

	protected static void HealingPotionEffects(Item item, int healerLife, int healerMana, Player player)
	{
		if (ThoriumCacheHandler.ItemHealingPotionEffects.TryGetValue(item.type, out var action))
		{
			action(player);
		}
	}

	protected static void ManaPotionEffects(Item item, int healerLife, int healerMana, Player player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!player.GetThoriumPlayer().accManaInjectionKit)
		{
			return;
		}
		int manaLoss = GetManaInjectionKitManaPotionCost(item);
		CombatText.NewText(((Entity)player).Hitbox, new Color(210, 105, 245), "-" + manaLoss, false, false);
		player.statMana -= manaLoss;
		if (player.statMana < 0)
		{
			player.statMana = 0;
		}
		player.manaRegenDelay = (int)player.maxRegenDelay * 2;
		int maxBuffTime = ManaInjectionKit.MaxBuffTime;
		int buffTimeIncrease = manaLoss * 10;
		if (buffTimeIncrease >= maxBuffTime)
		{
			buffTimeIncrease = maxBuffTime;
		}
		int buffType = ModContent.BuffType<ManaInjectionKitBuff>();
		int buffIndex = player.FindBuffIndex(buffType);
		if (buffIndex > -1)
		{
			player.buffTime[buffIndex] += buffTimeIncrease;
			if (player.buffTime[buffIndex] > maxBuffTime)
			{
				player.buffTime[buffIndex] = maxBuffTime;
			}
		}
		else
		{
			player.AddBuff(buffType, buffTimeIncrease, true, false);
		}
	}

	public static bool IsHealingPotion(Item item)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Item potionTemplate = ContentSamples.ItemsByType[28];
		if (item.healLife > 0)
		{
			if (item.useStyle != potionTemplate.useStyle)
			{
				ref SoundStyle? useSound = ref item.UseSound;
				if (useSound.HasValue)
				{
					SoundStyle valueOrDefault = useSound.GetValueOrDefault();
					string soundPath = ((SoundStyle)(ref valueOrDefault)).SoundPath;
					ref SoundStyle? useSound2 = ref potionTemplate.UseSound;
					object value;
					if (!useSound2.HasValue)
					{
						value = null;
					}
					else
					{
						valueOrDefault = useSound2.GetValueOrDefault();
						value = ((SoundStyle)(ref valueOrDefault)).SoundPath;
					}
					if (soundPath.Equals((string?)value))
					{
						goto IL_007a;
					}
				}
				return ThoriumCacheHandler.ItemHealingPotionEffects.ContainsKey(item.type);
			}
			goto IL_007a;
		}
		return false;
		IL_007a:
		return true;
	}

	public override void GetHealLife(Item item, Player player, bool quickHeal, ref int healValue)
	{
		if (IsHealingPotion(item))
		{
			int potionIncrease = player.GetThoriumPlayer().potionIncrease;
			if (potionIncrease > 0)
			{
				healValue += potionIncrease;
			}
		}
	}

	public static bool IsManaPotion(Item item)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Item potionTemplate = ContentSamples.ItemsByType[110];
		if (item.healMana > 0)
		{
			if (item.useStyle != potionTemplate.useStyle)
			{
				ref SoundStyle? useSound = ref item.UseSound;
				if (!useSound.HasValue)
				{
					return false;
				}
				SoundStyle valueOrDefault = useSound.GetValueOrDefault();
				string soundPath = ((SoundStyle)(ref valueOrDefault)).SoundPath;
				ref SoundStyle? useSound2 = ref potionTemplate.UseSound;
				object value;
				if (!useSound2.HasValue)
				{
					value = null;
				}
				else
				{
					valueOrDefault = useSound2.GetValueOrDefault();
					value = ((SoundStyle)(ref valueOrDefault)).SoundPath;
				}
				return soundPath.Equals((string?)value);
			}
			return true;
		}
		return false;
	}

	public static int GetManaInjectionKitManaPotionCost(Item item)
	{
		return (int)((float)item.healMana * (0.01f * (float)ManaInjectionKit.ManaCost));
	}

	public override void GetHealMana(Item item, Player player, bool quickHeal, ref int healValue)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (IsManaPotion(item) && thoriumPlayer.accManaInjectionKit)
		{
			healValue = 0;
		}
	}

	public override void ModifyHitNPC(Item item, Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)target).active && item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) && target.GetThoriumGlobalNPC().debuffEnfeeble)
		{
			ref AddableFloat flatBonusDamage = ref modifiers.FlatBonusDamage;
			flatBonusDamage += (float)LightsLament.FlatDamage;
		}
	}

	public override void OnHitNPC(Item item, Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance))
		{
			HealerOnHitNPC(item, player, target, hit, damageDone);
		}
	}

	private void HealerOnHitNPC(Item item, Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ThoriumGlobalNPC thoriumTarget = target.GetThoriumGlobalNPC();
		Item heldItem = player.HeldItem;
		int projSpawnDamage = ((heldItem != null && !heldItem.IsAir) ? player.GetWeaponDamage(player.HeldItem, false) : ((HitInfo)(ref hit)).SourceDamage);
		bool isHostile = target.IsHostile();
		if (thoriumPlayer.buffArcanePotion && thoriumPlayer.buffArcanePotionCooldown <= 0 && isHostile)
		{
			for (int k = 0; k < 5; k++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f)), ModContent.ProjectileType<ArcanePotionPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			thoriumPlayer.buffArcanePotionCooldown = 300;
		}
		if (thoriumPlayer.setCoral && isHostile)
		{
			thoriumPlayer.setCoralDamage += ((((Entity)player).wet || thoriumPlayer.oldDrownedDoubloon) ? ((int)((float)damageDone * 1.5f)) : damageDone);
		}
		if (thoriumPlayer.setIridescent && Utils.NextFloat(Main.rand) < (float)IridescentHelmet.SetLightFlashChance / 100f)
		{
			SoundEngine.PlaySound(ref SoundID.Item100, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 20; i++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
			for (int j = 0; j < 10; j++)
			{
				int dust2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 91, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1.15f);
				Main.dust[dust2].noGravity = true;
			}
			int healNoEffects = ModContent.ProjectileType<HealNoEffects>();
			int heal = 0;
			if (isHostile)
			{
				for (int l = 0; l < 255; l++)
				{
					Player ally = Main.player[l];
					if (((Entity)ally).active && !ally.dead && ally != player && ally.statLife < ally.statLifeMax2 && ((Entity)ally).DistanceSQ(((Entity)player).Center) < 250000f)
					{
						Projectile.NewProjectile(source, ((Entity)ally).Center, Vector2.Zero, healNoEffects, 0, 0f, ((Entity)player).whoAmI, (float)heal, (float)((Entity)ally).whoAmI, 0f);
					}
				}
			}
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC enemyTarget = Main.npc[u];
				if (enemyTarget.CanBeChasedBy((object)null, false) && ((Entity)enemyTarget).DistanceSQ(((Entity)player).Center) < 62500f)
				{
					enemyTarget.AddBuff(31, 120, false);
				}
			}
		}
		if (thoriumPlayer.darkIntent)
		{
			thoriumTarget.SetDarkIntentTime(target, player, 600, broadcast: true);
		}
		if (thoriumPlayer.warlockSet && Utils.NextFloat(Main.rand) < 0.5f)
		{
			int shadowWispType = ModContent.ProjectileType<ShadowWisp>();
			if (player.ownedProjectileCounts[shadowWispType] < WarlockHood.SetShadowWispMax)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.UnitY * -2f, shadowWispType, (int)((float)projSpawnDamage * 0.5f), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}

	public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (ThoriumCacheHandler.MartianItemIDCache.Contains(item.type))
		{
			damage = ((StatModifier)(ref damage)).CombineWith(thoriumPlayer.martianDamage);
		}
		if (ThoriumCacheHandler.RocketAmmoIDCache.Contains(item.useAmmo))
		{
			damage = ((StatModifier)(ref damage)).CombineWith(thoriumPlayer.rocketDamage);
		}
		if (item.useAmmo == AmmoID.Dart)
		{
			damage = ((StatModifier)(ref damage)).CombineWith(thoriumPlayer.dartDamage);
		}
	}

	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 speed = velocity;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ThoriumItem thoriumItem = item.ModItem as ThoriumItem;
		if (thoriumItem != null)
		{
			if (thoriumItem.radiantLifeCost > 0)
			{
				int amount = thoriumItem.radiantLifeCost / thoriumPlayer.radiantLifeCost;
				CombatText.NewText(((Entity)player).Hitbox, CombatTextHelper.DamagedFriendlyReduced, amount, false, false);
				player.statLife -= amount;
				Player target = Main.player[thoriumPlayer.LowestPlayer];
				int healAmount = thoriumItem.radiantLifeCost / 2;
				if (healAmount > 0 && ((Entity)target).whoAmI != ((Entity)player).whoAmI && ((Entity)player).DistanceSQ(((Entity)target).Center) < 1000000f)
				{
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealNoBonusNoEffects>(), 0, 0f, ((Entity)player).whoAmI, (float)healAmount, (float)((Entity)target).whoAmI, 0f);
				}
			}
			if (thoriumItem.isThrowerNon)
			{
				if (thoriumPlayer.throwerExhaustionPenalty)
				{
					thoriumPlayer.throwerExhaustionDamage = Math.Max(thoriumPlayer.throwerExhaustionDamage - 0.2f, 0f);
					for (int k = 0; k < 10; k++)
					{
						Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 101, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-5, -2), 0, default(Color), 1.15f).noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Drown, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				}
				else
				{
					thoriumPlayer.throwerExhaustion += item.useTime * 2;
					if (thoriumPlayer.throwerExhaustion > (float)thoriumPlayer.throwerExhaustionMax)
					{
						thoriumPlayer.throwerExhaustion = thoriumPlayer.throwerExhaustionMax;
						thoriumPlayer.throwerExhaustionPenalty = true;
						SoundEngine.PlaySound(ref SoundID.Drown, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					}
				}
			}
		}
		if (item.CountsAsClass(DamageClass.Magic) && item.damage > 0 && player.statMana >= item.mana && thoriumItem != null && !item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance))
		{
			item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		}
		if (item.CountsAsClass(DamageClass.Throwing) && item.damage >= 1 && thoriumPlayer.blightAcc && Utils.NextBool(Main.rand, 5))
		{
			float spread = 0.25f;
			float baseSpeed = ((Vector2)(ref velocity)).Length();
			double num = Math.Atan2(velocity.X, velocity.Y);
			double randomAngle = num + (double)(0.25f * spread);
			double randomAngle3 = num - (double)(0.25f * spread);
			float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle), ModContent.ProjectileType<BlightDagger>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), ModContent.ProjectileType<BlightDagger>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (!Sets.gunProj[item.type] && HandleNuclearOption(item, player, position, speed, (IEntitySource)(object)source, damage * 2, knockback * 2f))
		{
			return false;
		}
		if (Sets.Spears[item.type] && (thoriumPlayer.spearNormal || thoriumPlayer.spearFlame || thoriumPlayer.spearCrystal))
		{
			if (thoriumPlayer.spearNormal)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, speed * 1.25f, ModContent.ProjectileType<SpearExtra>(), (int)((float)damage * ((float)SilverSpearTip.AccDamage / 100f)), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			else if (thoriumPlayer.spearFlame)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, speed * 1.5f, ModContent.ProjectileType<SpearExtraFlame>(), (int)((float)damage * ((float)MoltenSpearTip.AccDamage / 100f)), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			else if (thoriumPlayer.spearCrystal)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, speed * 1.5f, ModContent.ProjectileType<SpearExtraCrystal>(), (int)((float)damage * ((float)CrystalSpearTip.AccDamage / 100f)), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (Sets.IsAWhip[type] && (thoriumPlayer.accNecromancersHeart || thoriumPlayer.accSoulStone || thoriumPlayer.accNecroticSkull))
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<WhipTip>(), damage, knockback, ((Entity)player).whoAmI, (float)type, (float)item.useAnimation * player.GetAttackSpeed(DamageClass.SummonMeleeSpeed), 0f);
		}
		return true;
	}

	public override bool ConsumeItem(Item item, Player player)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thor = player.GetThoriumPlayer();
		if ((item.CountsAsClass(DamageClass.Ranged) && thor.ammoConsume > 0f && (thor.ammoConsume >= 1f || Utils.NextFloat(Main.rand) < thor.ammoConsume)) || (item.CountsAsClass(DamageClass.Throwing) && thor.throwConsume > 0f && (thor.throwConsume >= 1f || Utils.NextFloat(Main.rand) < thor.throwConsume)))
		{
			CombatText.NewText(((Entity)player).Hitbox, new Color(225, 200, 255), ((object)ThoriumPlayer.FreebieText).ToString(), false, true);
			return false;
		}
		return ((GlobalItem)this).ConsumeItem(item, player);
	}

	public override void GrabRange(Item item, Player player, ref int grabRange)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (item.CountsAsClass(DamageClass.Throwing) && thoriumPlayer.magnetoGrip)
		{
			grabRange += 250 - Player.defaultItemGrabRange;
		}
		if (thoriumPlayer.empowerGrabRange > 1f && ((player.statMana < player.statManaMax2 && (item.type == 184 || item.type == 1868 || item.type == 1735)) || (player.HeldItem.CountsAsClass(DamageClass.Ranged) && item.CountsAsClass(DamageClass.Ranged) && item.ammo > 0) || (player.HeldItem.CountsAsClass(DamageClass.Throwing) && item.CountsAsClass(DamageClass.Throwing))))
		{
			grabRange += (int)((float)Player.defaultItemGrabRange * (thoriumPlayer.empowerGrabRange - 1f));
		}
	}

	public override bool GrabStyle(Item item, Player player)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (item.CountsAsClass(DamageClass.Throwing) && player.GetThoriumPlayer().magnetoGrip)
		{
			float speed = 15f;
			Vector2 direction = Utils.SafeNormalize(((Entity)player).Center - ((Entity)item).Center, -Vector2.UnitY);
			int accelMult = 5;
			((Entity)item).velocity = (((Entity)item).velocity * (float)(accelMult - 1) + direction * speed) / (float)accelMult;
			return false;
		}
		return ((GlobalItem)this).GrabStyle(item, player);
	}

	public override bool OnPickup(Item item, Player player)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thor = player.GetThoriumPlayer();
		if (Sets.CommonCoin[item.type] && thor.itemGreedfulGurdy)
		{
			player.AddBuff(ModContent.BuffType<AudioOverload>(), 300, true, false);
		}
		if (item.CountsAsClass(DamageClass.Throwing) && item.consumable && item.maxStack > 1 && item.type != ModContent.ItemType<ArcaneAnelace>() && thor.gripCooldown == 0 && player.ItemSpace(item).CanTakeItem)
		{
			bool addItem = false;
			if (thor.boneGrip || thor.magnetoGrip)
			{
				if (Utils.NextBool(Main.rand, 3))
				{
					addItem = true;
					player.AddBuff(ModContent.BuffType<ThrowingSpeed>(), 300, true, false);
				}
			}
			else if (thor.paddedGrip && Utils.NextBool(Main.rand, 4))
			{
				addItem = true;
			}
			if (addItem)
			{
				if (item.stack < item.maxStack)
				{
					item.stack++;
				}
				else
				{
					Item newItem = new Item();
					newItem.SetDefaults(item.type);
					newItem.stack = 1;
					player.GetItem(((Entity)player).whoAmI, newItem, default(GetItemSettings));
				}
				if (thor.OutOfCombat)
				{
					thor.gripCooldown = 30;
				}
				thor.accGripDuplicates++;
				SoundEngine.PlaySound(ref SoundID.Item37, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				CombatText.NewText(((Entity)player).Hitbox, new Color(255, 220, 75), "+1", false, true);
			}
		}
		return ((GlobalItem)this).OnPickup(item, player);
	}

	public override void Load()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		IsJackhammer = new HashSet<int>();
		string category = "Common.Tooltips.";
		if (InvalidMeleeItemForSheathText == null)
		{
			InvalidMeleeItemForSheathText = ((ModType)this).Mod.GetLocalization(category + "InvalidMeleeItemForSheath", (Func<string>)null);
		}
		if (SummoningPotionArtilleryPotionStackingText == null)
		{
			SummoningPotionArtilleryPotionStackingText = ((ModType)this).Mod.GetLocalization(category + "SummoningPotionArtilleryPotionStacking", (Func<string>)null);
		}
		object obj = _003C_003EO._003C0_003E__Item_CanFillEmptyAmmoSlot;
		if (obj == null)
		{
			hook_CanFillEmptyAmmoSlot val = Item_CanFillEmptyAmmoSlot;
			_003C_003EO._003C0_003E__Item_CanFillEmptyAmmoSlot = val;
			obj = (object)val;
		}
		On_Item.CanFillEmptyAmmoSlot += (hook_CanFillEmptyAmmoSlot)obj;
		object obj2 = _003C_003EO._003C1_003E__On_Player_QuickMana;
		if (obj2 == null)
		{
			hook_QuickMana val2 = On_Player_QuickMana;
			_003C_003EO._003C1_003E__On_Player_QuickMana = val2;
			obj2 = (object)val2;
		}
		On_Player.QuickMana += (hook_QuickMana)obj2;
		if (BuildInfo.tMLVersion < new Version(2024, 6, 1, 41))
		{
			object obj3 = _003C_003EO._003C2_003E__On_Player_QuickHeal;
			if (obj3 == null)
			{
				hook_QuickHeal val3 = On_Player_QuickHeal;
				_003C_003EO._003C2_003E__On_Player_QuickHeal = val3;
				obj3 = (object)val3;
			}
			On_Player.QuickHeal += (hook_QuickHeal)obj3;
			object obj4 = _003C_003EO._003C3_003E__On_Player_ApplyLifeAndOrMana;
			if (obj4 == null)
			{
				hook_ApplyLifeAndOrMana val4 = On_Player_ApplyLifeAndOrMana;
				_003C_003EO._003C3_003E__On_Player_ApplyLifeAndOrMana = val4;
				obj4 = (object)val4;
			}
			On_Player.ApplyLifeAndOrMana += (hook_ApplyLifeAndOrMana)obj4;
		}
	}

	public override void Unload()
	{
		IsJackhammer = null;
	}

	private static bool Item_CanFillEmptyAmmoSlot(orig_CanFillEmptyAmmoSlot orig, Item self)
	{
		bool ret = orig.Invoke(self);
		if (self.type == 150 || self.type == 126)
		{
			return false;
		}
		if (ThoriumCacheHandler.MineralLauncherItemToProj.ContainsKey(self.type))
		{
			return false;
		}
		return ret;
	}

	private static void On_Player_QuickMana(orig_QuickMana orig, Player self)
	{
		bool reduced = false;
		try
		{
			if (self.statMana == self.statManaMax2 && self.GetThoriumPlayer().accManaInjectionKit)
			{
				reduced = true;
				self.statMana--;
			}
			RunningQuickMana = true;
			orig.Invoke(self);
		}
		finally
		{
			if (reduced && self.statMana < self.statManaMax2)
			{
				self.statMana++;
			}
			RunningQuickMana = false;
		}
	}

	private static void On_Player_ApplyLifeAndOrMana(orig_ApplyLifeAndOrMana orig, Player self, Item item)
	{
		int origLife = self.statLife;
		int origMana = self.statMana;
		orig.Invoke(self, item);
		if (RunningQuickHeal && ((Entity)self).whoAmI == Main.myPlayer && IsHealingPotion(item))
		{
			HealingPotionEffects(item, origLife, origMana, self);
		}
		if (RunningQuickMana && ((Entity)self).whoAmI == Main.myPlayer && IsManaPotion(item))
		{
			ManaPotionEffects(item, origLife, origMana, self);
		}
	}

	private static void On_Player_QuickHeal(orig_QuickHeal orig, Player self)
	{
		try
		{
			RunningQuickHeal = true;
			orig.Invoke(self);
		}
		finally
		{
			RunningQuickHeal = false;
		}
	}

	public override void SetDefaults(Item item)
	{
		if (item.type == 150 || item.type == 126)
		{
			item.ammo = item.type;
		}
		Dictionary<int, int> mineralLauncherItemToProj = ThoriumCacheHandler.MineralLauncherItemToProj;
		if (mineralLauncherItemToProj != null && mineralLauncherItemToProj.ContainsKey(item.type))
		{
			item.ammo = MineralLauncher.UseAmmoType;
		}
		ModItem modItem = item.ModItem;
		if (modItem == null || ((ModType)modItem).Mod != ((ModType)this).Mod)
		{
			return;
		}
		if (!Sets.IsDrill[item.type] && !Sets.IsChainsaw[item.type])
		{
			HashSet<int> isJackhammer = IsJackhammer;
			if (isJackhammer == null || !isJackhammer.Contains(item.type))
			{
				return;
			}
		}
		ApplyUseSpeedScalingForMechanicalTools(item);
		item.tileBoost--;
	}

	public override string IsArmorSet(Item head, Item body, Item legs)
	{
		if (head.type == 238)
		{
			if (body.type == ModContent.ItemType<AquamarineRobe>())
			{
				return "ThoriumMod:AquamarineWizard";
			}
			if (body.type == ModContent.ItemType<OpalRobe>())
			{
				return "ThoriumMod:OpalWizard";
			}
		}
		else if (head.type == 2275)
		{
			if (body.type == ModContent.ItemType<AquamarineRobe>())
			{
				return "ThoriumMod:AquamarineMagic";
			}
			if (body.type == ModContent.ItemType<OpalRobe>())
			{
				return "ThoriumMod:OpalMagic";
			}
		}
		return ((GlobalItem)this).IsArmorSet(head, body, legs);
	}

	public override void UpdateArmorSet(Player player, string set)
	{
		if (set == "ThoriumMod:AquamarineWizard" || set == "ThoriumMod:OpalWizard")
		{
			player.setBonus = Language.GetTextValue("CommonItemTooltip.PercentIncreasedMagicCritChance", (object)WizardSetCritChance);
			player.GetCritChance(DamageClass.Magic) += WizardSetCritChance;
		}
		if (set == "ThoriumMod:AquamarineMagic" || set == "ThoriumMod:OpalMagic")
		{
			player.setBonus = Language.GetTextValue("CommonItemTooltip.IncreasesMaxManaBy", (object)MagicSetMana);
			player.statManaMax2 += MagicSetMana;
		}
	}

	public static void ApplyUseSpeedScalingForMechanicalTools(Item item, bool revert = false)
	{
		if (!revert)
		{
			item.useTime = Math.Max(1, (int)((float)item.useTime * 0.6f));
			item.useAnimation = Math.Max(1, (int)((float)item.useAnimation * 0.6f));
		}
		else
		{
			item.useTime = (int)Math.Ceiling((float)item.useTime / 0.6f);
			item.useAnimation = (int)Math.Ceiling((float)item.useAnimation / 0.6f);
		}
	}

	public override void OnConsumeItem(Item item, Player player)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().accSeedofHope && item.createTile > -1 && Sets.CommonSapling[item.createTile])
		{
			player.AddBuff(ModContent.BuffType<SeedofHopeBuff>(), 1800, true, false);
			Vector2 offset = default(Vector2);
			for (int k = 0; k < 10; k++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
				Dust obj = Dust.NewDustDirect(((Entity)player).position + offset, ((Entity)player).width, ((Entity)player).height, 2, 0f, 0f, 0, default(Color), 1.5f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.1f;
			}
		}
	}

	public override void PickAmmo(Item weapon, Item ammo, Player player, ref int type, ref float speed, ref StatModifier damage, ref float knockback)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		switch (ammo.type)
		{
		case 771:
			thoriumPlayer.itemRocketChoice = 1f;
			break;
		case 772:
			thoriumPlayer.itemRocketChoice = 2f;
			break;
		case 773:
			thoriumPlayer.itemRocketChoice = 3f;
			break;
		case 774:
			thoriumPlayer.itemRocketChoice = 4f;
			break;
		case 4445:
			thoriumPlayer.itemRocketChoice = 5f;
			break;
		case 4446:
			thoriumPlayer.itemRocketChoice = 6f;
			break;
		case 4457:
			thoriumPlayer.itemRocketChoice = 7f;
			break;
		case 4458:
			thoriumPlayer.itemRocketChoice = 8f;
			break;
		case 4459:
			thoriumPlayer.itemRocketChoice = 9f;
			break;
		case 4447:
			thoriumPlayer.itemRocketChoice = 10f;
			break;
		case 4448:
			thoriumPlayer.itemRocketChoice = 11f;
			break;
		case 4449:
			thoriumPlayer.itemRocketChoice = 12f;
			break;
		default:
			thoriumPlayer.itemRocketChoice = 0f;
			break;
		}
		if (weapon.type == ModContent.ItemType<MineralLauncher>() && ThoriumCacheHandler.MineralLauncherItemToProj.TryGetValue(ammo.type, out var proj))
		{
			type = proj;
		}
		if (ThoriumGlobalPro.EnablePickAmmoWorkaround)
		{
			IEntitySource source = player.GetSource_ItemUse_WithPotentialAmmo(weapon, ammo.type, (string)null);
			int dmg = player.GetWeaponDamage(weapon, false);
			float kb = player.GetWeaponKnockback(weapon, knockback);
			HandleIllumiteSetBonus(weapon, player, source, dmg, kb, speed);
			HandleNuclearOption(weapon, player, ((Entity)player).Center, Utils.SafeNormalize(Main.MouseWorld - ((Entity)player).Center, Vector2.UnitY) * speed, source, dmg, kb);
		}
	}

	public override void ExtractinatorUse(int extractType, int extractinatorBlockType, ref int resultType, ref int resultStack)
	{
		if ((extractType == 0 || extractType == 3347 || extractType == ModContent.ItemType<BrackishClump>()) && resultType >= 177 && resultType <= 182)
		{
			switch (Main.rand.Next(8))
			{
			case 0:
				resultType = ModContent.ItemType<global::ThoriumMod.Items.Misc.Opal>();
				break;
			case 1:
				resultType = ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>();
				break;
			}
		}
	}

	private static bool CheckIfAtleastOneWithin(IItemDropRule[] rules, params int[] items)
	{
		foreach (IItemDropRule subEntry in rules)
		{
			CommonDropNotScalingWithLuck rule = (CommonDropNotScalingWithLuck)(object)((subEntry is CommonDropNotScalingWithLuck) ? subEntry : null);
			if (rule != null && Enumerable.Contains(items, ((CommonDrop)rule).itemId))
			{
				return true;
			}
			ItemDropWithConditionRule conditionRule = (ItemDropWithConditionRule)(object)((subEntry is ItemDropWithConditionRule) ? subEntry : null);
			if (conditionRule != null && Enumerable.Contains(items, ((CommonDrop)conditionRule).itemId))
			{
				return true;
			}
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Expected O, but got Unknown
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected O, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Expected O, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected O, but got Unknown
		if (Sets.BossBag[item.type])
		{
			int bossType = 0;
			switch (item.type)
			{
			case 3318:
				bossType = 50;
				break;
			case 3320:
				bossType = 13;
				break;
			case 3321:
				bossType = 266;
				break;
			case 3323:
				bossType = 35;
				break;
			case 5111:
				bossType = 668;
				break;
			case 3322:
				bossType = 222;
				break;
			case 3324:
				bossType = 113;
				break;
			case 3326:
				bossType = 125;
				break;
			case 3325:
				bossType = 134;
				break;
			case 3327:
				bossType = 127;
				break;
			case 3328:
				bossType = 262;
				break;
			case 3330:
				bossType = 370;
				break;
			case 3860:
				bossType = 551;
				break;
			case 3332:
				bossType = 398;
				break;
			}
			if (bossType > 0)
			{
				GrabBagNoLuckSystem.ApplyNoLuck.Add(item.type);
				SharedBossLootSystem.AggregateRulesFromBoss(bossType, (ILoot)(object)itemLoot, bag: true);
			}
		}
		switch (item.type)
		{
		case 3093:
		{
			bool addedToVanilla = false;
			int[] ourItems = new int[2]
			{
				ModContent.ItemType<global::ThoriumMod.Items.Depths.MarineKelp>(),
				ModContent.ItemType<MarineKelpSeeds>()
			};
			foreach (IItemDropRule item2 in ((ItemLoot)(ref itemLoot)).Get(false))
			{
				HerbBagDropsItemDropRule herbRule = (HerbBagDropsItemDropRule)(object)((item2 is HerbBagDropsItemDropRule) ? item2 : null);
				if (herbRule != null)
				{
					addedToVanilla = true;
					HashSet<int> set = new HashSet<int>(herbRule.dropIds);
					set.UnionWith(ourItems);
					herbRule.dropIds = set.ToArray();
					break;
				}
			}
			if (!addedToVanilla)
			{
				((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(4, (IItemDropRule[])(object)new IItemDropRule[1] { (IItemDropRule)new HerbBagDropsItemDropRule(ourItems) }));
			}
			break;
		}
		case 1774:
		{
			IItemDropRule snarbolaxRule = ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SnarbolaxCap>(), 1, 1, 1);
			Chains.OnSuccess(snarbolaxRule, ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SnarbolaxCoat>(), 1, 1, 1), false);
			Chains.OnSuccess(snarbolaxRule, ItemDropRule.NotScalingWithLuck(ModContent.ItemType<SnarbolaxGreaves>(), 1, 1, 1), false);
			IItemDropRule chunkyRule = ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ChunkyHelmet>(), 1, 1, 1);
			Chains.OnSuccess(chunkyRule, ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ChunkyMail>(), 1, 1, 1), false);
			Chains.OnSuccess(chunkyRule, ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ChunkyGreaves>(), 1, 1, 1), false);
			((ItemLoot)(ref itemLoot)).Add((IItemDropRule)(object)new MultipleFromRulesRule(1, 15, snarbolaxRule, chunkyRule));
			break;
		}
		case 1869:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<PearTreeSapling>(), 30, 1, 1));
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<Mistletoe>(), 10, 1, 1));
			break;
		case 3085:
		{
			bool addedToVanilla3 = false;
			IItemDropRule[] ourRules2 = (IItemDropRule[])(object)new IItemDropRule[5]
			{
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<StreamSting>(), 1, 1, 1),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<BoneReaper>(), 1, 1, 1),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<HighTide>(), 1, 1, 1),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<NaiadShiv>(), 1, 1, 1),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<StrongestLink>(), 1, 1, 1)
			};
			foreach (IItemDropRule item3 in ((ItemLoot)(ref itemLoot)).Get(false))
			{
				OneFromRulesRule lockboxRule = (OneFromRulesRule)(object)((item3 is OneFromRulesRule) ? item3 : null);
				if (lockboxRule != null && CheckIfAtleastOneWithin(lockboxRule.options, 3317, 155, 157, 156, 163, 113, 164))
				{
					addedToVanilla3 = true;
					HashSet<IItemDropRule> set3 = new HashSet<IItemDropRule>(lockboxRule.options);
					set3.UnionWith(ourRules2);
					lockboxRule.options = set3.ToArray();
					break;
				}
			}
			if (!addedToVanilla3)
			{
				((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, ourRules2));
			}
			break;
		}
		case 4879:
		{
			bool addedToVanilla2 = false;
			List<IItemDropRule> ourRules = new List<IItemDropRule>
			{
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<EternalNight>(), 1, 1, 1),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<Nocturne>(), 1, 1, 1),
				ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LightsLament>(), 1, 1, 1)
			};
			if (ThoriumConfigServer.Instance.donatorAccessories.toggleIncandescentSpark)
			{
				ourRules.Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<IncandescentAlacrity>(), 1, 1, 1));
			}
			foreach (IItemDropRule item4 in ((ItemLoot)(ref itemLoot)).Get(false))
			{
				OneFromRulesRule obsidianLockboxRule = (OneFromRulesRule)(object)((item4 is OneFromRulesRule) ? item4 : null);
				if (obsidianLockboxRule != null && CheckIfAtleastOneWithin(obsidianLockboxRule.options, 274, 683, 220, 218, 3019))
				{
					addedToVanilla2 = true;
					HashSet<IItemDropRule> set2 = new HashSet<IItemDropRule>(obsidianLockboxRule.options);
					set2.UnionWith(ourRules);
					obsidianLockboxRule.options = set2.ToArray();
					break;
				}
			}
			if (!addedToVanilla2)
			{
				((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromRulesRule(2, ourRules.ToArray()));
			}
			break;
		}
		case 2334:
		case 3979:
			((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromOptionsNotScaledWithLuckDropRule(6, 1, new int[2]
			{
				ModContent.ItemType<Flute>(),
				ModContent.ItemType<RecoveryWand>()
			}));
			break;
		case 2335:
		case 3980:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<EnchantedKnife>(), 2, 50, 100));
			break;
		case 2336:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<FishHat>(), 25, 1, 1));
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<EnchantedCane>(), 30, 1, 1));
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<EnchantedPickaxe>(), 50, 1, 1));
			break;
		case 3981:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<FishHat>(), 25, 1, 1));
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<EnchantedCane>(), 15, 1, 1));
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<EnchantedPickaxe>(), 30, 1, 1));
			break;
		case 4407:
		case 4408:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<LightningClaves>(), 8, 1, 1));
			break;
		case 4405:
		case 4406:
			if (ThoriumConfigServer.Instance.donatorOther.toggleFrozenTiara)
			{
				((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<FrozenTiara>(), 6, 1, 1));
			}
			break;
		case 3203:
		case 3982:
			((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromOptionsNotScaledWithLuckDropRule(6, 1, new int[2]
			{
				ModContent.ItemType<FanLetter2>(),
				ModContent.ItemType<DarkHeart>()
			}));
			break;
		case 3204:
		case 3983:
			((ItemLoot)(ref itemLoot)).Add((IItemDropRule)new OneFromOptionsNotScaledWithLuckDropRule(6, 1, new int[2]
			{
				ModContent.ItemType<FanLetter>(),
				ModContent.ItemType<DarkHeart>()
			}));
			break;
		case 3208:
		case 3987:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<ForestOcarina>(), 6, 1, 1));
			if (ThoriumConfigServer.Instance.donatorWeapons.toggleTheDigester)
			{
				((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<TheDigester>(), 6, 1, 1));
			}
			break;
		case 5002:
		case 5003:
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<BubbleMagnet>(), 15, 1, 1));
			break;
		}
	}

	public override void UpdateEquip(Item item, Player player)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (item.prefix == ModContent.PrefixType<Engrossing>())
		{
			modPlayer.bardBuffDuration += (short)(Engrossing.EmpowermentDurationBonusSeconds * 60);
		}
		else if (item.prefix == ModContent.PrefixType<Lucrative>())
		{
			modPlayer.statCoinDrops += 0.15f;
		}
		switch (item.type)
		{
		case 3090:
		{
			foreach (int npcType in ThoriumCacheHandler.RoyalGelNoAggroNPCs)
			{
				player.npcTypeNoAggro[npcType] = true;
			}
			break;
		}
		case 1158:
			modPlayer.accPygmyNecklace = true;
			break;
		}
	}

	private void AddCookText(List<TooltipLine> tooltips, int value, int maxValue)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		if (value < maxValue)
		{
			int index = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && (tt.Name.StartsWith("Tooltip") || tt.Name.Equals("Material")));
			if (index != -1)
			{
				tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "CookText", Cook.IngredientInterestedText.Format(new object[2] { value, maxValue })));
			}
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected O, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected O, but got Unknown
		if (item.type == 1111)
		{
			AddCookText(tooltips, ThoriumWorld.cook1, 3);
		}
		else if (item.type == 1107)
		{
			AddCookText(tooltips, ThoriumWorld.cook2, 3);
		}
		else if (item.type == 1113)
		{
			AddCookText(tooltips, ThoriumWorld.cook3, 3);
		}
		else if (item.type == 68 && !WorldGen.crimson)
		{
			AddCookText(tooltips, ThoriumWorld.cook4, 8);
		}
		else if (item.type == 1330 && WorldGen.crimson)
		{
			AddCookText(tooltips, ThoriumWorld.cook5, 8);
		}
		else if (item.type == 1108)
		{
			AddCookText(tooltips, ThoriumWorld.cook6, 3);
		}
		else if (item.type == 1112)
		{
			AddCookText(tooltips, ThoriumWorld.cook7, 3);
		}
		else if (item.type == 1110)
		{
			AddCookText(tooltips, ThoriumWorld.cook8, 3);
		}
		else if (item.type == 1109)
		{
			AddCookText(tooltips, ThoriumWorld.cook9, 3);
		}
		else if (item.type == 1114)
		{
			AddCookText(tooltips, ThoriumWorld.cook10, 3);
		}
		else if (item.type == 183)
		{
			AddCookText(tooltips, ThoriumWorld.cook11, 10);
		}
		else if (item.type == 1291)
		{
			AddCookText(tooltips, ThoriumWorld.cook12, 3);
		}
		else if (item.type == ModContent.ItemType<global::ThoriumMod.Items.Consumable.ManaBerry>())
		{
			AddCookText(tooltips, ThoriumWorld.cook13, 10);
		}
		else if (item.type == ModContent.ItemType<TheAlmightyRecipe>())
		{
			AddCookText(tooltips, ThoriumWorld.cook14, 1);
		}
		else if (item.type == ModContent.ItemType<BrewBlueprint>())
		{
			AddCookText(tooltips, ThoriumWorld.cook15, 1);
		}
		else if (item.type == ModContent.ItemType<LivingLeaf>())
		{
			AddCookText(tooltips, ThoriumWorld.cook16, 10);
		}
		else if (item.type == 967)
		{
			AddCookText(tooltips, ThoriumWorld.cook17, 10);
		}
		if (item.type == 150)
		{
			int index = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("Placeable"));
			if (index != -1)
			{
				tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "Ammo", Language.GetTextValue("LegacyTooltip.34")));
			}
		}
		if (item.type == 2328)
		{
			int index2 = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.StartsWith("Tooltip"));
			if (index2 != -1)
			{
				tooltips.Insert(index2 + 1, new TooltipLine(((ModType)this).Mod, "SummoningPotionArtilleryPotionStackingText", ((object)SummoningPotionArtilleryPotionStackingText).ToString()));
			}
		}
		if (SheathData.MeleeButNotValidItem(item) && item.hammer == 0 && item.pick == 0 && item.axe == 0 && Main.LocalPlayer.GetThoriumPlayer().sheathTracker.HasEquipped)
		{
			int index3 = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.StartsWith("Tooltip"));
			if (index3 == -1)
			{
				index3 = tooltips.Count - 1;
			}
			if (index3 != -1)
			{
				tooltips.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "InvalidMeleeItemForSheathText", ((object)InvalidMeleeItemForSheathText).ToString())
				{
					OverrideColor = Color.Lerp(Color.White, Color.Red, 0.5f)
				});
			}
		}
		if (!Main.LocalPlayer.GetThoriumPlayer().accManaInjectionKit || !IsManaPotion(item))
		{
			return;
		}
		int index4 = tooltips.Count - 1;
		for (int m = 0; m < tooltips.Count; m++)
		{
			if (tooltips[m].Name.Equals("HealMana"))
			{
				index4 = m;
				break;
			}
		}
		int manaCost = (int)((float)item.healMana * (0.01f * (float)ManaInjectionKit.ManaCost));
		int percentageValue = (int)MathF.Ceiling((float)(manaCost * 10) / (float)ManaInjectionKit.TimeLeftScaleFactor);
		if (percentageValue > ManaInjectionKit.MaxPercentage)
		{
			percentageValue = ManaInjectionKit.MaxPercentage;
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		Color color = new Color(100, 200, 250) * alpha;
		tooltips.Insert(index4 + 1, new TooltipLine(((ModType)this).Mod, "InjectionText", ManaInjectionKit.ManaPotionTooltipText.Format(new object[3]
		{
			manaCost,
			Utils.Hex3(color),
			percentageValue
		})));
	}
}
