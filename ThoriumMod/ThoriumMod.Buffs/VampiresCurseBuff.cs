using System.Runtime.CompilerServices;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class VampiresCurseBuff : ModBuff
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_CopyInto _003C0_003E__On_TriggersSet_CopyInto;
	}

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__On_TriggersSet_CopyInto;
		if (obj == null)
		{
			hook_CopyInto val = On_TriggersSet_CopyInto;
			_003C_003EO._003C0_003E__On_TriggersSet_CopyInto = val;
			obj = (object)val;
		}
		On_TriggersSet.CopyInto += (hook_CopyInto)obj;
	}

	private static void On_TriggersSet_CopyInto(orig_CopyInto orig, TriggersSet self, Player p)
	{
		if (p.HasBuff<VampiresCurseBuff>())
		{
			self.QuickBuff = false;
		}
		orig.Invoke(self, p);
	}

	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.mount.SetMount(ModContent.MountType<VampiresCurseMount>(), player, false);
		if (player.buffTime[buffIndex] > 600)
		{
			player.buffTime[buffIndex] = 600;
		}
		player.RemoveAllGrapplingHooks();
		player.endurance -= 0.25f;
		player.slowFall = true;
		player.controlQuickHeal = false;
		player.controlQuickMana = false;
		player.controlUseItem = false;
		player.controlHook = false;
		player.controlMount = false;
		player.releaseMount = false;
		player.GetThoriumPlayer().transformation = true;
	}
}
