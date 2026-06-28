using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class MastersLibramShooter : Minion
{
	protected float idleAccel = 0.05f;

	protected float spacingMult = 1f;

	protected float viewDist = 1000f;

	protected float chaseDist = 250f;

	protected float chaseAccel = 5f;

	protected float inertia = 20f;

	protected int shootCool = 60;

	protected float shootSpeed = 10f;

	protected int shoot;

	protected Vector2 targetPos;

	protected Color backColor;

	protected int bobTimer;

	protected const int bobTimerMax = 150;

	protected const float bobRotOffset = 0.3f;

	public override LocalizedText DisplayName => DisplayNameText;

	public static LocalizedText DisplayNameText { get; private set; }

	public float ShootTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public float CountUp
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public float BobFactorPos => (float)bobTimer / 150f;

	public float BobFactorRot => (BobFactorPos + 0.3f) % 1f;

	public float BobPosSin => (float)Math.Sin(BobFactorPos * ((float)Math.PI * 2f));

	public Vector2 BobPosOffset => new Vector2(0f, BobPosSin * 6f);

	public float BobRotationSin => (float)Math.Sin(BobFactorRot * ((float)Math.PI * 2f));

	public virtual void CreateDust(Vector2 position)
	{
	}

	public virtual void SelectFrame()
	{
	}

	public virtual bool Shoot(IEntitySource source, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockBack)
	{
		return true;
	}

	public sealed override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionSacrificable[((ModProjectile)this).Projectile.type] = true;
		string category = ((ModProjectile)this).LocalizationCategory + ".MastersLibramShooter.";
		if (DisplayNameText == null)
		{
			DisplayNameText = ((ModType)this).Mod.GetLocalization(category + "DisplayName", (Func<string>)null);
		}
		ThoriumCacheHandler.ProjMastersLibram.Add(((ModProjectile)this).Projectile.type);
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 18000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void CheckActive()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.minionMastersLibram = false;
		}
		if (modPlayer.minionMastersLibram)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void Behavior()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.FixProjectileOverlap(spacingMult, idleAccel, ThoriumCacheHandler.ProjMastersLibram.ToArray());
		targetPos = ((Entity)((ModProjectile)this).Projectile).position;
		float maxDistSQ = viewDist;
		maxDistSQ *= maxDistSQ;
		bool target = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		if (player.HasMinionAttackTargetNPC)
		{
			NPC npc = Main.npc[player.MinionAttackTargetNPC];
			if (Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
			{
				targetPos = ((Entity)npc).Center;
				target = true;
			}
		}
		else
		{
			for (int k = 0; k < Main.maxNPCs; k++)
			{
				NPC npc2 = Main.npc[k];
				if (npc2.CanBeChasedBy((object)null, false))
				{
					float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc2).Center);
					if (distSQ < maxDistSQ && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc2).position, ((Entity)npc2).width, ((Entity)npc2).height))
					{
						maxDistSQ = distSQ;
						targetPos = ((Entity)npc2).Center;
						target = true;
					}
				}
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > (target ? 1000000f : 250000f))
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		if (target && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Vector2 direction = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
			if (((Vector2)(ref direction)).LengthSquared() > chaseDist * chaseDist)
			{
				((Vector2)(ref direction)).Normalize();
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * inertia + direction * chaseAccel) / (inertia + 1f);
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * (float)Math.Pow(0.97, 40.0 / (double)inertia);
			}
		}
		else
		{
			if (!Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)player).Center, 1, 1))
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
			float speed = 6f;
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				speed = 15f;
			}
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 direction2 = ((Entity)player).Center - center;
			((ModProjectile)this).Projectile.netUpdate = true;
			int num = 1;
			for (int i = 0; i < ((Entity)((ModProjectile)this).Projectile).whoAmI; i++)
			{
				if (((Entity)Main.projectile[i]).active && Main.projectile[i].owner == ((ModProjectile)this).Projectile.owner && Main.projectile[i].type == ((ModProjectile)this).Projectile.type)
				{
					num++;
				}
			}
			direction2.X -= (10 + num * 40) * ((Entity)player).direction;
			direction2.Y -= 70f;
			float num2 = ((Vector2)(ref direction2)).Length();
			if (num2 > 200f && speed < 9f)
			{
				speed = 9f;
			}
			if (num2 < 100f && ((ModProjectile)this).Projectile.ai[0] == 1f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (num2 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			if (num2 > 48f)
			{
				((Vector2)(ref direction2)).Normalize();
				direction2 *= speed;
				float temp = inertia / 2f;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * temp + direction2) / (temp + 1f);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).direction = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * (float)Math.Pow(0.9, 40.0 / (double)inertia);
			}
		}
		SelectFrame();
		CountUp++;
		bobTimer++;
		if (bobTimer >= 150)
		{
			bobTimer = 0;
		}
		CreateDust(((Entity)((ModProjectile)this).Projectile).position + BobPosOffset);
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += BobRotationSin * 0.08f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -1);
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
		}
		ShootTimer++;
		if (((ModProjectile)this).Projectile.ai[0] != 0f || !target)
		{
			return;
		}
		if ((targetPos - ((Entity)((ModProjectile)this).Projectile).Center).X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -1);
		}
		else if ((targetPos - ((Entity)((ModProjectile)this).Projectile).Center).X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
		}
		if (!(ShootTimer >= (float)shootCool))
		{
			return;
		}
		ShootTimer = 0f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 shootVel = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
			if (shootVel == Vector2.Zero)
			{
				shootVel = Vector2.UnitY;
			}
			((Vector2)(ref shootVel)).Normalize();
			shootVel *= shootSpeed;
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 velocity = shootVel;
			int type = shoot;
			int damage = ((ModProjectile)this).Projectile.damage;
			float knockBack = ((ModProjectile)this).Projectile.knockBack;
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if (Shoot(source, ref position, ref velocity, ref type, ref damage, ref knockBack))
			{
				Projectile.NewProjectile(source, position, velocity, type, damage, knockBack, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = true;
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Vector2 offset = BobPosOffset;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + offset;
		float rotation = ((ModProjectile)this).Projectile.rotation;
		float scale = ((ModProjectile)this).Projectile.scale;
		SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0);
		float time = (float)Main.GameUpdateCount / 60f;
		float timer = CountUp / 240f + time * 0.04f;
		time %= 4f;
		time /= 2f;
		if (time >= 1f)
		{
			time = 2f - time;
		}
		time = time * 0.5f + 0.5f;
		Texture2D backTexture = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/BookMinion_Back", (AssetRequestMode)2).Value;
		Color color = (Color)((backColor == default(Color)) ? new Color(90, 70, 255) : backColor);
		((Color)(ref color)).A = 50;
		float radius = 2.5f;
		for (float i = 0f; i < 1f; i += 0.25f)
		{
			float radians = (i + timer) * ((float)Math.PI * 2f);
			Main.EntitySpriteDraw(backTexture, drawPos + Utils.RotatedBy(new Vector2(0f, radius), (double)radians, default(Vector2)) * time, (Rectangle?)null, color, rotation, drawOrigin, scale, effects, 0f);
		}
		Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, lightColor, rotation, drawOrigin, scale, effects, 0f);
		string glow = ((ModProjectile)this).Texture + "_Glowmask";
		if (ModContent.HasAsset(glow))
		{
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(glow, (AssetRequestMode)2).Value, drawPos, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, rotation, drawOrigin, scale, effects, 0f);
		}
		return false;
	}
}
