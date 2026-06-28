using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public abstract class FrostFangBase : WallTransformerBase
{
	protected override int InitMainType()
	{
		return ModContent.NPCType<FrostFang>();
	}

	protected override int InitWallType()
	{
		return ModContent.NPCType<FrostFangWall>();
	}

	public override void SetStaticDefaults()
	{
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
	}

	public override void SetDefaults()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 38;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.defense = 30;
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 4, 0);
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).Banner = base.MainType;
		((ModNPC)this).BannerItem = ModContent.ItemType<FrostFangBanner>();
		((ModNPC)this).NPC.SpawnWithHigherTime(2);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NoInvasion(spawnInfo) || !Main.hardMode || !spawnInfo.Player.ZoneSnow || !ThoriumWorld.downedBoreanStrider || !spawnInfo.SpiderCave)
		{
			return 0f;
		}
		return 0.5f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)hit.HitDirection, -1f, 0, default(Color), 0.8f);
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
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(1253, 50, 1, 1));
	}
}
