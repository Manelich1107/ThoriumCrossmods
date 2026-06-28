using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;

namespace ThoriumMod.NPCs;

[LegacyName(new string[] { "FrostWormTail" })]
public class FrostWurmTail : ModNPC
{
	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<FrostWurmHead>()).DisplayName;

	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.RespawnEnemyID[((ModNPC)this).NPC.type] = ModContent.NPCType<FrostWurmHead>();
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
	}

	public override void SetDefaults()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 20;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.damage = 16;
		((ModNPC)this).NPC.defense = 12;
		((ModNPC)this).NPC.lifeMax = 120;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit19;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.dontCountMe = true;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 1, 50);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = 6;
		((ModNPC)this).AnimationType = 10;
		((ModNPC)this).NPC.netAlways = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.behindTiles = true;
		((ModNPC)this).Banner = ModContent.NPCType<FrostWurmHead>();
		((ModNPC)this).BannerItem = ModContent.ItemType<FrostWurmBanner>();
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		return false;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(46, 300, true, false);
		}
	}

	public override void AI()
	{
		if (!((Entity)Main.npc[(int)((ModNPC)this).NPC.ai[1]]).active)
		{
			((ModNPC)this).NPC.life = 0;
			((ModNPC)this).NPC.HitEffect(0, 10.0, (bool?)null);
			((Entity)((ModNPC)this).NPC).active = false;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			for (int i = 0; i < 30; i++)
			{
				int dustIndex = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
				Dust dust = Main.dust[dustIndex];
				dust.velocity.X = dust.velocity.X + (float)Main.rand.Next(-50, 51) * 0.01f;
				dust.velocity.Y = dust.velocity.Y + (float)Main.rand.Next(-50, 51) * 0.01f;
				dust.scale *= 1f + (float)Main.rand.Next(-30, 31) * 0.01f;
			}
			if (((ModNPC)this).NPC.life <= 0)
			{
				Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FrostWurmTailGore").Type, 1f);
			}
		}
	}
}
