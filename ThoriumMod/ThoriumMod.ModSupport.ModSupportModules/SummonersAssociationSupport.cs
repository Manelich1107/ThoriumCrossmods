using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Projectiles.Minions;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class SummonersAssociationSupport : ModSupportModule
{
	public SummonersAssociationSupport()
		: base("SummonersAssociation")
	{
	}

	public override void PostSetupContent()
	{
		base.OtherMod.Call(new object[4]
		{
			"AddMinionInfo",
			ModContent.ItemType<MastersLibram>(),
			ModContent.BuffType<MastersLibramBuff>(),
			ThoriumCacheHandler.ProjMastersLibram.ToList()
		});
		List<int> types = new List<int>
		{
			ModContent.ProjectileType<PrehistoricAmberStaffTRexPro>(),
			ModContent.ProjectileType<PrehistoricAmberStaffPterosPro>()
		};
		base.OtherMod.Call(new object[4]
		{
			"AddMinionInfo",
			ModContent.ItemType<PrehistoricAmberStaff>(),
			ModContent.BuffType<PrehistoricAmberStaffBuff>(),
			types
		});
		types = new List<int>
		{
			ModContent.ProjectileType<TheBlackCaneBowPro>(),
			ModContent.ProjectileType<TheBlackCaneBladePro>()
		};
		base.OtherMod.Call(new object[4]
		{
			"AddMinionInfo",
			ModContent.ItemType<TheBlackCane>(),
			ModContent.BuffType<TheBlackCaneBuff>(),
			types
		});
		base.OtherMod.Call(new object[2]
		{
			"AddTeleportConditionMinion",
			ModContent.ProjectileType<DraconicMagmaStaffPro>()
		});
		base.OtherMod.Call(new object[2]
		{
			"AddTeleportConditionMinion",
			ModContent.ProjectileType<EnchantedCanePro>()
		});
		base.OtherMod.Call(new object[2]
		{
			"AddTeleportConditionMinion",
			ModContent.ProjectileType<ArsenalStaffCounterPro>()
		});
		if (base.OtherMod.Version >= new Version(0, 5, 3))
		{
			base.OtherMod.Call(new object[2]
			{
				"AddPersistentBuff",
				ModContent.BuffType<ArtilleryBuff>()
			});
		}
	}
}
