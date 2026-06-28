using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossMini;

[AutoloadBossHead]
public class IllusionistDecoy : ModNPC
{
	public int currentAnimation;

	public int counter;

	public bool shot;

	public bool dustBurst;

	public int barrageTimer;

	public ushort destinationX;

	public ushort destinationY;

	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<Illusionist>()).DisplayName;

	public override void SetStaticDefaults()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 16;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Illusionist.IllusionistDefaults(((ModNPC)this).NPC);
		((ModNPC)this).NPC.HitSound = SoundID.Item27;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.chaseable = false;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Npc[((ModNPC)this).NPC.type].Value.Width * 0.5f, (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
		spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 17f) - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.5f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override bool? CanBeHitByProjectile(Projectile projectile)
	{
		return false;
	}

	public override bool? CanBeHitByItem(Player player, Item item)
	{
		return false;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.25f;
		return null;
	}

	public override void FindFrame(int frameHeight)
	{
		if (currentAnimation == 0)
		{
			counter = 6;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		else if (currentAnimation == 1)
		{
			if (counter < 6)
			{
				counter = 6;
			}
			if (((ModNPC)this).NPC.ai[1] > 42f)
			{
				NPC nPC = ((ModNPC)this).NPC;
				nPC.frameCounter += 1.0;
				if (((ModNPC)this).NPC.frameCounter > 3.0 && counter < 12)
				{
					counter++;
					((ModNPC)this).NPC.frameCounter = 0.0;
				}
			}
		}
		else if (currentAnimation == 2)
		{
			if (counter > 5)
			{
				counter = 0;
			}
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (currentAnimation == 3)
		{
			if (barrageTimer > 420)
			{
				if (counter < 6)
				{
					counter = 6;
				}
				NPC nPC3 = ((ModNPC)this).NPC;
				nPC3.frameCounter += 1.0;
				if (((ModNPC)this).NPC.frameCounter > 2.0)
				{
					counter++;
					((ModNPC)this).NPC.frameCounter = 0.0;
					if (counter >= 12)
					{
						counter = 6;
					}
				}
			}
			else
			{
				counter = 3;
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool hasDestination = destinationX != 0;
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))[0] = hasDestination;
		writer.Write(BitsByte.op_Implicit(bits));
		if (hasDestination)
		{
			writer.Write(destinationX);
			writer.Write(destinationY);
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		if (((BitsByte)(ref bits))[0])
		{
			destinationX = reader.ReadUInt16();
			destinationY = reader.ReadUInt16();
		}
	}

	public override void AI()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.TargetClosest(true);
		((Entity)((ModNPC)this).NPC).velocity.X *= 0.9f;
		((Entity)((ModNPC)this).NPC).velocity.Y += 0.1f;
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).position, 0.2f, 0.1f, 0.25f);
		((ModNPC)this).NPC.spriteDirection = ((((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
		if (((ModNPC)this).NPC.ai[1] < 0f && ((ModNPC)this).NPC.ai[2] < 840f)
		{
			currentAnimation = 0;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		int mirrorType = ModContent.NPCType<IllusionistMirror>();
		((ModNPC)this).NPC.ai[1] += 1f;
		if (((ModNPC)this).NPC.ai[1] > 60f)
		{
			SoundEngine.PlaySound(ref SoundID.Item28, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<IllusionGlass>(), 0, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f, 0f, 255);
				if (Main.netMode == 2 && index < Main.maxNPCs)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y), 10, 10, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 255, default(Color), 1.25f).noGravity = true;
			}
			((ModNPC)this).NPC.ai[1] = -60f;
		}
		if (((ModNPC)this).NPC.ai[1] >= 1f)
		{
			Vector2 offset = default(Vector2);
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-25, 26), (float)Main.rand.Next(-25, 26));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 10, 10, 15, 0f, 0f, 255, default(Color), 1f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
			currentAnimation = 1;
		}
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((ModNPC)this).NPC.ai[2] > 900f)
		{
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target = Main.npc[u];
				if (((Entity)target).active && target.type == mirrorType && target.ai[0] == (float)((Entity)((ModNPC)this).NPC).whoAmI && Main.netMode != 1)
				{
					target.Despawn();
				}
			}
			if (Main.netMode != 1)
			{
				for (int i = 0; i < 2; i++)
				{
					int index2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, mirrorType, 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, (float)i, 0f, 0f, 255);
					if (Main.netMode == 2 && index2 < Main.maxNPCs)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, index2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
			for (int j = 0; j < 20; j++)
			{
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, 10, 10, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1.25f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] >= 840f)
		{
			Vector2 offset2 = default(Vector2);
			((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-45, 46), (float)Main.rand.Next(-45, 46));
			Dust obj2 = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position + offset2, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 255, default(Color), 1f);
			obj2.noGravity = true;
			obj2.velocity = -offset2 * 0.05f;
			currentAnimation = 2;
			((ModNPC)this).NPC.ai[1] -= 1f;
		}
		if (((ModNPC)this).NPC.ai[0] == 2f)
		{
			barrageTimer++;
			if (barrageTimer > 300)
			{
				((ModNPC)this).NPC.ai[1] = -60f;
				if (((ModNPC)this).NPC.ai[2] > 840f)
				{
					((ModNPC)this).NPC.ai[2] = 810f;
				}
				((ModNPC)this).NPC.ai[2] -= 1f;
				((ModNPC)this).NPC.ai[3] -= 1f;
				currentAnimation = 3;
				if (barrageTimer <= 420)
				{
					Vector2 offset3 = default(Vector2);
					((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-20, 21), (float)Main.rand.Next(-20, 21));
					Dust obj3 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f) + offset3, 10, 10, 15, 0f, 0f, 255, default(Color), 1f);
					obj3.noGravity = true;
					obj3.velocity = -offset3 * 0.05f;
				}
				else
				{
					if (!player.dead && barrageTimer % 10 == 0 && Main.netMode != 1)
					{
						Vector2 vector = ((Entity)player).Center - new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f);
						float speed = 8f;
						float mag = ((Vector2)(ref vector)).Length();
						if (mag > speed)
						{
							mag = speed / mag;
							vector *= mag;
						}
						Vector2 perturbedSpeed = Utils.RotatedByRandom(vector, (double)MathHelper.ToRadians(8f));
						vector.X = perturbedSpeed.X;
						vector.Y = perturbedSpeed.Y;
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, vector, ModContent.ProjectileType<IllusionistShard>(), 25, 0f, Main.myPlayer, (float)Main.rand.Next(5), 0f, 0f);
					}
					if (barrageTimer > 510)
					{
						barrageTimer = -300;
					}
				}
			}
		}
		if ((float)(int)destinationX != 0f && (float)(int)destinationY != 0f)
		{
			if (Main.netMode != 2)
			{
				SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int l = 0; l < 20; l++)
				{
					Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -6f, -4f), 255, default(Color), 1.25f).noGravity = true;
				}
				for (int m = 0; m < 4; m++)
				{
					string spawnedGore = "GlassGore" + (m + 1);
					Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).position, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
				}
			}
			((Entity)((ModNPC)this).NPC).position.X = (float)(int)destinationX * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
			((Entity)((ModNPC)this).NPC).position.Y = (float)(int)destinationY * 16f - (float)((Entity)((ModNPC)this).NPC).height;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			destinationX = 0;
			destinationY = 0;
			currentAnimation = 0;
			((ModNPC)this).NPC.ai[3] = 0f;
			counter = 0;
			for (int n = 0; n < 30; n++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -12f, -8f), 255, default(Color), 1.5f).noGravity = true;
			}
			((ModNPC)this).NPC.netUpdate = true;
		}
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.ai[3] >= 600f && Main.netMode != 1)
		{
			Point point = Utils.ToTileCoordinates(((Entity)Main.player[((ModNPC)this).NPC.target]).Center);
			Vector2 chosenTile = Vector2.Zero;
			if (((ModNPC)this).NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, point.X, point.Y, 20, 5, 1, false, false))
			{
				destinationX = (ushort)chosenTile.X;
				destinationY = (ushort)chosenTile.Y;
			}
			else
			{
				currentAnimation = 0;
				((ModNPC)this).NPC.ai[3] = 0f;
				counter = 0;
			}
			((ModNPC)this).NPC.ai[1] = 0f;
			((ModNPC)this).NPC.netUpdate = true;
		}
	}
}
