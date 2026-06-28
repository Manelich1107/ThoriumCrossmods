using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class PrometheanStaffPro : ModProjectile
{
	public int attack1;

	public int attack2;

	public int attack3;

	public bool aggro;

	public const int frameCount = 4;

	public int frameCounter;

	public int frameValue;

	public bool hoverDown = true;

	public int hoverAmount;

	public bool pulseShift;

	public float pulseAmount;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 80;
		((Entity)((ModProjectile)this).Projectile).height = 100;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		Color color = new Color(255, 255, 255, 100) * (0.5f + pulseAmount * 5f) * ((ModProjectile)this).Projectile.Opacity;
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		float scaleOffset = pulseAmount;
		ProjectileExtras.DrawLikeVanilla(projectile, color, value, default(Vector2), null, default(Vector2), 0f, scaleOffset);
		if (((ModProjectile)this).Projectile.frame == 0)
		{
			Texture2D value2 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value;
			Rectangle frame2 = Utils.Frame(value2, 1, 4, 0, frameValue, 0, 0);
			int offSet = ((((ModProjectile)this).Projectile.spriteDirection > 0) ? 8 : 0);
			Main.EntitySpriteDraw(value2, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X + (float)offSet, ((Entity)((ModProjectile)this).Projectile).Center.Y - 32f) - Main.screenPosition, (Rectangle?)frame2, new Color(255, 255, 255, 100) * 0.8f, ((ModProjectile)this).Projectile.rotation, new Vector2(31f, 32f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center, 0.65f, 0.35f, 0.15f);
		frameCounter++;
		if (frameCounter > 6)
		{
			frameValue++;
			if (frameValue >= 4)
			{
				frameValue = 0;
			}
			frameCounter = 0;
		}
		attack1++;
		attack2++;
		attack3++;
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 32f);
		float maxDistSQ = 2250000f;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distSQ < maxDistSQ && Collision.CanHit(position, 1, 1, ((Entity)npc).Center, 1, 1))
				{
					maxDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			NPC target = Main.npc[index];
			((ModProjectile)this).Projectile.spriteDirection = ((((Entity)target).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X) ? 1 : (-1));
			((ModProjectile)this).Projectile.frame = 0;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 vector = ((Entity)target).Center - position;
				float speed = 15f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				if (attack1 >= 15)
				{
					Projectile.NewProjectile(source, position, vector, ModContent.ProjectileType<PrometheanStaffPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					attack1 = 0;
				}
				if (attack2 > 60)
				{
					Vector2 vector2 = Vector2.Normalize(vector);
					vector2 *= 10f;
					Projectile.NewProjectile(source, position, vector2, ModContent.ProjectileType<PrometheanStaffPro3>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					attack2 = 0;
				}
				if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 250000f && attack3 > 0)
				{
					Projectile.NewProjectile(source, position, Vector2.Zero, ModContent.ProjectileType<PrometheanStaffPro4>(), (int)((float)((ModProjectile)this).Projectile.damage * 2f), 10f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					attack3 = -180;
				}
			}
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 1;
		}
		if (!pulseShift)
		{
			pulseAmount += 0.0025f;
			if (pulseAmount >= 0.1f)
			{
				pulseShift = true;
			}
		}
		else if (pulseShift)
		{
			pulseAmount -= 0.0025f;
			if (pulseAmount <= 0f)
			{
				pulseShift = false;
			}
		}
		if (hoverDown)
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y += 1f;
			}
			if (hoverAmount > 90)
			{
				hoverDown = false;
				hoverAmount = 0;
			}
		}
		else
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y -= 1f;
			}
			if (hoverAmount > 90)
			{
				hoverDown = true;
				hoverAmount = 0;
			}
		}
	}
}
