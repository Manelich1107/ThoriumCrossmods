using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossFallenBeholder;

namespace ThoriumRework.Projectiles;

public class EradicationRay : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().coznix;
	}

	public override void SetStaticDefaults()
	{
		Sets.DismountsPlayersOnHit[((ModProjectile)this).Type] = true;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 2400;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				13,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parent = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		bool b = default(bool);
		int num;
		if (parent != null)
		{
			Entity entity = parent.Entity;
			NPC npc = (NPC)(object)((entity is NPC) ? entity : null);
			Mod Calamity = default(Mod);
			if (npc != null && npc.ModNPC is FallenBeholder2 && ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
				if (obj is bool)
				{
					b = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
				goto IL_006a;
			}
		}
		num = 0;
		goto IL_006a;
		IL_006a:
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.extraUpdates++;
		}
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = 300;
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center + Utils.RotatedBy(new Vector2(37f * npc.localAI[0], -12f), (double)npc.localAI[1], default(Vector2)) * npc.scale;
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		if (((ModProjectile)this).Projectile.localAI[0] < ((ModProjectile)this).Projectile.ai[1])
		{
			((ModProjectile)this).Projectile.localAI[0] = ((ModProjectile)this).Projectile.ai[1];
		}
		if (!Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.ai[1], 0, 0, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0], 0, 0))
		{
			while (!Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.ai[1], 0, 0, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0], 0, 0) && ((ModProjectile)this).Projectile.localAI[0] > ((ModProjectile)this).Projectile.ai[1])
			{
				((ModProjectile)this).Projectile.localAI[0] -= 1f;
			}
		}
		else
		{
			while (Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.ai[1], 0, 0, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * (1f + ((ModProjectile)this).Projectile.localAI[0]), 0, 0) && ((ModProjectile)this).Projectile.localAI[0] < 2400f)
			{
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
		}
		if (((ModProjectile)this).Projectile.localAI[1] < 10f)
		{
			((ModProjectile)this).Projectile.localAI[1] += 1f;
		}
		else
		{
			((ModProjectile)this).Projectile.scale = 1f;
		}
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color pink = Color.Pink;
		Lighting.AddLight(center, ((Color)(ref pink)).ToVector3());
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0];
		pink = Color.Pink;
		Lighting.AddLight(val, ((Color)(ref pink)).ToVector3());
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0], 24f * ((ModProjectile)this).Projectile.scale * (MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 10f) / 10f * ((ModProjectile)this).Projectile.localAI[1] / 10f), ref point);
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		target.AddBuff(22, 180, true, false);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			target.AddBuff(thorium.Find<ModBuff>("Destabilized").Type, 300, true, false);
		}
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("SmiteBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 180, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		float scaler = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 10f) / 10f * ((ModProjectile)this).Projectile.localAI[1] / 10f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * scaler - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 4 * Main.rand.Next(4), texture.Width, texture.Height / 4), new Color(125, 125, 125, 0), Utils.NextFloat(Main.rand, (float)Math.PI * 2f), new Vector2((float)texture.Width, (float)(texture.Height / 4)) / 2f, ((ModProjectile)this).Projectile.scale * scaler, (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 1 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int k = 0; (float)k < (((ModProjectile)this).Projectile.localAI[0] - 24f) / 24f; k++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * scaler + (float)((1 + k) * 24) * ((ModProjectile)this).Projectile.scale * Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)new Rectangle(0, 24, (int)MathHelper.Min(((ModProjectile)this).Projectile.localAI[0] - (float)((k + 1) * 24), 24f), 24), new Color(125, 125, 125, 0), ((ModProjectile)this).Projectile.rotation, new Vector2(12f) * ((ModProjectile)this).Projectile.scale, ((ModProjectile)this).Projectile.scale * new Vector2(1f, scaler), (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 2 : 0), 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * scaler - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 24, 24), new Color(125, 125, 125, 0), ((ModProjectile)this).Projectile.rotation, new Vector2(12f) * ((ModProjectile)this).Projectile.scale, ((ModProjectile)this).Projectile.scale * new Vector2(1f, scaler), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * scaler + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0] - Main.screenPosition, (Rectangle?)new Rectangle(0, 48, 24, 24), new Color(125, 125, 125, 0), ((ModProjectile)this).Projectile.rotation, new Vector2(12f) * ((ModProjectile)this).Projectile.scale, ((ModProjectile)this).Projectile.scale * new Vector2(1f, scaler), (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 2 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * scaler + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0] - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 4 * Main.rand.Next(4), texture.Width, texture.Height / 4), new Color(125, 125, 125, 0), Utils.NextFloat(Main.rand, (float)Math.PI * 2f), new Vector2((float)texture.Width, (float)(texture.Height / 4)) / 2f, ((ModProjectile)this).Projectile.scale * scaler, (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 1 : 0), 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 4 * Main.rand.Next(4), texture.Width, texture.Height / 4), Color.White, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), new Vector2((float)texture.Width, (float)(texture.Height / 4)) / 2f, ((ModProjectile)this).Projectile.scale * scaler, (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 1 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; (float)i < (((ModProjectile)this).Projectile.localAI[0] - 24f) / 24f; i++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + (float)((1 + i) * 24) * ((ModProjectile)this).Projectile.scale * Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)new Rectangle(0, 24, (int)MathHelper.Min(((ModProjectile)this).Projectile.localAI[0] - (float)((i + 1) * 24), 24f), 24), Color.White, ((ModProjectile)this).Projectile.rotation, new Vector2(12f) * ((ModProjectile)this).Projectile.scale, ((ModProjectile)this).Projectile.scale * new Vector2(1f, scaler), (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 2 : 0), 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 24, 24), Color.White, ((ModProjectile)this).Projectile.rotation, new Vector2(12f) * ((ModProjectile)this).Projectile.scale, ((ModProjectile)this).Projectile.scale * new Vector2(1f, scaler), (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 2 : 0), 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0] - Main.screenPosition, (Rectangle?)new Rectangle(0, 48, 24, 24), Color.White, ((ModProjectile)this).Projectile.rotation, new Vector2(12f) * ((ModProjectile)this).Projectile.scale, ((ModProjectile)this).Projectile.scale * new Vector2(1f, scaler), (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.localAI[0] - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 4 * Main.rand.Next(4), texture.Width, texture.Height / 4), Color.White, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), new Vector2((float)texture.Width, (float)(texture.Height / 4)) / 2f, ((ModProjectile)this).Projectile.scale * scaler, (SpriteEffects)(Utils.NextBool(Main.rand, 2) ? 1 : 0), 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
