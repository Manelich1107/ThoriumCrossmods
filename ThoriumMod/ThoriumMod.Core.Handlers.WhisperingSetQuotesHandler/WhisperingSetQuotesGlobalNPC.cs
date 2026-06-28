using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.EmoteBubbles;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.NPCs.BossBoreanStrider;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.NPCs.BossFallenBeholder;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossLich;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossThePrimordials;
using ThoriumMod.NPCs.BossViscount;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.Handlers.WhisperingSetQuotesHandler;

public class WhisperingSetQuotesGlobalNPC : GlobalNPC
{
	private static int TypeRunning;

	private static Dictionary<int, WhisperingSetQuote> Quotes { get; set; }

	private static Dictionary<int, WhisperingSetQuote> FallbackQuotes { get; set; }

	private static LocalizedText GetQuoteText(string name)
	{
		string commonKey = "SetBonusQuotes.";
		return ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<WhisperingHood>(), commonKey + name, (Func<string>)null);
	}

	private static LocalizedText GetFallbackQuoteText(string name)
	{
		string commonKey = "SetBonusFallbackQuotes.";
		return ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<WhisperingHood>(), commonKey + name, (Func<string>)null);
	}

	private static void RegisterQuote(Func<NPC, bool> predicate, LocalizedText text, bool fallback = false)
	{
		WhisperingSetQuote quote = new WhisperingSetQuote(predicate, text);
		if (fallback)
		{
			FallbackQuotes[TypeRunning++] = quote;
		}
		else
		{
			Quotes[TypeRunning++] = quote;
		}
	}

	public override void SetStaticDefaults()
	{
		Quotes = new Dictionary<int, WhisperingSetQuote>();
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<TheGrandThunderBird>(), GetQuoteText("TheGrandThunderBird"));
		RegisterQuote((NPC npc) => npc.type == 50, GetQuoteText("KingSlime"));
		RegisterQuote((NPC npc) => npc.type == 4, GetQuoteText("EyeofCthulhu"));
		RegisterQuote((NPC npc) => npc.boss && (npc.type == 13 || npc.type == 14 || npc.type == 15), GetQuoteText("EaterofWorlds"));
		RegisterQuote((NPC npc) => npc.type == 266, GetQuoteText("BrainofCthulhu"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<QueenJellyfish>(), GetQuoteText("QueenJellyfish"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<Viscount>(), GetQuoteText("Viscount"));
		RegisterQuote((NPC npc) => npc.type == 222, GetQuoteText("QueenBee"));
		RegisterQuote((NPC npc) => npc.type == 668, GetQuoteText("Deerclops"));
		RegisterQuote((NPC npc) => npc.type == 35, GetQuoteText("Skeletron"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<GraniteEnergyStorm>(), GetQuoteText("GraniteEnergyStorm"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<BuriedChampion>(), GetQuoteText("BuriedChampion"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<StarScouter>(), GetQuoteText("StarScouter"));
		RegisterQuote((NPC npc) => npc.type == 113 || npc.type == 114, GetQuoteText("WallofFlesh"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<FallenBeholder>() || npc.type == ModContent.NPCType<FallenBeholder2>(), GetQuoteText("FallenBeholder"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<BoreanStrider>() || npc.type == ModContent.NPCType<BoreanStriderPopped>(), GetQuoteText("BoreanStrider"));
		RegisterQuote((NPC npc) => npc.type == 657, GetQuoteText("QueenSlime"));
		RegisterQuote((NPC npc) => npc.type == 127, GetQuoteText("SkeletronPrime"));
		RegisterQuote((NPC npc) => npc.type == 134 || npc.type == 135 || npc.type == 136, GetQuoteText("TheDestroyer"));
		RegisterQuote((NPC npc) => (npc.type == 125 && !NPC.AnyNPCs(126)) || (npc.type == 126 && !NPC.AnyNPCs(125)), GetQuoteText("TheTwins"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<Lich>() || npc.type == ModContent.NPCType<LichHeadless>(), GetQuoteText("Lich"));
		RegisterQuote((NPC npc) => npc.type == 262, GetQuoteText("Plantera"));
		RegisterQuote((NPC npc) => npc.type == 245, GetQuoteText("Golem"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<ForgottenOne>() || npc.type == ModContent.NPCType<ForgottenOneCracked>() || npc.type == ModContent.NPCType<ForgottenOneReleased>(), GetQuoteText("ForgottenOne"));
		RegisterQuote((NPC npc) => npc.type == 395, GetQuoteText("MartianSaucer"));
		RegisterQuote((NPC npc) => npc.type == 636, GetQuoteText("EmpressofLight"));
		RegisterQuote((NPC npc) => npc.type == 370, GetQuoteText("DukeFishron"));
		RegisterQuote((NPC npc) => npc.type == 439, GetQuoteText("Cultist"));
		RegisterQuote((NPC npc) => npc.type == 398, GetQuoteText("MoonLord"));
		RegisterQuote((NPC npc) => npc.type == ModContent.NPCType<DreamEater>(), GetQuoteText("DreamEater"));
		TypeRunning = 0;
		FallbackQuotes = new Dictionary<int, WhisperingSetQuote>();
		RegisterQuote(null, GetFallbackQuoteText("0"), fallback: true);
		RegisterQuote(null, GetFallbackQuoteText("1"), fallback: true);
		TypeRunning = 0;
	}

	public override void Unload()
	{
		Quotes = null;
		FallbackQuotes = null;
		TypeRunning = 0;
	}

	public override void OnKill(NPC npc)
	{
		for (int i = 0; i < npc.playerInteraction.Length; i++)
		{
			if (!npc.playerInteraction[i])
			{
				continue;
			}
			Player player = Main.player[i];
			if (!((Entity)player).active || player.dead || !player.GetThoriumPlayer().whisperingSet)
			{
				continue;
			}
			(int, bool)? pickedQuoteInfo = null;
			foreach (KeyValuePair<int, WhisperingSetQuote> pair in Quotes)
			{
				if (pair.Value.IsMet(npc))
				{
					pickedQuoteInfo = (pair.Key, false);
					break;
				}
			}
			(int, bool)? tuple = pickedQuoteInfo;
			if (!tuple.HasValue)
			{
				pickedQuoteInfo = (npc.boss ? new(int, bool)?((Utils.Next<int>(Main.rand, (IList<int>)FallbackQuotes.Keys.ToList()), true)) : (((int, bool)?)null));
			}
			if (pickedQuoteInfo.HasValue)
			{
				int type = pickedQuoteInfo.Value.Item1;
				bool fallback = pickedQuoteInfo.Value.Item2;
				if (TryGetQuote(pickedQuoteInfo.Value.Item1, pickedQuoteInfo.Value.Item2, out var _))
				{
					Create(player, type, fallback);
				}
			}
		}
	}

	public static int GetEmoteDuration(int duration)
	{
		return duration + 30;
	}

	public static void Create(Player player, int type, bool fallback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 pos = ((Entity)player).Top - Vector2.UnitY * 26f;
		Vector2 vel = default(Vector2);
		((Vector2)(ref vel))._002Ector(Utils.NextFloat(Main.rand, 2f, 4f) * (float)((Entity)player).direction, Utils.NextFloat(Main.rand, -3.5f, -2f));
		SpawnPopupText(type, fallback, pos, vel, out var duration);
		PlaySound(pos);
		if (Main.netMode == 2)
		{
			ThoriumNetHandler.WhisperingSetMessageSend(pos, vel, type, fallback);
		}
		EmoteBubble.NewBubble(ModContent.EmoteBubbleType<WhisperingSetEmote>(), new WorldUIAnchor((Entity)(object)player), GetEmoteDuration(duration));
	}

	public static void SpawnPopupText(int type, bool fallback, Vector2 position, Vector2 velocity, out int duration)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		duration = 0;
		if (TryGetQuote(type, fallback, out var quote))
		{
			string text = ((object)quote.Text).ToString();
			float seconds = Utils.Clamp<float>((float)text.Length / 7.5f, 2f, 4f);
			duration = (int)(seconds * 60f);
			if (Main.netMode != 2)
			{
				PopupText.NewText(new AdvancedPopupRequest
				{
					Text = text,
					DurationInFrames = duration,
					Velocity = velocity,
					Color = new Color(115, 50, 255)
				}, position);
			}
		}
	}

	public static void PlaySound(Vector2 position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = SoundID.Item176;
		val = ((SoundStyle)(ref val)).WithVolumeScale(2.5f);
		SoundEngine.PlaySound(ref val, (Vector2?)position, (SoundUpdateCallback)null);
	}

	private static bool TryGetQuote(int type, bool fallback, out WhisperingSetQuote quote)
	{
		if (!fallback)
		{
			return Quotes.TryGetValue(type, out quote);
		}
		return FallbackQuotes.TryGetValue(type, out quote);
	}
}
