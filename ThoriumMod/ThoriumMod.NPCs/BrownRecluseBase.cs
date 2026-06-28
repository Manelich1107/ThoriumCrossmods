using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public abstract class BrownRecluseBase : WallTransformerBase
{
	public int egg;

	protected override int InitMainType()
	{
		return ModContent.NPCType<BrownRecluse>();
	}

	protected override int InitWallType()
	{
		return ModContent.NPCType<BrownRecluseWall>();
	}

	public override void SetStaticDefaults()
	{
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 38;
		((ModNPC)this).NPC.damage = 90;
		((ModNPC)this).NPC.defense = 45;
		((ModNPC)this).NPC.lifeMax = 600;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.rarity = 2;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).Banner = base.MainType;
		((ModNPC)this).BannerItem = ModContent.ItemType<BrownRecluseBanner>();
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
		return 0.05f;
	}

	public override void SafeAI(Player player)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		egg++;
		if (egg >= 240)
		{
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 10f, Utils.NextFloat(Main.rand, -1f, 1f), -3f, ModContent.ProjectileType<RecluseEgg>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			egg = 0;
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(2607, 1, 1, 4), ItemDropRule.Common(2607, 1, 3, 5)));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4020, 30, 1, 1));
	}
}
