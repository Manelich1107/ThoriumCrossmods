using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace ThoriumRework;

public class FunniJokeSetting : GlobalNPC
{
	public int timer;

	private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

	public override bool IsCloneable => true;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("CalamityMod"))
		{
			return ModContent.GetInstance<CompatConfig>().DoD;
		}
		return false;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		ModNPC modNPC = npc.ModNPC;
		if (modNPC == null)
		{
			return false;
		}
		return ((ModType)modNPC).Name.Contains("DevourerofGods");
	}

	public override void PostAI(NPC npc)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 targetPos = ((Entity)Main.player[npc.target]).Center;
		Vector2 shootDir = Vector2.Normalize(targetPos - ((Entity)npc).Center);
		ModNPC modNPC = npc.ModNPC;
		if (modNPC != null && ((ModType)modNPC).Name.Contains("Tail") && !npc.dontTakeDamage && Main.netMode != 1)
		{
			if (timer == 300 || timer == 600)
			{
				for (int i = 0; i < 16; i++)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(shootDir, (double)((float)Math.PI / 8f * (float)i), default(Vector2)) * 12f, thorium.Find<ModProjectile>("LucidFury").Type, 45, 0f, Main.myPlayer, (float)(npc.target + 1), 0f, 0f);
				}
			}
			if ((float)timer >= 900f && (float)timer <= 1200f && timer % 60 == 0)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (j != 0)
					{
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos + Vector2.UnitX * (float)j * 1080f, Vector2.UnitX * (float)j * -12f, thorium.Find<ModProjectile>("LucidTyphoon").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos + Vector2.UnitX * (float)j * 800f, Vector2.UnitX * (float)j * -18f, thorium.Find<ModProjectile>("LucidIndicator").Type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
			}
			if (timer >= 1500 && timer % 150 == 0)
			{
				for (int k = -12; k <= 12; k++)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos - new Vector2((float)k * 128f, 800f), Vector2.UnitY * 4f, thorium.Find<ModProjectile>("LucidRay").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos - new Vector2((float)k * 128f, 640f), Vector2.UnitY * 8f, thorium.Find<ModProjectile>("LucidIndicator2").Type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			if (++timer > 1800)
			{
				timer = 0;
			}
		}
		ModNPC modNPC2 = npc.ModNPC;
		if (modNPC2 != null && ((ModType)modNPC2).Name.Contains("Head") && !npc.dontTakeDamage && (double)npc.life <= (double)npc.lifeMax * 0.6 && Main.netMode != 1)
		{
			if (timer >= 300 && timer <= 600 && timer % 150 == 0)
			{
				for (int l = -12; l <= 12; l++)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos - new Vector2((float)l * 128f, 800f), Vector2.UnitY * 4f, thorium.Find<ModProjectile>("LucidRay").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos - new Vector2((float)l * 128f, 640f), Vector2.UnitY * 8f, thorium.Find<ModProjectile>("LucidIndicator2").Type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			if (timer == 900 || timer == 1200)
			{
				for (int m = 0; m < 16; m++)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Utils.RotatedBy(shootDir, (double)((float)Math.PI / 8f * (float)m), default(Vector2)) * 12f, thorium.Find<ModProjectile>("LucidFury").Type, 45, 0f, Main.myPlayer, (float)(npc.target + 1), 0f, 0f);
				}
			}
			if (timer >= 1500 && timer <= 1800 && timer % 60 == 0)
			{
				for (int n = -1; n <= 1; n++)
				{
					if (n != 0)
					{
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos + Vector2.UnitX * (float)n * 1080f, Vector2.UnitX * (float)n * -12f, thorium.Find<ModProjectile>("LucidTyphoon").Type, 45, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), targetPos + Vector2.UnitX * (float)n * 800f, Vector2.UnitX * (float)n * -18f, thorium.Find<ModProjectile>("LucidIndicator").Type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
			}
			timer = Main.npc[NPC.FindFirstNPC(ModLoader.GetMod("CalamityMod").Find<ModNPC>("DevourerofGodsTail").Type)].GetGlobalNPC<FunniJokeSetting>().timer;
		}
		if (npc.dontTakeDamage)
		{
			timer = 0;
		}
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		if (Main.netMode != 0)
		{
			binaryWriter.Write(timer);
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
	{
		if (Main.netMode != 0)
		{
			timer = binaryReader.ReadInt32();
		}
	}

	public override void ModifyTypeName(NPC npc, ref string typeName)
	{
		typeName = "Devourer of Dreams";
	}
}
