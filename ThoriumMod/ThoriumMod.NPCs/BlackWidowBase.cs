using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public abstract class BlackWidowBase : WallTransformerBase
{
	protected override int InitMainType()
	{
		return ModContent.NPCType<BlackWidow>();
	}

	protected override int InitWallType()
	{
		return ModContent.NPCType<BlackWidowWall>();
	}

	public override void SetStaticDefaults()
	{
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 38;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.defense = 35;
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).Banner = base.MainType;
		((ModNPC)this).BannerItem = ModContent.ItemType<BlackWidowBanner>();
		((ModNPC)this).NPC.SpawnWithHigherTime(2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NoInvasion(spawnInfo) || !Main.hardMode || !ThoriumWorld.downedBoreanStrider || !spawnInfo.SpiderCave)
		{
			return 0f;
		}
		return 0.3f;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 4))
		{
			target.AddBuff(ModContent.BuffType<WidowsKiss>(), 3600, true, false);
		}
	}

	public override void SafeAI(Player player)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		float distSQ = ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center);
		if (distSQ < 10000f)
		{
			((ModNPC)this).NPC.alpha = 0;
		}
		else if (distSQ <= 22500f)
		{
			((ModNPC)this).NPC.alpha = 40;
		}
		else if (distSQ <= 40000f)
		{
			((ModNPC)this).NPC.alpha = 80;
		}
		else if (distSQ <= 62500f)
		{
			((ModNPC)this).NPC.alpha = 120;
		}
		else if (distSQ <= 90000f)
		{
			((ModNPC)this).NPC.alpha = 150;
		}
		else
		{
			((ModNPC)this).NPC.alpha = 200;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, (float)hit.HitDirection, -1f, 0, default(Color), 0.8f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(2607, 2, 1, 3), (IItemDropRule)new CommonDrop(2607, 10, 1, 3, 9)));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4020, 30, 1, 1));
	}
}
