using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.SlainBossHandler;
using ThoriumMod.Core.Handlers.WhisperingSetQuotesHandler;
using ThoriumMod.EmoteBubbles;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.NPCs.BossMini;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossThePrimordials;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod;

internal class ThoriumNetHandler
{
	private static Dictionary<MPMessageType, Action<BinaryReader, int>> _packetActions;

	private static ModPacket GetPacket(int capacity = 256)
	{
		return ((Mod)ThoriumMod.mod).GetPacket(capacity);
	}

	public static void Load()
	{
		_packetActions = new Dictionary<MPMessageType, Action<BinaryReader, int>>
		{
			{
				MPMessageType.ToggleGemLock,
				ToggleGemLockAction
			},
			{
				MPMessageType.TripWireGemLock,
				TripWireGemLockAction
			},
			{
				MPMessageType.TriggerTrappedChest,
				TriggerTrappedChestAction
			},
			{
				MPMessageType.StartSandstorm,
				StartSandStormAction
			},
			{
				MPMessageType.ToggleRain,
				ToggleRainAction
			},
			{
				MPMessageType.ThoriumTeleport,
				ThoriumTeleportAction
			},
			{
				MPMessageType.RequestTeleport,
				RequestTeleportAction
			},
			{
				MPMessageType.SyncNPCAI,
				SyncNPCAIAction
			},
			{
				MPMessageType.SyncThunderBirdMeleeHit,
				SyncThunderBirdMeleeHitAction
			},
			{
				MPMessageType.SyncCorpseBloomMeleeHit,
				SyncCorpseBloomMeleeHitAction
			},
			{
				MPMessageType.RequestNPCVelocity,
				RequestNPCVelocityAction
			},
			{
				MPMessageType.RequestNPCDespawn,
				RequestNPCDespawnAction
			},
			{
				MPMessageType.RequestNPCSpawn,
				RequestNPCSpawnAction
			},
			{
				MPMessageType.NPCHeal,
				NPCHealAction
			},
			{
				MPMessageType.NPCApplyDigester,
				NPCApplyDigesterAction
			},
			{
				MPMessageType.NPCConsumeDigester,
				NPCConsumeDigesterAction
			},
			{
				MPMessageType.NPCSetHolyGlareMode,
				NPCSetHolyGlareModeAction
			},
			{
				MPMessageType.NPCSetHexingTalismanTime,
				NPCSetHexingTalismanTimeAction
			},
			{
				MPMessageType.NPCSetNightShadeTime,
				NPCSetNightShadeTimeAction
			},
			{
				MPMessageType.NPCSetMagmaLocketTime,
				NPCSetMagmaLocketTimeAction
			},
			{
				MPMessageType.NPCSetDarkIntentTime,
				NPCSetDarkIntentTimeAction
			},
			{
				MPMessageType.NPCApplySwampRotStack,
				NPCApplySwampRotStackAction
			},
			{
				MPMessageType.NPCApplySchmelzeStack,
				NPCApplySchmelzeStackAction
			},
			{
				MPMessageType.NPCApplySpearmintStack,
				NPCApplySpearmintStackAction
			},
			{
				MPMessageType.SyncToggleSeason,
				SyncToggleSeasonAction
			},
			{
				MPMessageType.SlainBoss,
				SlainBossAction
			},
			{
				MPMessageType.SyncSlainBossPlayer,
				SyncSlainBossPlayerAction
			},
			{
				MPMessageType.SyncThoriumPlayer,
				ThoriumPlayer.SyncThoriumPlayerAction
			},
			{
				MPMessageType.SyncInspiration,
				SyncInspirationAction
			},
			{
				MPMessageType.SyncCyberBard,
				SyncCyberBardAction
			},
			{
				MPMessageType.SyncShieldChange,
				SyncShieldChangeAction
			},
			{
				MPMessageType.SyncBirdFeederSeedToggleState,
				SyncBirdFeederSeedToggleStateAction
			},
			{
				MPMessageType.SyncTerrariumFocus,
				SyncTerrariumFocusAction
			},
			{
				MPMessageType.SyncHealerCard,
				SyncHealerCardAction
			},
			{
				MPMessageType.SyncMouse,
				SyncMouseAction
			},
			{
				MPMessageType.SyncMouseResetTimeout,
				SyncMouseResetTimeoutAction
			},
			{
				MPMessageType.SetDifficulty,
				SetDifficultyAction
			},
			{
				MPMessageType.TransformationDodge,
				TransformationDodgeAction
			},
			{
				MPMessageType.DemonBloodBreastplateDodge,
				DemonBloodBreastplateDodgeAction
			},
			{
				MPMessageType.AirStrikeShieldDodge,
				AirStrikeShieldDodgeAction
			},
			{
				MPMessageType.CapeoftheSurvivorDodge,
				CapeoftheSurvivorDodgeAction
			},
			{
				MPMessageType.ResonatorsArmDodge,
				ResonatorsArmDodgeAction
			},
			{
				MPMessageType.OceansBufferDodge,
				OceansBufferDodgeAction
			},
			{
				MPMessageType.ConduitArmorDodge,
				ConduitArmorDodgeAction
			},
			{
				MPMessageType.BubbleBulwarkWandDodge,
				BubbleBulwarkWandDodgeAction
			},
			{
				MPMessageType.SetOutOfCombatTimer,
				SetOutOfCombatTimerAction
			},
			{
				MPMessageType.SetMoltenStompTimer,
				SetMoltenStompTimerAction
			},
			{
				MPMessageType.SetWitchDashTimer,
				SetWitchDashTimerAction
			},
			{
				MPMessageType.SetBlizzardDashTimer,
				SetBlizzardDashTimerAction
			},
			{
				MPMessageType.SetFamiliarRally,
				SetFamiliarRallyAction
			},
			{
				MPMessageType.ShockAbsorber,
				ShockAbsorberAction
			},
			{
				MPMessageType.LastHitNPC,
				LastHitNPCAction
			},
			{
				MPMessageType.ApplyInteractionNearbyNPCs,
				ApplyInteractionNearbyNPCsAction
			},
			{
				MPMessageType.RequestUpdateCook,
				RequestUpdateCookAction
			},
			{
				MPMessageType.PlayInstrument,
				PlayInstrumentAction
			},
			{
				MPMessageType.PlayInstrumentEmpowerment,
				PlayInstrumentEmpowermentAction
			},
			{
				MPMessageType.InspirationEffect,
				InspirationEffectAction
			},
			{
				MPMessageType.SyncEmpowerment,
				SyncEmpowermentAction
			},
			{
				MPMessageType.ApplyEmpowerments,
				ApplyEmpowermentsAction
			},
			{
				MPMessageType.OnHitEmpowerments,
				OnHitEmpowermentsAction
			},
			{
				MPMessageType.RequestProjectileSpawn,
				RequestProjectileSpawnAction
			},
			{
				MPMessageType.RequestProjectileDespawn,
				RequestProjectileDespawnAction
			},
			{
				MPMessageType.ProjectileHitNPC,
				ProjectileHitNPCAction
			},
			{
				MPMessageType.ItemHitNPC,
				ItemHitNPCAction
			},
			{
				MPMessageType.PlayerSetImmune,
				PlayerSetImmuneAction
			},
			{
				MPMessageType.PlayerApplyDreamEaterBuff,
				PlayerApplyDreamEaterBuffAction
			},
			{
				MPMessageType.LifeRecoveryEffect,
				LifeRecoveryEffectAction
			},
			{
				MPMessageType.CoralSetTransfer,
				CoralSetTransferAction
			},
			{
				MPMessageType.ScytheofUndoingTransformStart,
				ScytheofUndoingTransformStartAction
			},
			{
				MPMessageType.PocketTarget,
				PocketTargetAction
			},
			{
				MPMessageType.SacredChargeTarget,
				SacredChargeTargetAction
			},
			{
				MPMessageType.PVPBuff,
				PVPBuffAction
			},
			{
				MPMessageType.PlaySound,
				PlaySoundAction
			},
			{
				MPMessageType.CombatText,
				CombatTextAction
			},
			{
				MPMessageType.SyncTileEntity,
				SyncTileEntityAction
			},
			{
				MPMessageType.BirdFeederSpawnBird,
				BirdFeederSpawnBirdAction
			},
			{
				MPMessageType.ScytheofUndoingMessage,
				ScytheofUndoingMessageAction
			},
			{
				MPMessageType.WhisperingSetMessage,
				WhisperingSetMessageAction
			},
			{
				MPMessageType.TentacleArmDamage,
				TentacleArmDamageAction
			}
		};
	}

	public static void Unload()
	{
		_packetActions = null;
	}

	public static void HandlePacket(BinaryReader reader, int fromWho)
	{
		MPMessageType messageType = (MPMessageType)reader.ReadByte();
		if (_packetActions != null && _packetActions.ContainsKey(messageType))
		{
			_packetActions[messageType](reader, fromWho);
		}
	}

	private static void ToggleGemLockAction(BinaryReader reader, int fromWho)
	{
		GemLockTile.Toggle(reader.ReadInt16(), reader.ReadInt16(), reader.ReadBoolean());
	}

	private static void TripWireGemLockAction(BinaryReader reader, int fromWho)
	{
		GemLockTile.TripWire(reader.ReadInt16(), reader.ReadInt16());
	}

	public static void TriggerTrappedChestSend(int left, int top, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)2);
		((BinaryWriter)(object)packet).Write((short)left);
		((BinaryWriter)(object)packet).Write((short)top);
		packet.Send(toWho, fromWho);
	}

	private static void TriggerTrappedChestAction(BinaryReader reader, int fromWho)
	{
		int left = reader.ReadInt16();
		int top = reader.ReadInt16();
		Wiring.SetCurrentUser(fromWho);
		TrappedChests.Trigger(left, top);
		Wiring.SetCurrentUser(-1);
		if (Main.netMode == 2)
		{
			TriggerTrappedChestSend(left, top, -1, fromWho);
		}
	}

	public static void StartSandStormSend()
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)3);
		packet.Send(-1, -1);
	}

	private static void StartSandStormAction(BinaryReader reader, int fromWho)
	{
		if (Main.netMode != 1)
		{
			Main.windSpeedCurrent = (Main.windSpeedTarget = (float)Math.Sign(Main.windSpeedCurrent) * 0.8f);
			Sandstorm.StartSandstorm();
		}
	}

	private static void ToggleRainAction(BinaryReader reader, int fromWho)
	{
		RainStone.ToggleRain();
	}

	public static void ToggleRainSend()
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)4);
		packet.Send(-1, -1);
	}

	private static void ThoriumTeleportAction(BinaryReader reader, int fromWho)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		byte whoAmI = reader.ReadByte();
		Vector2 position = Utils.ReadVector2(reader);
		byte tpTypeByte = reader.ReadByte();
		ThoriumTeleportType tpType = ThoriumTeleportType.None;
		if (Enum.IsDefined(typeof(ThoriumTeleportType), tpTypeByte))
		{
			tpType = (ThoriumTeleportType)tpTypeByte;
		}
		Main.player[whoAmI].DoSpecialTeleport(position, tpType);
		if (Main.netMode == 2)
		{
			RemoteClient.CheckSection((int)whoAmI, position, 1);
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)5);
			((BinaryWriter)(object)packet).Write(whoAmI);
			Utils.WriteVector2((BinaryWriter)(object)packet, position);
			((BinaryWriter)(object)packet).Write(tpTypeByte);
			int fromPlayer = -1;
			if (ThoriumTeleportTypeHelper.IsGameplayTeleport(tpType))
			{
				fromPlayer = whoAmI;
			}
			packet.Send(-1, fromPlayer);
		}
	}

	/// <summary>
	/// Use for requesting a teleport when the client can/does not know the location.
	/// </summary>
	/// <param name="player">The player to be teleported.</param>
	/// <param name="tpType">The teleport type.</param>
	public static void RequestTeleportSend(Player player, ThoriumTeleportType tpType)
	{
		if (Main.netMode != 2)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)6);
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			((BinaryWriter)(object)packet).Write((byte)tpType);
			packet.Send(-1, -1);
		}
	}

	private static void RequestTeleportAction(BinaryReader reader, int fromWho)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		byte whoAmI = reader.ReadByte();
		byte tpTypeByte = reader.ReadByte();
		ThoriumTeleportType tpType = ThoriumTeleportType.None;
		if (Enum.IsDefined(typeof(ThoriumTeleportType), tpTypeByte))
		{
			tpType = (ThoriumTeleportType)tpTypeByte;
		}
		Player player = Main.player[whoAmI];
		if (Main.netMode != 2)
		{
			return;
		}
		Vector2 position = default(Vector2);
		switch (tpType)
		{
		case ThoriumTeleportType.MagicMirror:
			position = player.GetSpawnPosition(toWorldCentered: true);
			break;
		case ThoriumTeleportType.TheseusThread:
			((Vector2)(ref position))._002Ector((float)(Main.dungeonX * 16 + 8), (float)(Main.dungeonY * 16 - ((Entity)player).height / 2));
			break;
		case ThoriumTeleportType.JungleTemple:
			position = ThoriumTeleportTypeHelper.GetJungleTempleTeleportLocation(player);
			break;
		}
		if (position != default(Vector2))
		{
			player.DoSpecialTeleport(position, tpType);
			if (Main.netMode == 2)
			{
				RemoteClient.CheckSection((int)whoAmI, position, 1);
			}
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)5);
			((BinaryWriter)(object)packet).Write(whoAmI);
			Utils.WriteVector2((BinaryWriter)(object)packet, position);
			((BinaryWriter)(object)packet).Write((byte)tpType);
			packet.Send(-1, -1);
		}
	}

	private static void SyncNPCAIAction(BinaryReader reader, int fromWho)
	{
		if (NPCAIFromPacket(reader, out var npc) && Main.netMode == 2)
		{
			NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// This is a very general packet if you do not have any special variables to send
	/// </summary>
	public static void SyncNPCAISend(NPC npc, float ai0 = 0f, bool has0 = false, float ai1 = 0f, bool has1 = false, float ai2 = 0f, bool has2 = false, float ai3 = 0f, bool has3 = false)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)9);
		NPCAIToPacket(packet, npc, ai0, has0, ai1, has1, ai2, has2, ai3, has3);
		packet.Send(-1, -1);
	}

	private static void RequestNPCVelocityAction(BinaryReader reader, int fromWho)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		sbyte x = reader.ReadSByte();
		sbyte y = reader.ReadSByte();
		if (num && Main.netMode == 2)
		{
			npc.AddVelocity(new Vector2((float)x, (float)y));
		}
	}

	public static void RequestNPCVelocitySend(NPC npc, Vector2 velocity)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)12);
		NPCAIToPacket(packet, npc);
		sbyte x = (sbyte)Utils.Clamp<float>(velocity.X, -128f, 127f);
		sbyte y = (sbyte)Utils.Clamp<float>(velocity.Y, -128f, 127f);
		((BinaryWriter)(object)packet).Write(x);
		((BinaryWriter)(object)packet).Write(y);
		packet.Send(-1, -1);
	}

	private static void SyncThunderBirdMeleeHitAction(BinaryReader reader, int fromWho)
	{
		if (NPCAIFromPacket(reader, out var npc) && Main.netMode == 2)
		{
			NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public static void SyncThunderBirdMeleeHitSend(NPC npc, float ai0, float ai2)
	{
		if (npc.type == ModContent.NPCType<TheGrandThunderBird>())
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)10);
			NPCAIToPacket(packet, npc, ai0, has0: true, 0f, has1: false, ai2, has2: true);
			packet.Send(-1, -1);
		}
	}

	private static void SyncCorpseBloomMeleeHitAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte counter = reader.ReadByte();
		bool stalled = reader.ReadBoolean();
		if (num)
		{
			if (npc.type == ModContent.NPCType<CorpseBloom>() && npc.ModNPC is CorpseBloom corpse)
			{
				corpse.counter = counter;
				corpse.stalled = stalled;
			}
			if (Main.netMode == 2)
			{
				NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public static void SyncCorpseBloomMeleeHitSend(NPC npc, float ai0, float ai1, float ai3, byte counter, bool stalled)
	{
		if (npc.type == ModContent.NPCType<CorpseBloom>())
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)11);
			NPCAIToPacket(packet, npc, ai0, has0: true, ai1, has1: true, 0f, has2: false, ai3, has3: true);
			((BinaryWriter)(object)packet).Write(counter);
			((BinaryWriter)(object)packet).Write(stalled);
			packet.Send(-1, -1);
		}
	}

	private static void RequestNPCDespawnAction(BinaryReader reader, int fromWho)
	{
		if (NPCAIFromPacket(reader, out var npc) && Main.netMode == 2)
		{
			npc.Despawn();
		}
	}

	public static void RequestNPCDespawnSend(NPC npc)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)13);
		NPCAIToPacket(packet, npc);
		packet.Send(-1, -1);
	}

	private static void RequestNPCSpawnAction(BinaryReader reader, int fromWho)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Vector2 position = Utils.ReadVector2(reader);
		int type = reader.Read7BitEncodedInt();
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		bool num = ((BitsByte)(ref bits))[0];
		bool has1 = ((BitsByte)(ref bits))[1];
		bool has2 = ((BitsByte)(ref bits))[2];
		bool has3 = ((BitsByte)(ref bits))[3];
		float ai0 = 0f;
		float ai1 = 0f;
		float ai2 = 0f;
		float ai3 = 0f;
		if (num)
		{
			ai0 = reader.ReadSingle();
		}
		if (has1)
		{
			ai1 = reader.ReadSingle();
		}
		if (has2)
		{
			ai2 = reader.ReadSingle();
		}
		if (has3)
		{
			ai3 = reader.ReadSingle();
		}
		if (Main.netMode == 2)
		{
			NPCHelper.Spawn(position, type, ai0, ai1, ai2, ai3);
		}
	}

	public static void RequestNPCSpawnSend(Vector2 position, int type, float ai0 = 0f, bool has0 = false, float ai1 = 0f, bool has1 = false, float ai2 = 0f, bool has2 = false, float ai3 = 0f, bool has3 = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)14);
		Utils.WriteVector2((BinaryWriter)(object)packet, position);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(type);
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))._002Ector(has0, has1, has2, has3, false, false, false, false);
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(bits));
		if (has0)
		{
			((BinaryWriter)(object)packet).Write(ai0);
		}
		if (has1)
		{
			((BinaryWriter)(object)packet).Write(ai1);
		}
		if (has2)
		{
			((BinaryWriter)(object)packet).Write(ai2);
		}
		if (has3)
		{
			((BinaryWriter)(object)packet).Write(ai3);
		}
		packet.Send(-1, -1);
	}

	/// <summary>
	/// Method used by other packets for boilerplate reduction. Validates the NPC and assigns ai values. Returns true if the NPC is successfully received and identified
	/// </summary>
	private static bool NPCAIFromPacket(BinaryReader reader, out NPC npc)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		byte whoAmI = reader.ReadByte();
		int type = reader.Read7BitEncodedInt();
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		bool has0 = ((BitsByte)(ref bits))[0];
		bool has1 = ((BitsByte)(ref bits))[1];
		bool has2 = ((BitsByte)(ref bits))[2];
		bool has3 = ((BitsByte)(ref bits))[3];
		float ai0 = 0f;
		float ai1 = 0f;
		float ai2 = 0f;
		float ai3 = 0f;
		if (has0)
		{
			ai0 = reader.ReadSingle();
		}
		if (has1)
		{
			ai1 = reader.ReadSingle();
		}
		if (has2)
		{
			ai2 = reader.ReadSingle();
		}
		if (has3)
		{
			ai3 = reader.ReadSingle();
		}
		if (whoAmI >= Main.maxNPCs || !((Entity)Main.npc[whoAmI]).active || type != Main.npc[whoAmI].type)
		{
			npc = null;
			return false;
		}
		npc = Main.npc[whoAmI];
		if (has0)
		{
			npc.ai[0] = ai0;
		}
		if (has1)
		{
			npc.ai[1] = ai1;
		}
		if (has2)
		{
			npc.ai[2] = ai2;
		}
		if (has3)
		{
			npc.ai[3] = ai3;
		}
		return true;
	}

	/// <summary>
	/// Method used by other packets for boilerplate reduction. YOU HAVE TO WRITE A MESSAGE TYPE BEFORE CALLING THIS METHOD, THEN SEND THE PACKET.
	/// </summary>
	private static void NPCAIToPacket(ModPacket packet, NPC npc, float ai0 = 0f, bool has0 = false, float ai1 = 0f, bool has1 = false, float ai2 = 0f, bool has2 = false, float ai3 = 0f, bool has3 = false)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((BinaryWriter)(object)packet).Write((byte)((Entity)npc).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(npc.type);
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))._002Ector(has0, has1, has2, has3, false, false, false, false);
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(bits));
		if (has0)
		{
			((BinaryWriter)(object)packet).Write(ai0);
		}
		if (has1)
		{
			((BinaryWriter)(object)packet).Write(ai1);
		}
		if (has2)
		{
			((BinaryWriter)(object)packet).Write(ai2);
		}
		if (has3)
		{
			((BinaryWriter)(object)packet).Write(ai3);
		}
	}

	private static void SyncToggleSeasonAction(BinaryReader reader, int fromWho)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		ThoriumWorld.thoriumXMas = ((BitsByte)(ref flags))[0];
		ThoriumWorld.thoriumHalloween = ((BitsByte)(ref flags))[1];
		if (Main.netMode == 2)
		{
			SendSeasons(ThoriumWorld.thoriumXMas, ThoriumWorld.thoriumHalloween);
		}
	}

	public static void SendSeasons(bool xMas, bool halloween, int toWho = -1, int fromWho = -1)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)26);
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(new BitsByte(xMas, halloween, false, false, false, false, false, false)));
		packet.Send(toWho, fromWho);
	}

	public static void NPCHealSend(NPC npc, int heal, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)15);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(heal);
		packet.Send(fromWho, toWho);
	}

	private static void NPCHealAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		int heal = reader.Read7BitEncodedInt();
		if (num)
		{
			bool broadcast = Main.netMode == 2;
			npc.HealLife(heal, broadcast);
		}
	}

	public static void NPCApplyDigesterSend(NPC npc, Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)16);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(fromWho, toWho);
	}

	private static void NPCApplyDigesterAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().ApplyDigester(npc, player, broadcast);
			}
		}
	}

	public static void NPCConsumeDigesterSend(NPC npc, Player player, int value, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)17);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(value);
		packet.Send(fromWho, toWho);
	}

	private static void NPCConsumeDigesterAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int value = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().ConsumeDigester(npc, player, value, broadcast);
			}
		}
	}

	public static void NPCSetMagmaLocketTimeSend(NPC npc, Player player, int time, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)21);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(time);
		packet.Send(fromWho, toWho);
	}

	private static void NPCSetMagmaLocketTimeAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int time = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().SetMagmaLocketTime(npc, player, time, broadcast);
			}
		}
	}

	public static void NPCSetNightShadeTimeSend(NPC npc, Player player, int time, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)20);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(time);
		packet.Send(fromWho, toWho);
	}

	private static void NPCSetNightShadeTimeAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int time = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().SetNightShadeTime(npc, player, time, broadcast);
			}
		}
	}

	public static void NPCSetHexingTalismanTimeSend(NPC npc, Player player, int time, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)19);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(time);
		packet.Send(fromWho, toWho);
	}

	private static void NPCSetHexingTalismanTimeAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int time = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().SetHexingTalismanTime(npc, player, time, broadcast);
			}
		}
	}

	public static void NPCSetDarkIntentTimeSend(NPC npc, Player player, int time, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)22);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(time);
		packet.Send(fromWho, toWho);
	}

	private static void NPCSetDarkIntentTimeAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int time = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().SetDarkIntentTime(npc, player, time, broadcast);
			}
		}
	}

	public static void NPCSetHolyGlareModeSend(NPC npc, Player player, int mode, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)18);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write(mode == 1);
		packet.Send(fromWho, toWho);
	}

	private static void NPCSetHolyGlareModeAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int mode = (reader.ReadBoolean() ? 1 : 0);
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().SetHolyGlareMode(npc, player, mode, broadcast);
			}
		}
	}

	public static void NPCApplySwampRotStackSend(NPC npc, Player player, int stack, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)23);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(stack);
		packet.Send(fromWho, toWho);
	}

	private static void NPCApplySwampRotStackAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int stack = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().ApplySwampRotStack(npc, player, stack, broadcast);
			}
		}
	}

	public static void NPCApplySchmelzeStackSend(NPC npc, Player player, int stack, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)24);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(stack);
		packet.Send(fromWho, toWho);
	}

	private static void NPCApplySchmelzeStackAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int stack = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().ApplySchmelzeStack(npc, player, stack, broadcast);
			}
		}
	}

	public static void NPCApplySpearmintStackSend(NPC npc, Player player, int stack, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)25);
		NPCAIToPacket(packet, npc);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(stack);
		packet.Send(fromWho, toWho);
	}

	private static void NPCApplySpearmintStackAction(BinaryReader reader, int fromWho)
	{
		NPC npc;
		bool num = NPCAIFromPacket(reader, out npc);
		byte playerWhoAmI = reader.ReadByte();
		int stack = reader.Read7BitEncodedInt();
		if (num)
		{
			Player player = Main.player[playerWhoAmI];
			if (player != null && ((Entity)player).active)
			{
				bool broadcast = Main.netMode == 2;
				npc.GetThoriumGlobalNPC().ApplySpearmintStack(npc, player, stack, broadcast);
			}
		}
	}

	private static void SlainBossAction(BinaryReader reader, int fromWho)
	{
		int lastSlainBossType = reader.Read7BitEncodedInt();
		if (Main.netMode == 1)
		{
			Main.LocalPlayer.GetModPlayer<SlainBossPlayer>().SlainBoss(lastSlainBossType);
		}
	}

	private static void SyncSlainBossPlayerAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		Main.player[playerIndex].GetModPlayer<SlainBossPlayer>().ReceiveSyncPlayer(reader);
	}

	private static void SyncInspirationAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		thoriumPlayer.bardResourceMax = reader.ReadByte();
		thoriumPlayer.bardResource = reader.ReadByte();
		if (Main.netMode == 2)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)30);
			((BinaryWriter)(object)packet).Write(playerIndex);
			((BinaryWriter)(object)packet).Write((byte)thoriumPlayer.bardResourceMax);
			((BinaryWriter)(object)packet).Write((byte)thoriumPlayer.bardResource);
			packet.Send(-1, (int)playerIndex);
		}
	}

	private static void SyncCyberBardAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		int key = reader.ReadByte();
		int num = (thoriumPlayer.setCyberPunkValueByLoadout[key] = reader.ReadByte());
		int value = num;
		if (Main.netMode == 2)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)31);
			((BinaryWriter)(object)packet).Write(playerIndex);
			((BinaryWriter)(object)packet).Write((byte)key);
			((BinaryWriter)(object)packet).Write((byte)value);
			packet.Send(-1, (int)playerIndex);
		}
	}

	public static void SyncShieldChangeSend(Player player, int shieldHealth, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)32);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)shieldHealth);
		packet.Send(toWho, fromWho);
	}

	private static void SyncShieldChangeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		int shieldHealth = reader.ReadByte();
		Player player = Main.player[playerIndex];
		player.GetThoriumPlayer().shieldHealth = shieldHealth;
		if (Main.netMode == 2)
		{
			SyncShieldChangeSend(player, shieldHealth, -1, playerIndex);
		}
	}

	public static void SyncBirdFeederSeedToggleStateSend(Player player, int state, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)33);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)state);
		packet.Send(toWho, fromWho);
	}

	private static void SyncBirdFeederSeedToggleStateAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		int state = reader.ReadByte();
		Main.player[playerIndex].GetThoriumPlayer().birdFeederSeedToggleState = state;
	}

	private static void SyncTerrariumFocusAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		int key = reader.ReadByte();
		int value = reader.ReadByte();
		thoriumPlayer.setTerrariumFocusByLoadout[key] = TerrariumHelmet.GetNameFromIndex(value);
		if (Main.netMode == 2)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)34);
			((BinaryWriter)(object)packet).Write(playerIndex);
			((BinaryWriter)(object)packet).Write((byte)key);
			((BinaryWriter)(object)packet).Write((byte)value);
			packet.Send(-1, (int)playerIndex);
		}
	}

	private static void SyncHealerCardAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		thoriumPlayer.highestHealStreak = reader.Read7BitEncodedInt();
		thoriumPlayer.closeCalls = reader.Read7BitEncodedInt();
		thoriumPlayer.totalHealingDone = reader.Read7BitEncodedInt();
		thoriumPlayer.totalMitigatedDamage = reader.Read7BitEncodedInt();
		if (Main.netMode == 2)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)35);
			((BinaryWriter)(object)packet).Write(playerIndex);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(thoriumPlayer.highestHealStreak);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(thoriumPlayer.closeCalls);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(thoriumPlayer.totalHealingDone);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(thoriumPlayer.totalMitigatedDamage);
			packet.Send(-1, (int)playerIndex);
		}
	}

	public static void SendPositionUShort(BinaryWriter writer, Vector2 position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ushort x = (ushort)((int)position.X / 16);
		ushort y = (ushort)((int)position.Y / 16);
		writer.Write(x);
		writer.Write(y);
	}

	public static Vector2 ReadPositionUShort(BinaryReader reader)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ushort num = reader.ReadUInt16();
		ushort y = reader.ReadUInt16();
		return new Vector2((float)(int)num, (float)(int)y) * 16f;
	}

	private static void SyncMouseAction(BinaryReader reader, int fromWho)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = reader.ReadByte();
		Vector2 position = ReadPositionUShort(reader);
		Player player = Main.player[playerIndex];
		player.GetModPlayer<MousePlayer>().SetNextMousePosition(position);
		if (Main.netMode != 2)
		{
			return;
		}
		for (int i = 0; i < 255; i++)
		{
			if (i != playerIndex && Netplay.Clients[i].State >= 10)
			{
				Rectangle otherPlayerBounds = Utils.CenteredRectangle(((Entity)Main.player[i]).Center, MousePlayer.MaxRange);
				Point mousePoint = Utils.ToPoint(position);
				if (((Rectangle)(ref otherPlayerBounds)).Contains(mousePoint))
				{
					SyncMouseSend(player, position, i);
				}
			}
		}
	}

	public static void SyncMouseSend(Player player, Vector2 position, int toWho = -1, int fromWho = -1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)36);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		SendPositionUShort((BinaryWriter)(object)packet, position);
		packet.Send(toWho, fromWho);
	}

	private static void SyncMouseResetTimeoutAction(BinaryReader reader, int fromWho)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = reader.ReadByte();
		Player player = Main.player[playerIndex];
		MousePlayer mousePlayer = player.GetModPlayer<MousePlayer>();
		mousePlayer.ResetTimeout();
		if (Main.netMode != 2)
		{
			return;
		}
		for (int i = 0; i < 255; i++)
		{
			if (i != playerIndex && Netplay.Clients[i].State >= 10)
			{
				Rectangle otherPlayerBounds = Utils.CenteredRectangle(((Entity)Main.player[i]).Center, MousePlayer.MaxRange);
				bool can = false;
				if (mousePlayer.TryGetMousePosition(out var mouseWorld))
				{
					Point mousePoint = Utils.ToPoint(mouseWorld);
					can = ((Rectangle)(ref otherPlayerBounds)).Contains(mousePoint);
				}
				if (can)
				{
					SyncMouseResetTimeoutSend(player, i);
				}
			}
		}
	}

	private static void SetDifficultyAction(BinaryReader reader, int fromWho)
	{
		WorldEngineTile.SetDifficulty(reader.ReadByte(), request: false);
	}

	public static void SetDifficultySend(int difficulty, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)38);
		((BinaryWriter)(object)packet).Write((byte)difficulty);
		packet.Send(toWho, fromWho);
	}

	public static void SyncMouseResetTimeoutSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)37);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void TransformationDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.TransformationDodge(broadcast);
	}

	public static void TransformationDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)39);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void DemonBloodBreastplateDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.DemonBloodBreastplateDodge(broadcast);
	}

	public static void DemonBloodBreastplateDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)40);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void AirStrikeShieldDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.AirStrikeShieldDodge(broadcast);
	}

	public static void AirStrikeShieldDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)41);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void CapeoftheSurvivorDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.CapeoftheSurvivorDodge(broadcast);
	}

	public static void CapeoftheSurvivorDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)42);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void ResonatorsArmDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.ResonatorsArmDodge(broadcast);
	}

	public static void ResonatorsArmDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)43);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void OceansBufferDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.OceansBufferDodge(broadcast);
	}

	public static void OceansBufferDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)44);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void ConduitArmorDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.ConduitArmorDodge(broadcast);
	}

	public static void ConduitArmorDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)45);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void BubbleBulwarkWandDodgeAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.BubbleBulwarkWandDodge(broadcast);
	}

	public static void BubbleBulwarkWandDodgeSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)46);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void SetOutOfCombatTimerAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.SetOutOfCombatTimer(broadcast);
	}

	public static void SetOutOfCombatTimerSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)47);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void SetMoltenStompTimerAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.SetMoltenStompTimer(broadcast);
	}

	public static void SetMoltenStompTimerSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)48);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void SetWitchDashTimerAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.SetWitchDashTimer(broadcast);
	}

	public static void SetWitchDashTimerSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)49);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void SetBlizzardDashTimerAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.SetBlitzzardDashTimer(broadcast);
	}

	public static void SetBlitzzardDashTimerSend(Player player, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)50);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void SetFamiliarRallyAction(BinaryReader reader, int fromWho)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = reader.ReadByte();
		Vector2 position = Utils.ReadVector2(reader);
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.SetFamiliarRally(position, broadcast);
	}

	public static void SetFamiliarRallySend(Player player, Vector2 position, int toWho = -1, int fromWho = -1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)51);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		Utils.WriteVector2((BinaryWriter)(object)packet, position);
		packet.Send(toWho, fromWho);
	}

	private static void ShockAbsorberAction(BinaryReader reader, int fromWho)
	{
		byte invokedPlayerIndex = reader.ReadByte();
		Player invokedPlayer = Main.player[invokedPlayerIndex];
		byte count = reader.ReadByte();
		List<int> playerIndexes = new List<int>();
		for (int i = 0; i < count; i++)
		{
			playerIndexes.Add(reader.ReadByte());
		}
		ushort duration = reader.ReadUInt16();
		bool broadcast = Main.netMode == 2;
		invokedPlayer.GetThoriumPlayer().ApplyShockAbsorberEffectToPlayers(playerIndexes, duration, broadcast);
	}

	public static void ShockAbsorberSend(Player invokedPlayer, ICollection<int> playerIndexes, ushort duration, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)52);
		((BinaryWriter)(object)packet).Write((byte)((Entity)invokedPlayer).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)playerIndexes.Count);
		foreach (int plr in playerIndexes)
		{
			((BinaryWriter)(object)packet).Write((byte)plr);
		}
		((BinaryWriter)(object)packet).Write(duration);
		packet.Send(toWho, fromWho);
	}

	private static void LastHitNPCAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		if (NPCAIFromPacket(reader, out var npc))
		{
			Main.player[playerIndex].GetThoriumPlayer().SetLastHitNPC(broadcast: Main.netMode == 2, npc: npc);
		}
	}

	public static void LastHitNPCSend(Player player, NPC npc, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)53);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		NPCAIToPacket(packet, npc);
		packet.Send(toWho, fromWho);
	}

	private static void ApplyInteractionNearbyNPCsAction(BinaryReader reader, int fromWho)
	{
		if (fromWho < 255)
		{
			Main.player[fromWho].ApplyInteractionNearbyNPCs();
		}
	}

	public static void ApplyInteractionNearbyNPCsSend(int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)54);
		packet.Send(toWho, fromWho);
	}

	private static void RequestUpdateCookAction(BinaryReader reader, int fromWho)
	{
		switch (reader.ReadByte())
		{
		case 1:
			ThoriumWorld.cook1++;
			break;
		case 2:
			ThoriumWorld.cook2++;
			break;
		case 3:
			ThoriumWorld.cook3++;
			break;
		case 4:
			ThoriumWorld.cook4++;
			break;
		case 5:
			ThoriumWorld.cook5++;
			break;
		case 6:
			ThoriumWorld.cook6++;
			break;
		case 7:
			ThoriumWorld.cook7++;
			break;
		case 8:
			ThoriumWorld.cook8++;
			break;
		case 9:
			ThoriumWorld.cook9++;
			break;
		case 10:
			ThoriumWorld.cook10++;
			break;
		case 11:
			ThoriumWorld.cook11++;
			break;
		case 12:
			ThoriumWorld.cook12++;
			break;
		case 13:
			ThoriumWorld.cook13++;
			break;
		case 14:
			ThoriumWorld.cook14++;
			break;
		case 16:
			ThoriumWorld.cook15++;
			break;
		case 17:
			ThoriumWorld.cook16++;
			break;
		case 18:
			ThoriumWorld.cook17++;
			break;
		}
		NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
	}

	private static void PlayInstrumentAction(BinaryReader reader, int fromWho)
	{
		int playerIndex = reader.ReadByte();
		float pitch = reader.ReadSingle();
		Player player = Main.player[playerIndex];
		if (player.HeldItem.ModItem is BardItem bardItem)
		{
			bardItem.PlayInstrument(player, pitch);
		}
	}

	private static void PlayInstrumentEmpowermentAction(BinaryReader reader, int fromWho)
	{
		byte playerIndex = reader.ReadByte();
		int itemType = reader.Read7BitEncodedInt();
		Player player = Main.player[playerIndex];
		if (ItemLoader.GetItem(itemType) is BardItem bardItem)
		{
			bardItem.ApplyEmpowerments(player);
		}
		if (Main.netMode == 2)
		{
			PlayInstrumentEmpowermentSend(player, itemType, -1, ((Entity)player).whoAmI);
		}
	}

	public static void PlayInstrumentEmpowermentSend(Player player, int itemType, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)56);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(itemType);
		packet.Send(toWho, fromWho);
	}

	private static void InspirationEffectAction(BinaryReader reader, int fromWho)
	{
		int playerIndex = reader.ReadByte();
		int healAmount = reader.ReadByte();
		if ((Main.netMode != 2 || playerIndex == fromWho) && playerIndex != Main.myPlayer)
		{
			Main.player[playerIndex].GetThoriumPlayer()?.InspirationEffect(healAmount, broadcast: false);
			if (Main.netMode == 2)
			{
				ModPacket packet = GetPacket();
				((BinaryWriter)(object)packet).Write((byte)57);
				((BinaryWriter)(object)packet).Write((byte)playerIndex);
				((BinaryWriter)(object)packet).Write((byte)healAmount);
				packet.Send(-1, playerIndex);
			}
		}
	}

	private static void SyncEmpowermentAction(BinaryReader reader, int fromWho)
	{
		EmpowermentLoader.ApplyEmpowerment(Main.player[reader.ReadByte()].GetThoriumPlayer(), Main.player[reader.ReadByte()].GetThoriumPlayer(), reader.ReadByte(), reader.ReadByte(), reader.ReadInt16());
	}

	private static void ApplyEmpowermentsAction(BinaryReader reader, int fromWho)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = reader.ReadByte();
		int num = reader.Read7BitEncodedInt();
		byte empowermentInfo = reader.ReadByte();
		Player player = Main.player[playerIndex];
		if (ItemLoader.GetItem(num) is BardItem bardItem)
		{
			bardItem.NetApplyEmpowerments(player, BitsByte.op_Implicit(empowermentInfo));
		}
	}

	private static void OnHitEmpowermentsAction(BinaryReader reader, int fromWho)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		EmpowermentLoader.OnHitEmpowerments(Main.player[reader.ReadByte()], Main.npc[reader.ReadByte()], BitsByte.op_Implicit(reader.ReadByte()));
	}

	private static void RequestProjectileSpawnAction(BinaryReader reader, int fromWho)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Vector2 position = Utils.ReadVector2(reader);
		int type = reader.Read7BitEncodedInt();
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		bool num = ((BitsByte)(ref bits))[0];
		bool hasVY = ((BitsByte)(ref bits))[1];
		bool hasDmg = ((BitsByte)(ref bits))[2];
		bool has0 = ((BitsByte)(ref bits))[3];
		bool has1 = ((BitsByte)(ref bits))[4];
		float velX = 0f;
		float velY = 0f;
		int dmg = 0;
		float ai0 = 0f;
		float ai1 = 0f;
		if (num)
		{
			velX = reader.ReadSingle();
		}
		if (hasVY)
		{
			velY = reader.ReadSingle();
		}
		if (hasDmg)
		{
			dmg = reader.Read7BitEncodedInt();
		}
		if (has0)
		{
			ai0 = reader.ReadSingle();
		}
		if (has1)
		{
			ai1 = reader.ReadSingle();
		}
		if (Main.netMode == 2)
		{
			ProjectileHelper.Spawn(position, new Vector2(velX, velY), type, dmg, ai0, ai1);
		}
	}

	public static void RequestProjectileSpawnSend(Vector2 position, int type, Vector2 velocity, bool hasVX = false, bool hasVY = false, int dmg = 0, bool hasDmg = false, float ai0 = 0f, bool has0 = false, float ai1 = 0f, bool has1 = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)61);
		Utils.WriteVector2((BinaryWriter)(object)packet, position);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(type);
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))._002Ector(hasVX, hasVY, hasDmg, has0, has1, false, false, false);
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(bits));
		if (hasVX)
		{
			((BinaryWriter)(object)packet).Write(velocity.X);
		}
		if (hasVY)
		{
			((BinaryWriter)(object)packet).Write(velocity.Y);
		}
		if (hasDmg)
		{
			((BinaryWriter)(object)packet).Write7BitEncodedInt(dmg);
		}
		if (has0)
		{
			((BinaryWriter)(object)packet).Write(ai0);
		}
		if (has1)
		{
			((BinaryWriter)(object)packet).Write(ai1);
		}
		packet.Send(-1, -1);
	}

	private static void RequestProjectileDespawnAction(BinaryReader reader, int fromWho)
	{
		int identity = reader.Read7BitEncodedInt();
		int type = reader.Read7BitEncodedInt();
		if (Main.netMode == 1)
		{
			return;
		}
		Projectile projectile = null;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (p.identity == identity && p.type == type)
			{
				projectile = p;
				break;
			}
		}
		projectile?.Despawn();
	}

	public static void RequestProjectileDespawnSend(Projectile projectile)
	{
		if (Main.netMode == 1)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)62);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(projectile.identity);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(projectile.type);
			packet.Send(-1, -1);
		}
	}

	private static void ProjectileHitNPCAction(BinaryReader reader, int fromWho)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		int type = reader.Read7BitEncodedInt();
		byte owner = reader.ReadByte();
		int uuid = reader.Read7BitEncodedInt();
		byte npcWhoAmI = reader.ReadByte();
		byte netInfo = reader.ReadByte();
		byte netInfo2 = reader.ReadByte();
		if (!Sets.NeedsUUID[type])
		{
			return;
		}
		int index = Projectile.GetByUUID((int)owner, uuid);
		if (index != -1)
		{
			Projectile projectile = Main.projectile[index];
			if (projectile.type == type && projectile.ModProjectile is ThoriumProjectile proj)
			{
				proj.NetHitNPCEffect(Main.npc[npcWhoAmI], BitsByte.op_Implicit(netInfo), BitsByte.op_Implicit(netInfo2));
			}
		}
	}

	private static void ItemHitNPCAction(BinaryReader reader, int fromWho)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = reader.ReadByte();
		byte npcWhoAmI = reader.ReadByte();
		byte netInfo = reader.ReadByte();
		byte netInfo2 = reader.ReadByte();
		Player player = Main.player[playerIndex];
		if (player.HeldItem.ModItem is ThoriumItem thoriumItem)
		{
			thoriumItem.NetHitNPCEffect(player, Main.npc[npcWhoAmI], BitsByte.op_Implicit(netInfo), BitsByte.op_Implicit(netInfo2));
		}
	}

	private static void PlayerSetImmuneAction(BinaryReader reader, int fromWho)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		int playerIndex = reader.ReadByte();
		short time = reader.ReadInt16();
		short longTime = reader.ReadInt16();
		sbyte cooldownID = reader.ReadSByte();
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		bool noBlink = ((BitsByte)(ref bits))[0];
		bool num = ((BitsByte)(ref bits))[1];
		bool dramatic = ((BitsByte)(ref bits))[2];
		bool dot = ((BitsByte)(ref bits))[3];
		string combatText = "";
		Color combatTextColor = default(Color);
		if (num)
		{
			combatText = reader.ReadString();
			combatTextColor = Utils.ReadRGB(reader);
		}
		Player player = Main.player[playerIndex];
		bool broadcast = Main.netMode == 2;
		player.SetImmune(time, longTime, noBlink, cooldownID, combatText, combatTextColor, dramatic, dot, broadcast);
	}

	public static void PlayerSetImmuneSend(Player player, short time, short longTime, bool noBlink, int cooldownID, string combatText, Color combatTextColor, bool dramatic, bool dot, int toWho = -1, int fromWho = -1)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)65);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write(time);
		((BinaryWriter)(object)packet).Write(longTime);
		((BinaryWriter)(object)packet).Write((sbyte)cooldownID);
		bool hasText = !string.IsNullOrEmpty(combatText);
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))._002Ector(noBlink, hasText, dramatic, dot, false, false, false, false);
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(bits));
		if (hasText)
		{
			((BinaryWriter)(object)packet).Write(combatText);
			Utils.WriteRGB((BinaryWriter)(object)packet, combatTextColor);
		}
		packet.Send(toWho, fromWho);
	}

	private static void PlayerApplyDreamEaterBuffAction(BinaryReader reader, int fromWho)
	{
		if (Main.netMode != 2)
		{
			Main.LocalPlayer.GetModPlayer<DreamEaterPlayer>().SetCanApplyBuff();
		}
	}

	public static void PlayerApplyDreamEaterBuffSend()
	{
		if (Main.netMode != 1)
		{
			ModPacket packet = GetPacket();
			((BinaryWriter)(object)packet).Write((byte)66);
			packet.Send(-1, -1);
		}
	}

	private static void LifeRecoveryEffectAction(BinaryReader reader, int fromWho)
	{
		int playerIndex = reader.ReadByte();
		byte typeByte = reader.ReadByte();
		short time = reader.ReadInt16();
		LifeRecoveryEffectType lrType = LifeRecoveryEffectType.None;
		if (Enum.IsDefined(typeof(LifeRecoveryEffectType), typeByte))
		{
			lrType = (LifeRecoveryEffectType)typeByte;
		}
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool request = Main.netMode == 2;
		thoriumPlayer.SetLifeRecoveryEffect(lrType, time, request);
	}

	public static void LifeRecoveryEffectSend(Player player, LifeRecoveryEffectType lrType, short time, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)67);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)lrType);
		((BinaryWriter)(object)packet).Write(time);
		packet.Send(toWho, fromWho);
	}

	private static void CoralSetTransferAction(BinaryReader reader, int fromWho)
	{
		int playerIndex = reader.ReadByte();
		int targetIndex = reader.ReadByte();
		int coralShieldCounter = reader.Read7BitEncodedInt();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		ThoriumPlayer thoriumTarget = Main.player[targetIndex].GetThoriumPlayer();
		bool request = Main.netMode == 2;
		thoriumPlayer.HandleCoralSetTransfer(thoriumTarget, coralShieldCounter, request);
	}

	public static void CoralSetTransferSend(Player player, ThoriumPlayer thoriumTarget, int coralShieldCounter, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)68);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)((Entity)((ModPlayer)thoriumTarget).Player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(coralShieldCounter);
		packet.Send(toWho, fromWho);
	}

	private static void ScytheofUndoingTransformStartAction(BinaryReader reader, int fromWho)
	{
		int playerIndex = reader.ReadByte();
		int dir = Utils.ToDirectionInt(reader.ReadBoolean());
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		bool broadcast = Main.netMode == 2;
		thoriumPlayer.ScytheofUndoingTransformStart(dir, broadcast);
	}

	public static void ScytheofUndoingTransformStartSend(Player player, int dir, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)69);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write(dir > 0);
		packet.Send(toWho, fromWho);
	}

	private static void PocketTargetAction(BinaryReader reader, int fromWho)
	{
		int healerIndex = reader.ReadByte();
		int targetIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[healerIndex].GetThoriumPlayer();
		Player target = Main.player[targetIndex];
		thoriumPlayer.SetPocketTarget(target);
	}

	public static void PocketTargetSend(Player player, Player target, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)70);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)((Entity)target).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void SacredChargeTargetAction(BinaryReader reader, int fromWho)
	{
		int healerIndex = reader.ReadByte();
		int targetIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[healerIndex].GetThoriumPlayer();
		Player target = Main.player[targetIndex];
		thoriumPlayer.SetSacredChargeTarget(target);
	}

	public static void SacredChargeTargetSend(Player player, Player target, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)71);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)((Entity)target).whoAmI);
		packet.Send(toWho, fromWho);
	}

	private static void PVPBuffAction(BinaryReader reader, int fromWho)
	{
		int whoAmI = reader.ReadByte();
		int buffType = reader.Read7BitEncodedInt();
		int buffTime = reader.Read7BitEncodedInt();
		Main.player[whoAmI].AddPVPBuff(buffType, buffTime);
	}

	public static void PVPBuffSend(Player player, int buffType, int buffTime, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)72);
		((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(buffType);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(buffTime);
		packet.Send(toWho, fromWho);
	}

	private static void PlaySoundAction(BinaryReader reader, int fromWho)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		byte type = reader.ReadByte();
		int x = reader.ReadUInt16() * 16;
		int y = reader.ReadUInt16() * 16;
		int Style = reader.Read7BitEncodedInt();
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		bool num = ((BitsByte)(ref bits))[0];
		bool hasPitchOffset = ((BitsByte)(ref bits))[1];
		float volumeScale = 1f;
		if (num)
		{
			volumeScale = reader.ReadSingle();
		}
		float pitchOffset = 0f;
		if (hasPitchOffset)
		{
			pitchOffset = reader.ReadSingle();
		}
		if (Main.netMode == 2)
		{
			PlaySoundSend(type, x, y, Style, volumeScale, pitchOffset, -1, fromWho);
		}
	}

	public static void PlaySoundSend(int type, int x, int y, int Style, float volumeScale, float pitchOffset, int toWho = -1, int fromWho = -1)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)73);
		((BinaryWriter)(object)packet).Write((byte)type);
		((BinaryWriter)(object)packet).Write((ushort)(x / 16));
		((BinaryWriter)(object)packet).Write((ushort)(y / 16));
		((BinaryWriter)(object)packet).Write7BitEncodedInt(Style);
		BitsByte bits = default(BitsByte);
		bool hasVolumeScale = volumeScale != 1f;
		bool hasPitchOffset = pitchOffset != 0f;
		((BitsByte)(ref bits))[0] = hasVolumeScale;
		((BitsByte)(ref bits))[1] = hasPitchOffset;
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(bits));
		if (hasVolumeScale)
		{
			((BinaryWriter)(object)packet).Write(volumeScale);
		}
		if (hasPitchOffset)
		{
			((BinaryWriter)(object)packet).Write(pitchOffset);
		}
		packet.Send(toWho, fromWho);
	}

	private static void CombatTextAction(BinaryReader reader, int fromWho)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int x = reader.ReadUInt16() * 16;
		int y = reader.ReadUInt16() * 16;
		Color color = Utils.ReadRGB(reader);
		string text = reader.ReadString();
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		bool dramatic = ((BitsByte)(ref bits))[0];
		bool dot = ((BitsByte)(ref bits))[1];
		CombatText.NewText(new Rectangle(x, y, 0, 0), color, text, dramatic, dot);
	}

	public static void CombatTextSend(int x, int y, Color color, string text, bool dramatic, bool dot, int toWho = -1, int fromWho = -1)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)74);
		((BinaryWriter)(object)packet).Write((ushort)(x / 16));
		((BinaryWriter)(object)packet).Write((ushort)(y / 16));
		Utils.WriteRGB((BinaryWriter)(object)packet, color);
		((BinaryWriter)(object)packet).Write(text);
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))[0] = dramatic;
		((BitsByte)(ref bits))[1] = dot;
		((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(bits));
		packet.Send(toWho, fromWho);
	}

	private static void SyncTileEntityAction(BinaryReader reader, int fromWho)
	{
		int id = reader.Read7BitEncodedInt();
		if (!TileEntity.ByID.TryGetValue(id, out var entity))
		{
			((Mod)ThoriumMod.mod).Logger.Warn((object)$"TileEntity with ID {id} not found, underflow expected");
		}
		else
		{
			entity.NetReceive(reader);
			if (Main.netMode == 2)
			{
				SyncTileEntitySend(entity);
			}
		}
	}

	public static void SyncTileEntitySend(TileEntity entity, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)75);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(entity.ID);
		entity.NetSend((BinaryWriter)(object)packet);
		packet.Send(toWho, fromWho);
	}

	private static void BirdFeederSpawnBirdAction(BinaryReader reader, int fromWho)
	{
		int x = reader.Read7BitEncodedInt();
		int y = reader.Read7BitEncodedInt();
		int npcType = reader.Read7BitEncodedInt();
		if (Main.netMode == 2)
		{
			BirdFeederTileEntity.SpawnBird(x, y, npcType);
		}
	}

	public static void BirdFeederSpawnBirdSend(int x, int y, int npcType, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)76);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(x);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(y);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(npcType);
		packet.Send(toWho, fromWho);
	}

	private static void ScytheofUndoingMessageAction(BinaryReader reader, int fromWho)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 position = Utils.ReadVector2(reader);
		Vector2 velocity = Utils.ReadVector2(reader);
		ScytheofUndoingMessageSource source = (ScytheofUndoingMessageSource)reader.ReadByte();
		byte variant = reader.ReadByte();
		if (Main.netMode == 2)
		{
			byte whoAmI = reader.ReadByte();
			int duration = reader.Read7BitEncodedInt();
			Player player = Main.player[whoAmI];
			if (((Entity)player).active && !player.dead)
			{
				EmoteBubble.NewBubble(ModContent.EmoteBubbleType<ScytheofUndoingEmote>(), new WorldUIAnchor((Entity)(object)player), ScytheofUndoingSystem.GetEmoteDuration(duration));
				ScytheofUndoingMessageSend(player, position, velocity, source, variant, duration, -1, whoAmI);
			}
		}
		else
		{
			int varInt = variant;
			ScytheofUndoingSystem.SpawnPopupText(source, ref varInt, position, velocity, out var _);
			ScytheofUndoingSystem.PlaySound(position);
		}
	}

	public static void ScytheofUndoingMessageSend(Player player, Vector2 position, Vector2 velocity, ScytheofUndoingMessageSource source, byte variant, int duration, int toWho = -1, int fromWho = -1)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)77);
		Utils.WriteVector2((BinaryWriter)(object)packet, position);
		Utils.WriteVector2((BinaryWriter)(object)packet, velocity);
		((BinaryWriter)(object)packet).Write((byte)source);
		((BinaryWriter)(object)packet).Write(variant);
		if (Main.netMode == 1)
		{
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(duration);
		}
		packet.Send(toWho, fromWho);
	}

	private static void WhisperingSetMessageAction(BinaryReader reader, int fromWho)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector2 position = Utils.ReadVector2(reader);
		Vector2 velocity = Utils.ReadVector2(reader);
		byte type = reader.ReadByte();
		bool fallback = reader.ReadBoolean();
		WhisperingSetQuotesGlobalNPC.SpawnPopupText(type, fallback, position, velocity, out var _);
		WhisperingSetQuotesGlobalNPC.PlaySound(position);
	}

	public static void WhisperingSetMessageSend(Vector2 position, Vector2 velocity, int type, bool fallback, int toWho = -1, int fromWho = -1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)78);
		Utils.WriteVector2((BinaryWriter)(object)packet, position);
		Utils.WriteVector2((BinaryWriter)(object)packet, velocity);
		((BinaryWriter)(object)packet).Write((byte)type);
		((BinaryWriter)(object)packet).Write(fallback);
		packet.Send(toWho, fromWho);
	}

	private static void TentacleArmDamageAction(BinaryReader reader, int fromWho)
	{
		int itendity = reader.Read7BitEncodedInt();
		int type = reader.Read7BitEncodedInt();
		float length = reader.ReadSingle();
		int index;
		Projectile proj = ProjectileHelper.NetGetProjectile(Main.myPlayer, itendity, type, out index);
		if (proj != null && proj.ModProjectile is TentacleArmBase arm)
		{
			arm.Length = length;
			proj.NetSync();
		}
	}

	public static void TentacleArmDamageSend(Projectile projectile, float length, int toWho = -1, int fromWho = -1)
	{
		ModPacket packet = GetPacket();
		((BinaryWriter)(object)packet).Write((byte)79);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(projectile.identity);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(projectile.type);
		((BinaryWriter)(object)packet).Write(length);
		packet.Send(toWho, fromWho);
	}
}
