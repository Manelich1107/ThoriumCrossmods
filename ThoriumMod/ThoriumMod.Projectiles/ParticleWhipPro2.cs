using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class ParticleWhipPro2 : ModProjectile
{
	private const int MAX_TIMER = 20;

	private const int NUM_LIGHTNING_UPDATES = 1;

	private const int LIGHTNING_HEIGHT = 1600;

	private const int NUM_LIGHTNING_POINTS = 40;

	public int LightningUpdateTimer;

	public int LightningPointDistance;

	public Vector2 LightningStartPos;

	public Vector2 LightningEndPos;

	public List<Vector2> LightningChainMain = new List<Vector2>();

	public List<Vector2> LightningChainSub1 = new List<Vector2>();

	public List<Vector2> LightningChainSub2 = new List<Vector2>();

	public float LightningFadeOpacity;

	private readonly Color LIGHTNING_CHAIN_MAIN_COLOR = Color.Purple;

	private readonly Color LIGHTNING_CHAIN_MAIN_COLOR_BG = Color.Purple * 0.25f;

	private readonly Color LIGHTNING_CHAIN_SUB_COLOR = Color.Purple * 0.4f;

	private bool spawned;

	public override string Texture => "ThoriumMod/Empty";

	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 20;
	}

	public override bool? CanCutTiles()
	{
		return false;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(0, 1600);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).SetCrit();
		ref StatModifier critDamage = ref modifiers.CritDamage;
		critDamage -= 1f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		DrawLightning(LightningChainSub1, LIGHTNING_CHAIN_SUB_COLOR, 1f);
		DrawLightning(LightningChainSub2, LIGHTNING_CHAIN_SUB_COLOR, 1f);
		DrawLightning(LightningChainMain, LIGHTNING_CHAIN_MAIN_COLOR_BG, 6f);
		DrawLightning(LightningChainMain, LIGHTNING_CHAIN_MAIN_COLOR);
		return false;
	}

	public override void AI()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!spawned)
		{
			Timer = 20f;
			spawned = true;
			LightningStartPos = ((Entity)player).Center;
			LightningEndPos = ((Entity)player).Center + new Vector2(0f, -200f);
			LightningUpdateTimer = 20;
			LightningPointDistance = 40;
		}
		if (Timer % (float)LightningUpdateTimer == 0f)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit53, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			SetLightningPoints(ref LightningChainMain);
			SetLightningPoints(ref LightningChainSub1, 30, 6);
			SetLightningPoints(ref LightningChainSub2, 30, 6);
		}
		float t = (20f - Timer) % (float)LightningUpdateTimer / (float)LightningUpdateTimer;
		LightningFadeOpacity = 1f - (float)Math.Pow(t, 3.0);
		Timer -= 1f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Vector2 velocity = default(Vector2);
		for (int k = 0; k < 20; k++)
		{
			((Vector2)(ref velocity))._002Ector(Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, 0.25f, 10f));
			float x = ((Entity)target).Center.X;
			Rectangle hitbox = ((Entity)target).Hitbox;
			int dust = Dust.NewDust(new Vector2(x, (float)((Rectangle)(ref hitbox)).Top), 2, 2, 159, velocity.X, velocity.Y, 125, default(Color), Utils.NextFloat(Main.rand, 1f, 1.8f));
			Main.dust[dust].noGravity = true;
		}
	}

	private void SetLightningPoints(ref List<Vector2> points, int horizontalVariance = 36, int verticalVariance = 4)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		points.Clear();
		for (int i = 0; i < 40; i++)
		{
			float xPos = ((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-horizontalVariance, horizontalVariance);
			float yPos = LightningStartPos.Y + (float)(LightningPointDistance * i) + (float)Main.rand.Next(-verticalVariance, verticalVariance);
			points.Add(new Vector2(xPos, yPos));
		}
	}

	private void DrawLightning(List<Vector2> points, Color color, float thickness = 2f)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (points.Count >= 2)
		{
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			for (int i = 0; i < points.Count - 1; i++)
			{
				Vector2 start = points[i];
				Vector2 edge = points[i + 1] - start;
				float rotation = Utils.ToRotation(edge);
				float length = ((Vector2)(ref edge)).Length();
				float bellCurve = CalcBellCurve(i, points.Count);
				float segThickness = thickness * bellCurve * Utils.NextFloat(Main.rand, 0.67f, 1.33f);
				Main.spriteBatch.Draw(pixel, start - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 1, 1), color * LightningFadeOpacity, rotation, new Vector2(0f, 0.5f), new Vector2(length, segThickness), (SpriteEffects)0, 0f);
			}
		}
	}

	private float CalcBellCurve(int index, int pointCount, float min = 0.5f, float max = 1.5f)
	{
		float center = (float)pointCount * 0.5f;
		return max * (float)Math.Pow(Math.E, 0.0 - Math.Pow((float)index - center, 2.0) / ((double)pointCount * Math.E)) + min;
	}
}
