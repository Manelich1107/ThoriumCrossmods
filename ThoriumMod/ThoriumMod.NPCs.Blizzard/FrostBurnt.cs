using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BossBoreanStrider;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.Blizzard;

public class FrostBurnt : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[524];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 24;
		((Entity)((ModNPC)this).NPC).height = 44;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 160;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath8;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 4, 0);
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<FrostBurntBanner>();
		((ModNPC)this).AIType = 524;
		((ModNPC)this).AnimationType = 524;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[3]
		{
			(IBestiaryInfoElement)Biomes.Snow,
			(IBestiaryInfoElement)Events.Rain,
			(IBestiaryInfoElement)Events.Blizzard
		});
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		target.AddBuff(46, 180, false, false);
		if (Utils.NextBool(Main.rand, 4))
		{
			target.AddBuff(47, 60, false, false);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || !SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || !Main.raining || !Main.hardMode || !spawnInfo.Player.ZoneSnow)
		{
			return 0f;
		}
		return 0.6f;
	}

	public override void AI()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModNPC)this).NPC).velocity.X > 0f || ((Entity)((ModNPC)this).NPC).velocity.X < 0f)
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X + 3f, ((Entity)((ModNPC)this).NPC).position.Y + 3f) - ((Entity)((ModNPC)this).NPC).velocity * 0.5f, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, 0f, 0f, 100, default(Color), 1f);
			Dust obj = Main.dust[num234];
			obj.scale *= 1f + (float)Main.rand.Next(10) * 0.1f;
			obj.velocity *= 0.2f;
			obj.noGravity = true;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.6f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FrostBurntGore1").Type, 1f);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FrostBurntGore2").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FrostBurntGore3").Type, 1f);
			}
			for (int j = 0; j < 2; j++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FrostBurntGore4").Type, 1f);
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 175, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StriderTear>(), 20, 1, 1));
	}
}
