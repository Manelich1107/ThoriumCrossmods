using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BloodMoon;

public class Abomination : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[3];
		Sets.Zombies[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.5f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.NeverDropsResourcePickups[((ModNPC)this).NPC.type] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 8;
		((ModNPC)this).NPC.lifeMax = 120;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath2;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 2, 0);
		((ModNPC)this).NPC.knockBackResist = 0.1f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.scale = 1.1f;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<AbominationBanner>();
		((ModNPC)this).AIType = 3;
		((ModNPC)this).AnimationType = 3;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Events.BloodMoon });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || !ThoriumWorld.downedPatchWerk || !Main.bloodMoon || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		if (!Main.hardMode)
		{
			return 0.05f;
		}
		return 0.01f;
	}

	public override void OnKill()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
		NPC.NewNPC(source_Death, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 6, ModContent.NPCType<SeveredLegs>(), 0, 0f, 0f, 0f, 0f, 255);
		NPC.NewNPC(source_Death, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 12, ModContent.NPCType<GraveLimb>(), 0, 0f, 0f, 0f, 0f, 255);
		NPC.NewNPC(source_Death, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<BloodDrop>(), 0, 0f, 0f, 0f, 0f, 255);
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.4f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore2").Type, 1.1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore5").Type, 1.1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}
}
