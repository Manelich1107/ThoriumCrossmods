using System.IO;
using Microsoft.Xna.Framework;
using RagnarokMod.Buffs;
using RagnarokMod.Items;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace RagnarokMod;

public class RagnarokMod : Mod
{
	public enum ThoriumEmpowermentMsg : byte
	{
		ClearEmpowerments = 1
	}

	internal static RagnarokMod mod;

	public RagnarokMod()
	{
		mod = this;
	}

	public override void HandlePacket(BinaryReader reader, int whoAmI)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		switch (reader.ReadByte())
		{
		case 0:
		{
			byte targetIndex = reader.ReadByte();
			Main.player[targetIndex].AddBuff(ModContent.BuffType<LeviathanHeartBubble>(), 300, true, false);
			if (Main.netMode == 2)
			{
				ModPacket packet = ((Mod)this).GetPacket(256);
				((BinaryWriter)(object)packet).Write((byte)0);
				((BinaryWriter)(object)packet).Write(targetIndex);
				packet.Send((int)targetIndex, -1);
			}
			break;
		}
		case 1:
		{
			byte playerID = reader.ReadByte();
			bool start = reader.ReadBoolean();
			Player player = Main.player[playerID];
			RagnarokModPlayer ragnarokplayer = player.GetModPlayer<RagnarokModPlayer>();
			if (start)
			{
				ActiveSound sound = default(ActiveSound);
				if (!SoundEngine.TryGetActiveSound(ragnarokplayer.riffSlot, ref sound) || !sound.IsPlaying)
				{
					ragnarokplayer.riffSlot = SoundEngine.PlaySound(ref RagnarokModSounds.fretsriff, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
					ragnarokplayer.riffPlaying = true;
				}
			}
			else
			{
				ActiveSound sound2 = default(ActiveSound);
				if (SoundEngine.TryGetActiveSound(ragnarokplayer.riffSlot, ref sound2))
				{
					sound2.Stop();
				}
				ragnarokplayer.riffPlaying = false;
			}
			break;
		}
		case 2:
		{
			byte myplayer = reader.ReadByte();
			Player player2 = Main.player[myplayer];
			bool hasFavorited = false;
			Item[] inventory = player2.inventory;
			foreach (Item item in inventory)
			{
				if (item.type != 0 && item.type == ModContent.ItemType<PrimalTerror>() && item.favorited)
				{
					hasFavorited = true;
				}
			}
			if (player2.HeldItem.type == ModContent.ItemType<PrimalTerror>() || hasFavorited)
			{
				SoundStyle val = new SoundStyle("CalamityMod/Sounds/Custom/Scare", (SoundType)0);
				SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
			}
			break;
		}
		case 3:
		{
			ThoriumEmpowermentMsg sub = (ThoriumEmpowermentMsg)reader.ReadByte();
			ThoriumEmpowermentMsg thoriumEmpowermentMsg = sub;
			ThoriumEmpowermentMsg thoriumEmpowermentMsg2 = thoriumEmpowermentMsg;
			if (thoriumEmpowermentMsg2 != ThoriumEmpowermentMsg.ClearEmpowerments)
			{
				break;
			}
			int plr = reader.ReadByte();
			if (plr >= 0 && plr < 255)
			{
				Player target = Main.player[plr];
				PlayerHelper.ClearAllEmpowerments(target);
				if (Main.netMode == 2)
				{
					ModPacket p = ((Mod)this).GetPacket(256);
					((BinaryWriter)(object)p).Write((byte)3);
					((BinaryWriter)(object)p).Write((byte)1);
					((BinaryWriter)(object)p).Write((byte)plr);
					p.Send(-1, whoAmI);
				}
			}
			break;
		}
		}
	}

	public override void Load()
	{
		EmpowermentHelper.Load();
	}

	public override void Unload()
	{
		EmpowermentHelper.Unload();
		PlayerHelper.Unload();
	}
}
