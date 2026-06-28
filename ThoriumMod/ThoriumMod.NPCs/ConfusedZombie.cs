using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.BossViscount;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.DD;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.TransformItems;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class ConfusedZombie : ModNPC
{
	public static readonly int RepellentCount = 5;

	public bool nightTimePassed = true;

	public bool dayTimePassed = true;

	public static LocalizedText Button2Text { get; private set; }

	public static LocalizedText NoMoneyText { get; private set; }

	public static LocalizedText DayNotOverText { get; private set; }

	public static LocalizedText[] RepellentText { get; private set; }

	public override ITownNPCProfile TownNPCProfile()
	{
		return (ITownNPCProfile)(object)new BaseTownNPCProfile(((ModNPC)this).Texture, (NPC npc) => (Asset<Texture2D>)null);
	}

	public override void SetStaticDefaults()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 500;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 30;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 30;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<ForestBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<SnowBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(22, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(54, (AffectionLevel)50);
		((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<Spiritualist>(), (AffectionLevel)(-50));
		Button2Text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button2", (Func<string>)null);
		NoMoneyText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NoMoney", (Func<string>)null);
		DayNotOverText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "DayNotOver", (Func<string>)null);
		RepellentText = (LocalizedText[])(object)new LocalizedText[RepellentCount];
		for (int i = 0; i < RepellentCount; i++)
		{
			RepellentText[i] = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, $"Repellent_{i}", (Func<string>)null);
		}
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.townNPC = true;
		((ModNPC)this).NPC.friendly = true;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.aiStyle = 7;
		((ModNPC)this).NPC.damage = 10;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 250;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).AnimationType = 22;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Surface });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos;
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ConfusedGore1").Type, 1f);
			}
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ConfusedGore2").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ConfusedGore3").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ConfusedGore4").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		if (ThoriumWorld.downedPatchWerk)
		{
			return true;
		}
		return false;
	}

	public override void AI()
	{
		if (!Main.dayTime && !nightTimePassed)
		{
			nightTimePassed = true;
		}
		if (Main.dayTime && !dayTimePassed)
		{
			dayTimePassed = true;
		}
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		int Guide = NPC.FindFirstNPC(22);
		int PartyGirl = NPC.FindFirstNPC(208);
		if (Guide >= 0 && Utils.NextBool(Main.rand, 5))
		{
			return "I bet " + Main.npc[Guide].GivenName + " has a big juicy brain... not that I would wanna... uh... did you need something?";
		}
		if (PartyGirl >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return Main.npc[PartyGirl].GivenName + "'s brain would surely taste like candy... Oh uh, hello there!";
		}
		return Main.rand.Next(4) switch
		{
			0 => "I can't remember much about my past life... Chemicals and the like were my passion I think; I only get fragments and pieces of the truth. It's saddening at times...", 
			1 => "Why am I not like the others...? Oh, I'm sorry, did you need something?", 
			2 => "Most people don't have the stomach to handle the things I sell. The trick is to not have a stomach at all!", 
			_ => "I gotta thank you for letting me stick around. Only coming out at night is pretty boring...", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = Button2Text.Format(new object[1] { Utils.ToInt(Main.LocalPlayer.discountAvailable) });
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (firstButton)
		{
			shopName = "Shop";
		}
		if (firstButton)
		{
			return;
		}
		if (dayTimePassed && nightTimePassed)
		{
			SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
			if (player.BuyItem((long)(player.discountAvailable ? Item.buyPrice(0, 0, 80, 0) : Item.buyPrice(0, 1, 0, 0)), -1))
			{
				SoundEngine.PlaySound(ref SoundID.Coins, (Vector2?)null, (SoundUpdateCallback)null);
				IEntitySource source = ((Entity)player).GetSource_GiftOrReward((string)null);
				int choice = Main.rand.Next(RepellentCount);
				Main.npcChatText = ((object)RepellentText[choice]).ToString();
				player.QuickSpawnItem(source, choice switch
				{
					0 => ModContent.ItemType<BatRepellent>(), 
					1 => ModContent.ItemType<ZombieRepellent>(), 
					2 => ModContent.ItemType<FishRepellent>(), 
					3 => ModContent.ItemType<SkeletonRepellent>(), 
					4 => ModContent.ItemType<InsectRepellent>(), 
					_ => -1, 
				}, 1);
				nightTimePassed = false;
				dayTimePassed = false;
			}
			else
			{
				Main.npcChatText = ((object)NoMoneyText).ToString();
			}
		}
		else
		{
			Main.npcChatText = ((object)DayNotOverText).ToString();
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(new Item(68, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 7, 50)
		}, Array.Empty<Condition>());
		npcShop.Add(new Item(1330, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 7, 50)
		}, Array.Empty<Condition>());
		npcShop.Add(new Item(38, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 5, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(new Item(154, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 2, 50)
		}, (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(new Item(ModContent.ItemType<AncientPhylactery>(), 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 12, 50, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedMechBossAll });
		npcShop.Add(ModContent.ItemType<GuidetoOvercomingGrief>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<BentZombieArm>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SoulLink>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<GrimPointer>(), (Condition[])(object)new Condition[1] { ThoriumConditions.WorldHasBloodAltar });
		npcShop.Add(ModContent.ItemType<BloodAltar>(), (Condition[])(object)new Condition[1] { ThoriumConditions.WorldHasNoBloodAltarOrDownedViscount });
		npcShop.Add(ModContent.ItemType<NecromancersHeart>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<LeechBolt>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<ViciousMockery>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleViciousMockery) });
		npcShop.Add(ModContent.ItemType<DraculaFang>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedViscount });
		npcShop.Add(ModContent.ItemType<GrimFlayer>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleGrimFlayer),
			Condition.Hardmode
		});
		npcShop.Add(new Item(43, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 7, 50, 0)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(70, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 10, 0, 0)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(1331, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 10, 0, 0)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<FreshBrain>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedPatchWerk });
		npcShop.Add(ModContent.ItemType<RottingSpore>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedCorpseBloom });
		npcShop.Add(ModContent.ItemType<IllusionaryGlass>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedIllusionist });
		npcShop.Add(ModContent.ItemType<DeathGazersGlass>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
		npcShop.Add(ModContent.ItemType<VoidHeart>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
		npcShop.Add(ModContent.ItemType<SnotBall>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DownedOgre,
			Condition.InExpertMode
		});
		npcShop.Add(ModContent.ItemType<SoulBomb>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedLich });
		Condition conditionVampireHunterClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleVampireHunterClothes);
		npcShop.Add(ModContent.ItemType<VampireHunterBandanna>(), (Condition[])(object)new Condition[2]
		{
			conditionVampireHunterClothes,
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<VampireHunterVest>(), (Condition[])(object)new Condition[2]
		{
			conditionVampireHunterClothes,
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<VampireHunterBoots>(), (Condition[])(object)new Condition[2]
		{
			conditionVampireHunterClothes,
			Condition.Eclipse
		});
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!Main.hardMode)
		{
			damage = 10;
			knockback = 2f;
		}
		else
		{
			damage = 25;
			knockback = 4f;
		}
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		if (!Main.hardMode)
		{
			cooldown = 10;
			randExtraCooldown = 10;
		}
		else
		{
			cooldown = 30;
			randExtraCooldown = 20;
		}
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		if (!Main.hardMode)
		{
			projType = ModContent.ProjectileType<HandProCon>();
		}
		else
		{
			projType = ModContent.ProjectileType<GraveBusterPro>();
		}
		attackDelay = 10;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		if (!Main.hardMode)
		{
			multiplier = 10f;
		}
		else
		{
			multiplier = 5f;
		}
		randomOffset = 0f;
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
