using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace SOTSBardHealer;

public class FanDonationsPatch : GlobalProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("ThoriumRework");
	}

	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "ThoriumRework")
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			if (!(((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "Loudener"))
			{
				ModProjectile modProjectile3 = projectile.ModProjectile;
				return ((modProjectile3 != null) ? ((ModType)modProjectile3).Name : null) == "ConcussiveInstrument";
			}
			return true;
		}
		return false;
	}

	public override bool PreDraw(Projectile projectile, ref Color lightColor)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		if ((object)projectile.DamageType == ModContent.GetInstance<VoidSymphonic>())
		{
			ModProjectile modProjectile = projectile.ModProjectile;
			if (((modProjectile != null) ? ((ModType)modProjectile).Name : null) == "Loudener")
			{
				lightColor = Color.Lerp(Color.Purple, Color.HotPink, (float)projectile.timeLeft * 0.05f);
				((Color)(ref lightColor)).A = 0;
				lightColor *= (float)projectile.timeLeft * 0.05f;
				ModProjectile modProjectile2 = projectile.ModProjectile;
				Texture2D texture = (Texture2D)ModContent.Request<Texture2D>((modProjectile2 != null) ? modProjectile2.Texture : null, (AssetRequestMode)2);
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, MathHelper.SmoothStep(projectile.ai[0] / 16f, 0f, (float)projectile.timeLeft * 0.05f), (SpriteEffects)0, 0f);
				ModProjectile modProjectile3 = projectile.ModProjectile;
				texture = (Texture2D)ModContent.Request<Texture2D>((modProjectile3 != null) ? modProjectile3.GlowTexture : null, (AssetRequestMode)2);
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, Utils.RotatedBy(Vector2.UnitY, (double)((float)projectile.timeLeft * 0.05f * (float)Math.PI), default(Vector2)).X * 18f, (SpriteEffects)0, 0f);
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, Utils.RotatedBy(Vector2.UnitY, (double)((float)projectile.timeLeft * 0.05f * (float)Math.PI), default(Vector2)).X * 24f, (SpriteEffects)0, 0f);
			}
			else
			{
				ModProjectile modProjectile4 = projectile.ModProjectile;
				if (((modProjectile4 != null) ? ((ModType)modProjectile4).Name : null) == "ConcussiveInstrument")
				{
					Texture2D texture2 = (Texture2D)ModContent.Request<Texture2D>("SOTSBardHealer/Projectiles/ConcussiveInstrument", (AssetRequestMode)2);
					SpriteEffects spriteEffects = (SpriteEffects)(projectile.spriteDirection < 0);
					for (int i = 1; i < projectile.oldPos.Length; i++)
					{
						Texture2D obj = texture2;
						Vector2 val = projectile.oldPos[i] + ((Entity)projectile).Size * 0.5f - Main.screenPosition;
						Color val2 = Color.Gold;
						((Color)(ref val2)).A = 0;
						Color val3 = val2;
						val2 = Color.HotPink;
						((Color)(ref val2)).A = 0;
						Main.EntitySpriteDraw(obj, val, (Rectangle?)null, Color.Lerp(val3, val2, (float)i / (float)projectile.oldPos.Length) * MathHelper.Lerp(1f, 0f, (float)i / (float)projectile.oldPos.Length), projectile.oldRot[i] - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture2) / 2f, projectile.scale, spriteEffects, 0f);
					}
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * projectile.Opacity, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture2) / 2f, projectile.scale, spriteEffects, 0f);
					texture2 = (Texture2D)ModContent.Request<Texture2D>("SOTSBardHealer/Projectiles/ConcussiveInstrument_Glow", (AssetRequestMode)2);
					Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * projectile.Opacity, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture2) / 2f, projectile.scale, spriteEffects, 0f);
				}
			}
			return false;
		}
		return true;
	}

	public override void OnSpawn(Projectile projectile, IEntitySource source)
	{
		EntitySource_OnHit onHit = (EntitySource_OnHit)(object)((source is EntitySource_OnHit) ? source : null);
		if (onHit == null)
		{
			return;
		}
		Entity attacker = onHit.Attacker;
		Player player = (Player)(object)((attacker is Player) ? attacker : null);
		if (player != null && player.GetModPlayer<SecretsOfThoriumPlayer>().HypersonicTuner)
		{
			projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidSymphonic>();
			return;
		}
		Entity attacker2 = onHit.Attacker;
		Projectile p = (Projectile)(object)((attacker2 is Projectile) ? attacker2 : null);
		if (p != null && Main.player[p.owner].GetModPlayer<SecretsOfThoriumPlayer>().HypersonicTuner)
		{
			projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidSymphonic>();
		}
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
	{
		if (bitReader.ReadBit())
		{
			projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidSymphonic>();
		}
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		bitWriter.WriteBit((object)projectile.DamageType == ModContent.GetInstance<VoidSymphonic>());
	}
}
