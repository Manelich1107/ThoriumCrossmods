using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BossThePrimordials.Rhapsodist;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "MusicReplenish4" })]
public class InspirationNoteRhapsodist : InspirationNote
{
	internal float OwnerRangeBonus;

	internal short OwnerDurationBonus;

	public override int HealInspirationAmount => 8;

	public override Color LightColor => Color.Yellow;

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		List<byte> empList = new List<byte>();
		foreach (EmpowermentTimer empTimer in target.GetThoriumPlayer().Empowerments.Timers.Values)
		{
			if (empTimer.Type != EmpowermentLoader.NotImplementedType && empTimer.delay == 0 && empTimer.timer == 0 && empTimer.level == 0)
			{
				empList.Add(empTimer.Type);
			}
		}
		empPool.Add((type: (empList.Count > 0) ? Utils.Next<byte>(Main.rand, (IList<byte>)empList) : Utils.Next<Empowerment>(Main.rand, (IList<Empowerment>)EmpowermentLoader.GetAllEmpowerments().ToList()).EmpowermentType, level: (byte)InspiratorsHelmet.NoteLevel));
	}

	public override void SafeOnPickup(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
	}

	public override void GetEmpowermentRange(Player player, Player target, ref float range)
	{
		range += (float)(-player.GetThoriumPlayer().bardRangeBoost) + OwnerRangeBonus;
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		duration += (short)(-player.bardBuffDuration + OwnerDurationBonus);
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(OwnerRangeBonus);
		writer.Write(OwnerDurationBonus);
	}

	public override void NetReceive(BinaryReader reader)
	{
		OwnerRangeBonus = reader.ReadSingle();
		OwnerDurationBonus = reader.ReadInt16();
	}
}
