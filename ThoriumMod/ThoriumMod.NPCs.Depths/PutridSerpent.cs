using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs.Depths;

public class PutridSerpent : ModNPC
{
	public bool attacking;

	public bool aboutToMove;

	public int counting;

	public int counter;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 11;
		Sets.ImmuneToRegularBuffs[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 230;
		((ModNPC)this).NPC.damage = 25;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.scale = 1f;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.npcSlots = 4f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<PutridSerpentBanner>();
		((ModNPC)this).DrawOffsetY = -2f;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		return !aboutToMove;
	}

	public override void FindFrame(int frameHeight)
	{
		if (aboutToMove)
		{
			counting++;
			if (counting >= 4 && counting < 8)
			{
				counter = 4;
			}
			if (counting >= 8 && counting < 12)
			{
				counter = 5;
			}
			if (counting >= 12 && counting < 16)
			{
				counter = 6;
			}
			if (counting >= 16 && counting < 20)
			{
				counter = 7;
			}
			if (counting >= 20 && counting < 24)
			{
				counter = 8;
			}
			if (counting >= 24 && counting < 28)
			{
				counter = 9;
			}
			if (counting >= 28)
			{
				counter = 10;
			}
			else
			{
				((ModNPC)this).NPC.frame.Y = counter * frameHeight;
			}
		}
		else if (attacking)
		{
			counting++;
			if (counting >= 5 && counting < 10)
			{
				counter = 1;
			}
			if (counting >= 10 && counting < 15)
			{
				counter = 2;
			}
			if (counting >= 15 && counting < 20)
			{
				counter = 3;
			}
			if (counting >= 20 && counting < 25)
			{
				counter = 4;
			}
			if (counting > 25)
			{
				counter = 3;
				counting = 0;
			}
			else
			{
				((ModNPC)this).NPC.frame.Y = counter * frameHeight;
			}
		}
		else if (!attacking && !aboutToMove)
		{
			counting++;
			if (counting >= 8 && counting < 16)
			{
				counter = 0;
			}
			if (counting >= 16 && counting < 24)
			{
				counter = 1;
			}
			if (counting >= 24)
			{
				counting = 0;
			}
			else
			{
				((ModNPC)this).NPC.frame.Y = counter * frameHeight;
			}
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		((ModNPC)this).NPC.ai[0] = 500f;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.2f, 0.6f, 0.8f);
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		((ModNPC)this).NPC.ai[1] += 1f;
		((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.93f;
		if ((double)((Entity)((ModNPC)this).NPC).velocity.X > -0.1 && (double)((Entity)((ModNPC)this).NPC).velocity.X < 0.1)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] != 0f && ((ModNPC)this).NPC.ai[3] != 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item49, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 49, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -6f, -4f), 100, default(Color), 1.25f).noGravity = true;
			}
			((Entity)((ModNPC)this).NPC).position.X = ((ModNPC)this).NPC.ai[2] * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
			((Entity)((ModNPC)this).NPC).position.Y = ((ModNPC)this).NPC.ai[3] * 16f - (float)((Entity)((ModNPC)this).NPC).height;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			((ModNPC)this).NPC.ai[2] = 0f;
			((ModNPC)this).NPC.ai[3] = 0f;
			SoundEngine.PlaySound(ref SoundID.Item49, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 49, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -4f, -2f), 100, default(Color), 1.25f).noGravity = true;
			}
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		if (((ModNPC)this).NPC.ai[0] == 620f)
		{
			counting = 0;
		}
		if (((ModNPC)this).NPC.ai[0] >= 620f)
		{
			aboutToMove = true;
		}
		else
		{
			aboutToMove = false;
		}
		if (((ModNPC)this).NPC.ai[0] >= 650f && Main.netMode != 1)
		{
			Point point = Utils.ToTileCoordinates(((Entity)Main.player[((ModNPC)this).NPC.target]).Center);
			Vector2 chosenTile = Vector2.Zero;
			if (((ModNPC)this).NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, point.X, point.Y, 20, 5, 1, false, false))
			{
				((ModNPC)this).NPC.ai[2] = chosenTile.X;
				((ModNPC)this).NPC.ai[3] = chosenTile.Y;
			}
			((ModNPC)this).NPC.ai[0] = 0f;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (aboutToMove)
		{
			((ModNPC)this).NPC.ai[1] = -120f;
			attacking = false;
		}
		if (player.dead || aboutToMove)
		{
			return;
		}
		if (((ModNPC)this).NPC.ai[1] >= 5f)
		{
			attacking = true;
		}
		if (((ModNPC)this).NPC.ai[1] == 25f)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			Vector2 pos = default(Vector2);
			((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 12f);
			if (Main.netMode != 1 && Collision.CanHitLine(pos, 1, 1, ((Entity)player).Center, 1, 1))
			{
				IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				Vector2 toPlayer = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source_FromAI, pos, toPlayer * 12f, ModContent.ProjectileType<SerpentSpit>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (((ModNPC)this).NPC.ai[1] > 40f)
		{
			attacking = false;
			counting = 0;
			((ModNPC)this).NPC.ai[1] = -120f;
			((ModNPC)this).NPC.netUpdate = true;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 151, 2.5f * (float)hit.HitDirection, -3f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PutridSerpentGore1").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PutridSerpentGore2").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 151, (float)hit.HitDirection, -1f, 0, default(Color), 0.8f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AbyssalChitin>(), 3, 1, 1));
	}
}
