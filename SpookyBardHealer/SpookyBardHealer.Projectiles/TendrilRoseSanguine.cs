using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Spooky.Content.NPCs.Boss.BigBone.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class TendrilRoseSanguine : ModProjectile
{
	private bool runOnce = true;

	private Vector2[] trailLength = (Vector2[])(object)new Vector2[100];

	private Rectangle[] trailHitboxes = (Rectangle[])(object)new Rectangle[100];

	private float[] rotations = new float[100];

	private float SaveRotation;

	private static Asset<Texture2D> ProjTexture;

	private static Asset<Texture2D> TrailTexture;

	public override string Texture => "Spooky/Content/NPCs/Boss/BigBone/Projectiles/ThornVine";

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < trailLength.Length; i++)
		{
			Utils.WriteVector2(writer, trailLength[i]);
			writer.Write(rotations[i]);
		}
		writer.Write(runOnce);
		writer.Write(((ModProjectile)this).Projectile.localAI[0]);
		writer.Write(((ModProjectile)this).Projectile.localAI[1]);
		writer.Write(((ModProjectile)this).Projectile.localAI[2]);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < trailLength.Length; i++)
		{
			trailLength[i] = Utils.ReadVector2(reader);
			rotations[i] = reader.ReadSingle();
		}
		runOnce = reader.ReadBoolean();
		((ModProjectile)this).Projectile.localAI[0] = reader.ReadSingle();
		((ModProjectile)this).Projectile.localAI[1] = reader.ReadSingle();
		((ModProjectile)this).Projectile.localAI[2] = reader.ReadSingle();
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 56;
		((Entity)((ModProjectile)this).Projectile).height = 56;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		DrawChain(SpawnGore: false);
		if (ProjTexture == null)
		{
			ProjTexture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		}
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)Utils.Width(ProjTexture) * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Vector2 vector = new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y) - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		Rectangle rectangle = default(Rectangle);
		((Rectangle)(ref rectangle))._002Ector(0, Utils.Height(ProjTexture) / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, Utils.Width(ProjTexture), Utils.Height(ProjTexture) / Main.projFrames[((ModProjectile)this).Projectile.type]);
		Color color = Lighting.GetColor((int)((Entity)((ModProjectile)this).Projectile).Center.X / 16, (int)(((Entity)((ModProjectile)this).Projectile).Center.Y / 16f));
		Main.EntitySpriteDraw(ProjTexture.Value, vector, (Rectangle?)rectangle, ((ModProjectile)this).Projectile.GetAlpha(color), SaveRotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public bool DrawChain(bool SpawnGore)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if (runOnce)
		{
			return false;
		}
		if (TrailTexture == null)
		{
			TrailTexture = ModContent.Request<Texture2D>("Spooky/Content/NPCs/Boss/BigBone/Projectiles/ThornVineStem", (AssetRequestMode)2);
		}
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)Utils.Width(TrailTexture) * 0.5f, (float)Utils.Height(TrailTexture) * 0.5f);
		Vector2 previousPosition = ((Entity)((ModProjectile)this).Projectile).Center;
		for (int k = 0; k < trailLength.Length; k++)
		{
			if (trailLength[k] == Vector2.Zero)
			{
				return false;
			}
			Color color = Lighting.GetColor((int)trailLength[k].X / 16, (int)(trailLength[k].Y / 16f));
			Vector2 drawPos = trailLength[k] - Main.screenPosition;
			Vector2 currentPos = trailLength[k];
			Vector2 betweenPositions = previousPosition - currentPos;
			drawPos = previousPosition + -betweenPositions - Main.screenPosition;
			if (!SpawnGore)
			{
				Main.spriteBatch.Draw(TrailTexture.Value, drawPos, (Rectangle?)null, color, rotations[k], drawOrigin, 1f, (SpriteEffects)0, 0f);
			}
			else if (Utils.NextBool(Main.rand) && Main.netMode != 2)
			{
				Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), previousPosition + -betweenPositions, Vector2.Zero, Utils.NextBool(Main.rand) ? ModContent.Find<ModGore>("Spooky/EyeFlowerStemGore2").Type : ModContent.Find<ModGore>("Spooky/EyeFlowerStemGore1").Type, 1f);
			}
			previousPosition = currentPos;
		}
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		bool CollidingWithStem = false;
		if (!runOnce)
		{
			for (int i = 0; i < trailHitboxes.Length; i++)
			{
				if (trailHitboxes[i] != Rectangle.Empty && ((Rectangle)(ref targetHitbox)).Intersects(trailHitboxes[i]))
				{
					CollidingWithStem = true;
					break;
				}
				CollidingWithStem = false;
			}
		}
		return ((Rectangle)(ref targetHitbox)).Intersects(projHitbox) || CollidingWithStem;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void AI()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		int target = -1;
		float maxRange = 3000f;
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC npc = enumerator.Current;
			if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
			{
				maxRange = ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center);
				target = ((Entity)npc).whoAmI;
			}
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0f * (float)((Entity)((ModProjectile)this).Projectile).direction;
		if (runOnce)
		{
			SoundEngine.PlaySound(ref ThornVine.GrowSound, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < trailLength.Length; i++)
			{
				trailLength[i] = Vector2.Zero;
				trailHitboxes[i] = Rectangle.Empty;
				rotations[i] = 0f;
			}
			runOnce = false;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		((ModProjectile)this).Projectile.ai[2] += 1f;
		if (((ModProjectile)this).Projectile.ai[2] <= 100f)
		{
			int ProjDust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 7, 0f, 0f, 0, default(Color), 1f);
			Main.dust[ProjDust].noGravity = true;
			Main.dust[ProjDust].scale = 1.8f;
			Dust obj = Main.dust[ProjDust];
			obj.velocity /= 4f;
			Dust obj2 = Main.dust[ProjDust];
			obj2.velocity += ((Entity)((ModProjectile)this).Projectile).velocity / 2f;
			if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero && ((ModProjectile)this).Projectile.ai[2] % 2f == 0f)
			{
				Vector2 current = ((Entity)((ModProjectile)this).Projectile).Center;
				float currentRot = ((ModProjectile)this).Projectile.rotation;
				for (int j = 0; j < trailLength.Length; j++)
				{
					Vector2 val = trailLength[j];
					trailLength[j] = current;
					current = val;
					float num = rotations[j];
					rotations[j] = currentRot;
					currentRot = num;
					trailHitboxes[j] = new Rectangle((int)current.X - 5, (int)current.Y - 5, 10, 10);
				}
			}
			Vector2 desiredVelocity = ((target == -1) ? (Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 11f) : (((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)Main.npc[target]).Center) * 11f));
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, desiredVelocity, 0.05f);
			if (((ModProjectile)this).Projectile.ai[2] == 1f)
			{
				((ModProjectile)this).Projectile.localAI[0] = Utils.NextFloat(Main.rand, 4f, 9f);
				((ModProjectile)this).Projectile.localAI[1] = Utils.NextFloat(Main.rand, 4f, 9f);
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				if (((ModProjectile)this).Projectile.ai[0] > ((ModProjectile)this).Projectile.localAI[1] * 0.5f)
				{
					((ModProjectile)this).Projectile.ai[0] = 0f;
					((ModProjectile)this).Projectile.ai[1] = 1f;
				}
				else
				{
					Vector2 perturbedSpeed = Utils.RotatedBy(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y), (double)MathHelper.ToRadians(0f - ((ModProjectile)this).Projectile.localAI[0]), default(Vector2));
					((Entity)((ModProjectile)this).Projectile).velocity = perturbedSpeed;
				}
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else
			{
				if (((ModProjectile)this).Projectile.ai[0] <= ((ModProjectile)this).Projectile.localAI[1])
				{
					Vector2 perturbedSpeed2 = Utils.RotatedBy(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y), (double)MathHelper.ToRadians(((ModProjectile)this).Projectile.localAI[0]), default(Vector2));
					((Entity)((ModProjectile)this).Projectile).velocity = perturbedSpeed2;
				}
				else
				{
					Vector2 perturbedSpeed3 = Utils.RotatedBy(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y), (double)MathHelper.ToRadians(0f - ((ModProjectile)this).Projectile.localAI[0]), default(Vector2));
					((Entity)((ModProjectile)this).Projectile).velocity = perturbedSpeed3;
				}
				if (((ModProjectile)this).Projectile.ai[0] >= ((ModProjectile)this).Projectile.localAI[1] * 2f)
				{
					((ModProjectile)this).Projectile.ai[0] = 0f;
				}
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			SaveRotation = ((ModProjectile)this).Projectile.rotation;
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = SaveRotation;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCDeath1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		DrawChain(SpawnGore: true);
	}
}
