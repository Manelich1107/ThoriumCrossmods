using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossBoreanStrider;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.BossQueenJellyfish;
using ThoriumMod.Items.BossStarScouter;
using ThoriumMod.Items.BossTheGrandThunderBird;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Items.BossViscount;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.NPCs;
using ThoriumMod.NPCs.BloodMoon;
using ThoriumMod.NPCs.BossBoreanStrider;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.NPCs.BossFallenBeholder;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossLich;
using ThoriumMod.NPCs.BossMini;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossThePrimordials;
using ThoriumMod.NPCs.BossViscount;

namespace ThoriumMod.ModSupport.ModSupportModules;

/// <summary>
/// https://github.com/JavidPack/BossChecklist/wiki
/// </summary>
public class BossChecklistSupport : ModSupportModule
{
	public static readonly Version latestBCAPIVersion = new Version(1, 6);

	public const string PortraitPath = "ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/";

	public BossChecklistSupport()
		: base("BossChecklist")
	{
	}

	public override void PostSetupContent()
	{
		if (base.OtherMod.Version >= latestBCAPIVersion)
		{
			DoBossChecklistSupport_SubmitEntrySpawnItems();
			DoBossChecklistSupport_SubmitEventNPCs();
			DoBossChecklistSupport_LogBosses();
		}
	}

	private void DoBossChecklistSupport_SubmitEntrySpawnItems()
	{
		base.OtherMod.Call(new object[3]
		{
			"SubmitEntrySpawnItems",
			((ModType)this).Mod,
			new Dictionary<string, object> { ["Terraria Plantera"] = ModContent.ItemType<AromaticBulb>() }
		});
	}

	private void DoBossChecklistSupport_SubmitEventNPCs()
	{
		List<int> bloodMoon = new List<int>
		{
			ModContent.NPCType<Abomination>(),
			ModContent.NPCType<BloodDrop>(),
			ModContent.NPCType<BloodMage>(),
			ModContent.NPCType<BloodyWarg>(),
			ModContent.NPCType<FamishedMaggot>(),
			ModContent.NPCType<BurstingMaggot>(),
			ModContent.NPCType<EngorgedEye>(),
			ModContent.NPCType<GraveLimb>(),
			ModContent.NPCType<SeveredLegs>(),
			ModContent.NPCType<SmotheringShade>()
		};
		List<int> goblinArmy = new List<int>
		{
			ModContent.NPCType<GoblinDrummer>(),
			ModContent.NPCType<GoblinTrapper>(),
			ModContent.NPCType<GoblinSpiritGuide>(),
			ModContent.NPCType<ShadowflameRevenant>()
		};
		List<int> pirateInvasion = new List<int> { ModContent.NPCType<SeaShantySinger>() };
		List<int> eclipse = new List<int>
		{
			ModContent.NPCType<LeFantome>(),
			ModContent.NPCType<ScissorStalker>()
		};
		List<int> frostLegion = new List<int> { ModContent.NPCType<SnowSinga>() };
		base.OtherMod.Call(new object[3]
		{
			"SubmitEventNPCs",
			((ModType)this).Mod,
			new Dictionary<string, object>
			{
				["Terraria BloodMoon"] = bloodMoon,
				["Terraria GoblinArmy"] = goblinArmy,
				["Terraria PirateInvasion"] = pirateInvasion,
				["Terraria Eclipse"] = eclipse,
				["Terraria FrostLegion"] = frostLegion
			}
		});
	}

	private static void DrawSingleImage(SpriteBatch spriteBatch, Asset<Texture2D> asset, Rectangle rect, Color color)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = asset.Value;
		Vector2 centered = default(Vector2);
		((Vector2)(ref centered))._002Ector((float)(rect.X + rect.Width / 2 - texture.Width / 2), (float)(rect.Y + rect.Height / 2 - texture.Height / 2));
		spriteBatch.Draw(texture, centered, color);
	}

	private void DoBossChecklistSupport_LogBosses()
	{
		string spawnInfoSuffix = "BossChecklistIntegration.SpawnInfo";
		DoBossChecklistSupport_AddEntry("LogBoss", "TheGrandThunderBird", 0.9f, () => ThoriumWorld.downedTheGrandThunderBird, ModContent.NPCType<TheGrandThunderBird>(), new List<int>
		{
			ModContent.ItemType<TheGrandThunderBirdRelic>(),
			ModContent.ItemType<TheGrandThunderBirdTrophy>(),
			ModContent.ItemType<TheGrandThunderBirdMask>(),
			ModContent.ItemType<AncientStormMask>(),
			ModContent.ItemType<TheGrandThunderBirdMusicBox>(),
			ModContent.ItemType<StormCloud>()
		}, new List<int>
		{
			ModContent.ItemType<GrandFlareGun>(),
			ModContent.ItemType<StormFlare>()
		}, null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/TheGrandThunderBird", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogMiniBoss", "PatchWerk", 2.51f, () => ThoriumWorld.downedPatchWerk, ModContent.NPCType<PatchWerk>(), new List<int>
		{
			ModContent.ItemType<PatchWerkRelic>(),
			ModContent.ItemType<MiniBossMusicBox>(),
			ModContent.ItemType<SuspiciousMoisturizerBottle>()
		}, new List<int>
		{
			ModContent.ItemType<FreshBrain>(),
			4271
		}, null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/PatchWerk", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogBoss", "QueenJellyfish", 3.1f, () => ThoriumWorld.downedQueenJellyfish, ModContent.NPCType<QueenJellyfish>(), new List<int>
		{
			ModContent.ItemType<QueenJellyfishRelic>(),
			ModContent.ItemType<QueenJellyfishTrophy>(),
			ModContent.ItemType<QueenJellyfishMask>(),
			ModContent.ItemType<QueenJellyfishMusicBox>(),
			ModContent.ItemType<DiverPlushie>()
		}, ModContent.ItemType<JellyfishResonator>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/QueenJellyfish", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogBoss", "Viscount", 3.85f, () => ThoriumWorld.downedViscount, ModContent.NPCType<Viscount>(), new List<int>
		{
			ModContent.ItemType<ViscountRelic>(),
			ModContent.ItemType<ViscountTrophy>(),
			ModContent.ItemType<ViscountMask>(),
			ModContent.ItemType<ViscountMusicBox>(),
			ModContent.ItemType<BloodSausage>()
		}, new List<int>
		{
			ModContent.ItemType<UnholyShards>(),
			ModContent.ItemType<GrimPointer>()
		}, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<Viscount>(), spawnInfoSuffix, (Func<string>)null).WithFormatArgs(new object[3] { 5, "ThoriumMod/UnholyShards", "ThoriumMod/GrimPointer" }), delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/Viscount", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogMiniBoss", "CorpseBloom", 3.9f, () => ThoriumWorld.downedBloom, ModContent.NPCType<CorpseBloom>(), new List<int>
		{
			ModContent.ItemType<CorpseBloomRelic>(),
			ModContent.ItemType<MiniBossMusicBox>(),
			ModContent.ItemType<RottenMeat>()
		}, ModContent.ItemType<RottingSpore>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/CorpseBloom", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogMiniBoss", "Illusionist", 5.2f, () => ThoriumWorld.downedIllusionist, ModContent.NPCType<Illusionist>(), new List<int>
		{
			ModContent.ItemType<IllusionistRelic>(),
			ModContent.ItemType<MiniBossMusicBox>(),
			ModContent.ItemType<GlassShard>()
		}, 0, null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/Illusionist", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogBoss", "GraniteEnergyStorm", 6.4f, () => ThoriumWorld.downedGraniteEnergyStorm, ModContent.NPCType<GraniteEnergyStorm>(), new List<int>
		{
			ModContent.ItemType<GraniteEnergyStormRelic>(),
			ModContent.ItemType<GraniteEnergyStormTrophy>(),
			ModContent.ItemType<GraniteEnergyStormMask>(),
			ModContent.ItemType<GraniteEnergyStormMusicBox>(),
			ModContent.ItemType<EnergizedQuadCube>()
		}, ModContent.ItemType<UnstableCore>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/GraniteEnergyStorm", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogBoss", "BuriedChampion", 6.5f, () => ThoriumWorld.downedBuriedChampion, ModContent.NPCType<BuriedChampion>(), new List<int>
		{
			ModContent.ItemType<BuriedChampionRelic>(),
			ModContent.ItemType<BuriedChampionTrophy>(),
			ModContent.ItemType<BuriedChampionMask>(),
			ModContent.ItemType<BuriedChampionMusicBox>(),
			ModContent.ItemType<SwordOfDestiny>()
		}, ModContent.ItemType<AncientBlade>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/BuriedChampion", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogBoss", "StarScouter", 6.9f, () => ThoriumWorld.downedStarScouter, ModContent.NPCType<StarScouter>(), new List<int>
		{
			ModContent.ItemType<StarScouterRelic>(),
			ModContent.ItemType<StarScouterTrophy>(),
			ModContent.ItemType<StarScouterMask>(),
			ModContent.ItemType<StarScouterMusicBox>(),
			ModContent.ItemType<AlienResearchNotes>()
		}, ModContent.ItemType<StarCaller>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/StarScouter", (AssetRequestMode)2), rect, color);
		});
		DoBossChecklistSupport_AddEntry("LogBoss", "BoreanStrider", 7.2f, () => ThoriumWorld.downedBoreanStrider, new List<int>
		{
			ModContent.NPCType<BoreanStrider>(),
			ModContent.NPCType<BoreanStriderPopped>()
		}, new List<int>
		{
			ModContent.ItemType<BoreanStriderRelic>(),
			ModContent.ItemType<BoreanStriderTrophy>(),
			ModContent.ItemType<BoreanStriderMask>(),
			ModContent.ItemType<BoreanStriderMusicBox>(),
			ModContent.ItemType<FrozenBalloon>()
		}, ModContent.ItemType<StriderTear>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/BoreanStrider", (AssetRequestMode)2), rect, color);
		}, ((ModNPC)ModContent.GetInstance<BoreanStrider>()).BossHeadTexture);
		DoBossChecklistSupport_AddEntry("LogBoss", "FallenBeholder", 7.8f, () => ThoriumWorld.downedFallenBeholder, new List<int>
		{
			ModContent.NPCType<FallenBeholder>(),
			ModContent.NPCType<FallenBeholder2>()
		}, new List<int>
		{
			ModContent.ItemType<FallenBeholderRelic>(),
			ModContent.ItemType<FallenBeholderTrophy>(),
			ModContent.ItemType<FallenBeholderMask>(),
			ModContent.ItemType<FallenBeholderMusicBox>(),
			ModContent.ItemType<TentacleBall>()
		}, ModContent.ItemType<VoidLens>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/FallenBeholder", (AssetRequestMode)2), rect, color);
		}, ((ModNPC)ModContent.GetInstance<FallenBeholder>()).BossHeadTexture);
		DoBossChecklistSupport_AddEntry("LogBoss", "Lich", 11.6f, () => ThoriumWorld.downedLich, new List<int>
		{
			ModContent.NPCType<Lich>(),
			ModContent.NPCType<LichHeadless>()
		}, new List<int>
		{
			ModContent.ItemType<LichRelic>(),
			ModContent.ItemType<LichTrophy>(),
			ModContent.ItemType<LichMask>(),
			ModContent.ItemType<LichMusicBox>(),
			ModContent.ItemType<DiscardedCloth>()
		}, 1725, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<Lich>(), spawnInfoSuffix, (Func<string>)null).WithFormatArgs(new object[2] { 30, "Pumpkin" }), delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/Lich", (AssetRequestMode)2), rect, color);
		}, ((ModNPC)ModContent.GetInstance<Lich>()).BossHeadTexture);
		DoBossChecklistSupport_AddEntry("LogBoss", "ForgottenOne", 13.8f, () => ThoriumWorld.downedForgottenOne, new List<int>
		{
			ModContent.NPCType<ForgottenOne>(),
			ModContent.NPCType<ForgottenOneCracked>(),
			ModContent.NPCType<ForgottenOneReleased>()
		}, new List<int>
		{
			ModContent.ItemType<ForgottenOneRelic>(),
			ModContent.ItemType<ForgottenOneTrophy>(),
			ModContent.ItemType<ForgottenOneMask>(),
			ModContent.ItemType<ForgottenOneMusicBox>(),
			ModContent.ItemType<WhisperingShell>()
		}, ModContent.ItemType<AbyssalShadow>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/ForgottenOne", (AssetRequestMode)2), rect, color);
		}, ((ModNPC)ModContent.GetInstance<ForgottenOne>()).BossHeadTexture);
		DoBossChecklistSupport_AddEntry("LogBoss", "ThePrimordials", 19.5f, () => ThoriumWorld.downedThePrimordials, new List<int>
		{
			ModContent.NPCType<DreamEater>(),
			ModContent.NPCType<SlagFury>(),
			ModContent.NPCType<Omnicide>(),
			ModContent.NPCType<Aquaius>()
		}, new List<int>
		{
			ModContent.ItemType<ThePrimordialsRelic>(),
			ModContent.ItemType<ThePrimordialsTrophy>(),
			ModContent.ItemType<SlagMask>(),
			ModContent.ItemType<OmniMask>(),
			ModContent.ItemType<AquaMask>(),
			ModContent.ItemType<ThePrimordialsMusicBox>(),
			ModContent.ItemType<DoomSayersPenny>()
		}, ModContent.ItemType<DoomSayersCoin>(), null, delegate(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			DrawSingleImage(spriteBatch, ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/BossChecklistPortraits/ThePrimordials", (AssetRequestMode)2), rect, color);
		});
	}

	private void DoBossChecklistSupport_AddEntry(string message, string internalName, float weight, Func<bool> downed, int bossType, List<int> collectibles, int summonItemType, LocalizedText spawnInfoOverride = null, Action<SpriteBatch, Rectangle, Color> customPortrait = null, string overrideHeadTexture = null)
	{
		DoBossChecklistSupport_AddEntry(message, internalName, weight, downed, new List<int> { bossType }, collectibles, new List<int> { summonItemType }, spawnInfoOverride, customPortrait, overrideHeadTexture);
	}

	private void DoBossChecklistSupport_AddEntry(string message, string internalName, float weight, Func<bool> downed, List<int> bossTypes, List<int> collectibles, int summonItemType, LocalizedText spawnInfoOverride = null, Action<SpriteBatch, Rectangle, Color> customPortrait = null, string overrideHeadTexture = null)
	{
		DoBossChecklistSupport_AddEntry(message, internalName, weight, downed, bossTypes, collectibles, new List<int> { summonItemType }, spawnInfoOverride, customPortrait, overrideHeadTexture);
	}

	private void DoBossChecklistSupport_AddEntry(string message, string internalName, float weight, Func<bool> downed, int bossType, List<int> collectibles, List<int> summonItemTypes, LocalizedText spawnInfoOverride = null, Action<SpriteBatch, Rectangle, Color> customPortrait = null, string overrideHeadTexture = null)
	{
		DoBossChecklistSupport_AddEntry(message, internalName, weight, downed, new List<int> { bossType }, collectibles, summonItemTypes, spawnInfoOverride, customPortrait, overrideHeadTexture);
	}

	private void DoBossChecklistSupport_AddEntry(string message, string internalName, float weight, Func<bool> downed, List<int> bossTypes, List<int> collectibles, List<int> summonItemTypes, LocalizedText spawnInfoOverride = null, Action<SpriteBatch, Rectangle, Color> customPortrait = null, string overrideHeadTexture = null)
	{
		Dictionary<string, object> bonusData = new Dictionary<string, object>
		{
			["spawnItems"] = summonItemTypes,
			["collectibles"] = collectibles
		};
		if (spawnInfoOverride != null)
		{
			bonusData["spawnInfo"] = spawnInfoOverride;
		}
		if (customPortrait != null)
		{
			bonusData["customPortrait"] = customPortrait;
		}
		if (overrideHeadTexture != null)
		{
			bonusData["overrideHeadTextures"] = overrideHeadTexture;
		}
		base.OtherMod.Call(new object[7]
		{
			message,
			((ModType)this).Mod,
			internalName,
			weight,
			downed,
			bossTypes,
			bonusData
		});
	}
}
