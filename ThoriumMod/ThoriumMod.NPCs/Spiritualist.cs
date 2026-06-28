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
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Painting;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Spiritualist : ModNPC
{
	public static LocalizedText Button2Text { get; private set; }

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
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 26;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 5;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 600;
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
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<HallowBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<UndergroundBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(353, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(228, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<WeaponMaster>(), (AffectionLevel)(-50));
		((NPCHappiness)(ref val)).SetNPCAffection(441, (AffectionLevel)(-50));
		Button2Text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button2", (Func<string>)null);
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheHallow });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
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
			for (int i = 0; i < 1; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SpiritualistGore1").Type, 1f);
			}
			for (int j = 0; j < 2; j++)
			{
				Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SpiritualistGore2").Type, 1f);
			}
			for (int l = 0; l < 3; l++)
			{
				Vector2 pos3 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos3, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SpiritualistGore3").Type, 1f);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return ThoriumWorld.downedBuriedChampion;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		for (int k = 0; k < 255; k++)
		{
			Player player = Main.player[k];
			if (!((Entity)player).active)
			{
				continue;
			}
			for (int j = 0; j < player.inventory.Length; j++)
			{
				Item item = player.inventory[j];
				if (!item.IsAir && item.type == ModContent.ItemType<TheLostCross>())
				{
					return "Is- Is that my cross? How in the world did you manage to find it? It's been lost for so long...";
				}
			}
		}
		int Angler = NPC.FindFirstNPC(369);
		if (Angler >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return Main.npc[Angler].GivenName + " often comes to me in private to discuss things that are bothering him. Such a young age to be in his position...";
		}
		if (Main.bloodMoon && Utils.NextBool(Main.rand, 4))
		{
			return "Beware my friend... true evil walks among us this night.";
		}
		return Main.rand.Next(4) switch
		{
			0 => "Ah, it's been a while friend. It is good to see you are well after so long!", 
			1 => "Whether in body, mind, or spirit, always consider how you may grow today, my friend.", 
			2 => "Energy, chi, spirit... it's all the same to me. There is power in all things.", 
			_ => "I have no doubt of your physical power, hero. But sometimes hardship is fought in a battle of will, not strength.", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = ((object)Button2Text).ToString();
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (firstButton)
		{
			shopName = "Shop";
			return;
		}
		int guardianBuff = ModContent.BuffType<SpiritualistBuff>();
		if (player.HasBuff(ModContent.BuffType<RevivalExhaustion>()))
		{
			Main.npcChatText = "I'm afraid I can't currently protect you, friend. Give your soul some time to heal, and then come speak to me again.";
		}
		else if (!player.HasBuff(guardianBuff))
		{
			int ItemConsumeAmount = 5;
			Dictionary<int, int> indexToConsumedStack = player.CountInventoryItemIdxWithStack(ModContent.ItemType<PurifiedShards>(), ItemConsumeAmount);
			if (indexToConsumedStack.Count > 0)
			{
				player.ConsumeItemIdxWithStack(indexToConsumedStack);
				Main.npcChatText = "With these shards, I have imbued you with an incredibly potent shield. Should you take fatal damage, you shall receive my protection for as long as I can hold it. Stay safe out there, my friend.";
				SoundEngine.PlaySound(ref SoundID.NPCDeath7, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				player.AddBuff(guardianBuff, 18000, true, false);
			}
			else
			{
				Main.npcChatText = "I require no money to watch over you my friend, but my protection is limited without some Purified Shards. Once you acquire 5, come visit me again.";
			}
		}
		else
		{
			Main.npcChatText = "No need to fear my friend, my power is already protecting you. Come back when my power has faded.";
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(ModContent.ItemType<Gauze>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<Syringe>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<LifeWater>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<SpiritArrow>(), (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(ModContent.ItemType<Altar>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SentinelWand>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<RedeemerStaff>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SpiritsGrace>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<HeavenlyCloudScepter>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(554, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 15, 0, 0)
		}, (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
		npcShop.Add(ModContent.ItemType<Recuperate>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
		npcShop.Add(ModContent.ItemType<LilCherubsWand>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DownedFallenBeholder,
			Condition.TimeDay
		});
		npcShop.Add(ModContent.ItemType<LilDevilsWand>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DownedFallenBeholder,
			Condition.TimeNight
		});
		npcShop.Add(ModContent.ItemType<LifePulseStaff>(), (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(ModContent.ItemType<AeonStaff>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleAeonStaff),
			Condition.DownedMechBossAny
		});
		npcShop.Add(ModContent.ItemType<RebirthStatuette>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<AscensionStatuette>(), (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(ModContent.ItemType<RichLeaf>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleRichLeaf) });
		npcShop.Add(ModContent.ItemType<WarlockHood>(), (Condition[])(object)new Condition[2]
		{
			Condition.Hardmode,
			Condition.BloodMoon
		});
		npcShop.Add(ModContent.ItemType<WarlockGarb>(), (Condition[])(object)new Condition[2]
		{
			Condition.Hardmode,
			Condition.BloodMoon
		});
		npcShop.Add(ModContent.ItemType<WarlockLeggings>(), (Condition[])(object)new Condition[2]
		{
			Condition.Hardmode,
			Condition.BloodMoon
		});
		npcShop.Add(ModContent.ItemType<SpiritualistHood>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SpiritualistRobe>(), Array.Empty<Condition>());
		Condition conditionPurifiersClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.togglePurifiersClothes);
		npcShop.Add(ModContent.ItemType<PurifiersCap>(), (Condition[])(object)new Condition[2]
		{
			conditionPurifiersClothes,
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<PurifiersUniform>(), (Condition[])(object)new Condition[2]
		{
			conditionPurifiersClothes,
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<PurifiersCleats>(), (Condition[])(object)new Condition[2]
		{
			conditionPurifiersClothes,
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<PurifiersRing>(), (Condition[])(object)new Condition[2]
		{
			conditionPurifiersClothes,
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<ChorusofAndrewPaint>(), (Condition[])(object)new Condition[1] { Condition.InHallow });
		npcShop.Add(ModContent.ItemType<TerrarianThePrincessAndTheSpiritualistPaint>(), (Condition[])(object)new Condition[1] { Condition.InHallow });
		npcShop.Add(ModContent.ItemType<ChorusofEvviePaint>(), (Condition[])(object)new Condition[1] { Condition.InHallow });
		npcShop.Add(ModContent.ItemType<KnightsofHallowPaint>(), (Condition[])(object)new Condition[1] { Condition.InHallow });
		npcShop.Add(ModContent.ItemType<AdorationoftheGoldBunnyPaint>(), (Condition[])(object)new Condition[1] { Condition.InHallow });
		npcShop.Add(ModContent.ItemType<TrackerandHermitsPaint>(), (Condition[])(object)new Condition[1] { Condition.InHallow });
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		damage = 0;
		knockback = 0f;
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		cooldown = 90;
		randExtraCooldown = 60;
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		projType = ModContent.ProjectileType<SpiritualPro3>();
		attackDelay = 30;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		multiplier = 0f;
		randomOffset = 0f;
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
