using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace ThoriumMod.Core.Handlers.SlainBossHandler;

public class SlainBossPlayer : ModPlayer
{
	public delegate void SlainBossDelegate(Player player, int type);

	private int lastSlainBossTimerSeconds = -1;

	private int lastSlainBossTimerInternal;

	private int lastSlainBossType;

	public bool HasBossSlainTimer => lastSlainBossTimerSeconds != -1;

	public static event SlainBossDelegate OnSlainBoss;

	public override void SaveData(TagCompound tag)
	{
		tag.Add("lastSlainBossTimerSeconds", (object)lastSlainBossTimerSeconds);
	}

	public override void LoadData(TagCompound tag)
	{
		string timerKey = "lastSlainBossTimerSeconds";
		if (tag.ContainsKey(timerKey))
		{
			lastSlainBossTimerSeconds = tag.GetInt("lastSlainBossTimerSeconds");
		}
	}

	public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
	{
		ModPacket packet = ((ModType)this).Mod.GetPacket(256);
		((BinaryWriter)(object)packet).Write((byte)28);
		((BinaryWriter)(object)packet).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(lastSlainBossTimerSeconds);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(lastSlainBossType);
		packet.Send(toWho, fromWho);
	}

	public void ReceiveSyncPlayer(BinaryReader reader)
	{
		lastSlainBossTimerSeconds = reader.Read7BitEncodedInt();
		lastSlainBossType = reader.Read7BitEncodedInt();
	}

	public void SlainBoss(int type)
	{
		lastSlainBossTimerSeconds = 0;
		lastSlainBossType = type;
		SlainBossPlayer.OnSlainBoss?.Invoke(((ModPlayer)this).Player, type);
		if (Main.netMode == 2)
		{
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)27);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(lastSlainBossType);
			packet.Send(((Entity)((ModPlayer)this).Player).whoAmI, -1);
		}
	}

	public bool HasSlainBossSecondsAgo(int timeInSeconds)
	{
		if (HasBossSlainTimer)
		{
			return lastSlainBossTimerSeconds < timeInSeconds;
		}
		return false;
	}

	public void UpdateSlainBossTimer()
	{
		if (HasBossSlainTimer)
		{
			lastSlainBossTimerInternal++;
			if (lastSlainBossTimerInternal >= 60)
			{
				lastSlainBossTimerInternal = 0;
				lastSlainBossTimerSeconds++;
			}
		}
	}

	public override void PostUpdateBuffs()
	{
		UpdateSlainBossTimer();
	}
}
