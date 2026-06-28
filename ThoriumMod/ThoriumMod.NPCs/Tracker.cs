using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Contracts;
using ThoriumMod.Items.Tracker;
using ThoriumMod.UI;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Tracker : ModNPC
{
	public static LocalizedText ButtonText { get; private set; }

	public static LocalizedText Button2Text { get; private set; }

	public override ITownNPCProfile TownNPCProfile()
	{
		return (ITownNPCProfile)(object)new BaseTownNPCProfile(((ModNPC)this).Texture, (NPC npc) => (Asset<Texture2D>)null);
	}

	public override void SetStaticDefaults()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 120;
		Sets.AttackType[((ModNPC)this).NPC.type] = 3;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 17;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 10;
		Sets.HatOffsetY[((ModNPC)this).NPC.type] = -2;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<SnowBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<ForestBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(550, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(22, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(353, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(207, (AffectionLevel)(-50));
		((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<DesertAcolyte>(), (AffectionLevel)(-100));
		ButtonText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button", (Func<string>)null);
		Button2Text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button2", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.townNPC = true;
		((ModNPC)this).NPC.friendly = true;
		((ModNPC)this).NPC.netUpdate = true;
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Snow });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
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
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TrackerGore1").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TrackerGore2").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TrackerGore3").Type, 1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return NPC.downedBoss1;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		int Stylist = NPC.FindFirstNPC(353);
		int DD2Bartender = NPC.FindFirstNPC(550);
		int WeaponMaster = NPC.FindFirstNPC(ModContent.NPCType<WeaponMaster>());
		if (Stylist >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "Do you think " + Main.npc[Stylist].GivenName + " would give a haircut even to a brute like me...?";
		}
		if (DD2Bartender >= 0 && WeaponMaster >= 0 && Utils.NextBool(Main.rand, 5))
		{
			return Main.npc[DD2Bartender].GivenName + ", " + Main.npc[WeaponMaster].GivenName + ", and I were gonna start a gym together. You want in?";
		}
		return Main.rand.Next(4) switch
		{
			0 => "Seen any interesting beasts lurking around lately? Minotaurs? Beholders? Gorgons?", 
			1 => "Bear your scars with pride, as each one has a tale to tell... What do your scars say about you, hero?", 
			2 => "Many beasts have fallen to me and my axe, but new ones are always on the prowl. Keep your eyes peeled, kid.", 
			_ => "You'd be surprised how effective a single shoulder pad can be.", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = ((object)ButtonText).ToString();
		button2 = ((object)Button2Text).ToString();
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		if (firstButton)
		{
			shopName = "Shop";
		}
		else
		{
			ThoriumUISystem.TrackerUI.ToggleUI(ThoriumUISystem._trackerUserInterface);
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(new Item(ModContent.ItemType<TrackerBoard>(), 1, 0)
		{
			shopCustomPrice = 5,
			shopSpecialCurrency = TrackerCustomCurrency.ID
		}, Array.Empty<Condition>());
		foreach (MonsterContract contract in from c in ContractVault.GetContracts()
			orderby (int)c.Criterion, c.Difficulty
			select c)
		{
			if (contract.CanModifyShop)
			{
				contract.ModifyShop(npcShop);
			}
		}
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		damage = 30;
		knockback = 6f;
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		cooldown = 10;
		randExtraCooldown = 0;
	}

	public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight)
	{
		itemWidth = 42;
		itemHeight = 42;
	}

	public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
	{
		item = ((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/Tracker_Texture", (AssetRequestMode)2).Value;
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
