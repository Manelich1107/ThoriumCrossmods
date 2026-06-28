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
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Diverman : ModNPC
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
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 700;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 90;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 30;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<OceanBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<DesertBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(208, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(229, (AffectionLevel)50);
		((NPCHappiness)(ref val)).SetNPCAffection(369, (AffectionLevel)(-50));
		Button2Text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button2", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.townNPC = true;
		((ModNPC)this).NPC.friendly = true;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.aiStyle = 7;
		((ModNPC)this).NPC.damage = 10;
		((ModNPC)this).NPC.breath = 9000;
		((ModNPC)this).NPC.breathCounter = 9000;
		((ModNPC)this).NPC.defense = 30;
		((ModNPC)this).NPC.lifeMax = 250;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).AnimationType = 22;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Ocean });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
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
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DivermanGore1").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DivermanGore2").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DivermanGore3").Type, 1f);
			}
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DivermanGore4").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DivermanGore5").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void AI()
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.breath++;
		if (((ModNPC)this).NPC.breath <= 0)
		{
			((ModNPC)this).NPC.breath = 9000;
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return ThoriumWorld.downedQueenJellyfish;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		if (((ModNPC)this).NPC.homeless)
		{
			if (Main.rand.Next(2) == 0)
			{
				return "Visiting that sea rift again wasn't my best idea... that mutant jellyfish almost ate me whole!";
			}
			return "Yuck... that vile creature almost got away with eating me! Thank you for saving me, hero.";
		}
		return Main.rand.Next(5) switch
		{
			0 => "Have you adventured into the aquatic depths yet...? Its choking atmosphere prevents most explorers from entering, but I'm confident you'll find a way around it...", 
			1 => "I've collected many marine items in my travels, hero. Would you like to purchase one?", 
			2 => "Being at the bottom of the ocean for long periods of time has taught me one thing; Always come prepared!", 
			3 => "You would think it gets hard to breath under this helmet, but really I'm just used to it now.", 
			_ => "You ever try to drink a bottle of water, while drowning, to save yourself? I know I have!", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = ((object)Button2Text).ToString();
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (firstButton)
		{
			shopName = "Shop";
		}
		if (!firstButton)
		{
			int type = ModContent.BuffType<EmergencyAirTank>();
			if (!player.HasBuff(type))
			{
				Main.npcChatText = "Here you go friend! This air tank will automatically activate when your breath reaches critical level. Come visit me afterwards and I'll refill it free of charge!";
				SoundEngine.PlaySound(ref SoundID.Item37, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				player.AddBuff(type, 60, true, false);
			}
			else
			{
				Main.npcChatText = "Hmm, your air tank looks full to me... Did you just want to chat? I have all manner of tales to tell!";
			}
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(new Item(275, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 6, 0)
		}, Array.Empty<Condition>());
		npcShop.Add(new Item(319, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 25, 0)
		}, Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<MarineCatcher>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<MassiveCrabClaw>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<WhirlpoolSaber>(), (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(ModContent.ItemType<Eelrod>(), (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(ModContent.ItemType<MarineLauncher>(), (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(ModContent.ItemType<LilTorpedo>(), (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(ModContent.ItemType<Chum>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<TheSeaMine>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
		npcShop.Add(ModContent.ItemType<TheWhirlpool>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTheWhirlpool),
			ThoriumConditions.DownedForgottenOne
		});
		npcShop.Add(ModContent.ItemType<HydroPump>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleHydroPump),
			ThoriumConditions.DownedForgottenOne
		});
		npcShop.Add(ModContent.ItemType<DiverHelmet>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<DiverSuit>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<DiverLeggings>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<AncientOceanHelmet>(), (Condition[])(object)new Condition[1] { Condition.InBeach });
		npcShop.Add(ModContent.ItemType<AncientOceanChestGuard>(), (Condition[])(object)new Condition[1] { Condition.InBeach });
		npcShop.Add(ModContent.ItemType<AncientOceanGreaves>(), (Condition[])(object)new Condition[1] { Condition.InBeach });
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!Main.hardMode)
		{
			damage = 30;
			knockback = 4f;
		}
		else
		{
			damage = 35;
			knockback = 6f;
		}
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		if (!Main.hardMode)
		{
			cooldown = 30;
			randExtraCooldown = 30;
		}
		else
		{
			cooldown = 20;
			randExtraCooldown = 20;
		}
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		attackDelay = 10;
		projType = ((!Main.hardMode) ? ModContent.ProjectileType<DiverHarpoon>() : ModContent.ProjectileType<DiverHarpoon2>());
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		multiplier = 12f;
		randomOffset = 0f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)new NamedNPC("Sam"), ModContent.ItemType<ThoriumCube>(), 1, 1, 1, 1));
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
