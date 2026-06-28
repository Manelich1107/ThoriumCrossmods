using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class HarpyStaffPro : ThoriumProjectile
{
	public int wingFrame;

	public int wingFrameCounter;

	public int wingFrameMax = 11;

	public int bowFrame;

	public int bowFrameCounter;

	public int bowFrameMax = 10;

	public int bowFrameSteady = 4;

	public float bowRotation;

	public Vector2 bowTarget = Vector2.Zero;

	public float arrowAlpha;

	public Vector2 arrowPosition = Vector2.Zero;

	public int attackFrequency = 20;

	public int attackStage = -1;

	public bool doSpecialAttack;

	public bool doSpecialAbility;

	public bool playAttackAnimation;

	public bool playAbilityAnimation;

	public bool playAutoAnimation;

	public bool hasRally;

	public bool reachedRally = true;

	public Vector2 oldRally = ThoriumPlayer.familiarRallyDefault;

	public bool BusyRallying
	{
		get
		{
			if (hasRally)
			{
				return !reachedRally;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 19;
		ThoriumCacheHandler.ProjUnreplaceableMinion.Add(((ModProjectile)this).Projectile.type);
		ThoriumCacheHandler.ProjFamiliar.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 60;
		((Entity)((ModProjectile)this).Projectile).height = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 0f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (doSpecialAttack)
		{
			if (((ModProjectile)this).Projectile.frame == 13 || ((ModProjectile)this).Projectile.frame == 14 || ((ModProjectile)this).Projectile.frame == 18)
			{
				for (int k = 0; k < 1; k++)
				{
					Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_Bow", (AssetRequestMode)2).Value;
					Vector2 drawOrigin = Utils.Size(value) / 2f;
					Vector2 offSet = ((((ModProjectile)this).Projectile.frame == 14) ? new Vector2(10f, 10f) : new Vector2(0f, 10f));
					offSet = (Vector2)((((ModProjectile)this).Projectile.frame == 18) ? new Vector2(6f, 10f) : offSet);
					Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, drawOrigin + offSet, 1f, (SpriteEffects)0, 0f);
				}
			}
		}
		else
		{
			for (int i = 0; i < 1; i++)
			{
				Texture2D value2 = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_WingRight", (AssetRequestMode)2).Value;
				Rectangle frame = Utils.Frame(value2, 1, wingFrameMax, 0, wingFrame, 0, 0);
				Vector2 drawOrigin2 = Utils.Size(frame) / 2f;
				SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0);
				Main.EntitySpriteDraw(value2, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, lightColor, ((ModProjectile)this).Projectile.rotation, drawOrigin2, 1f, effects, 0f);
			}
		}
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		if (!doSpecialAttack)
		{
			for (int k = 0; k < 1; k++)
			{
				Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_WingLeft", (AssetRequestMode)2).Value;
				Rectangle frame = Utils.Frame(value, 1, wingFrameMax, 0, wingFrame, 0, 0);
				Vector2 drawOrigin = Utils.Size(frame) / 2f;
				SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0);
				Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, lightColor, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f, effects, 0f);
			}
			for (int i = 0; i < 1; i++)
			{
				Texture2D obj = (((bowRotation < -0.75f && bowRotation > -2.5f) ? true : false) ? ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_BowAttackExtreme", (AssetRequestMode)2).Value : ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_BowAttack", (AssetRequestMode)2).Value);
				Rectangle frame2 = Utils.Frame(obj, 1, bowFrameMax, 0, bowFrame, 0, 0);
				Vector2 drawOrigin2 = Utils.Size(frame2) / 2f;
				SpriteEffects effects2 = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection <= 0) ? 2 : 0);
				int offSetX = ((((ModProjectile)this).Projectile.spriteDirection > 0) ? 1 : (-1));
				Main.EntitySpriteDraw(obj, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2((float)offSetX, 12f), (Rectangle?)frame2, lightColor, bowRotation, drawOrigin2, 1f, effects2, 0f);
			}
			for (int j = 0; j < 1; j++)
			{
				Texture2D value2 = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_PreArrow", (AssetRequestMode)2).Value;
				Vector2 drawOrigin3 = Utils.Size(value2) / 2f;
				SpriteEffects effects3 = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection <= 0) ? 2 : 0);
				Main.EntitySpriteDraw(value2, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + arrowPosition, (Rectangle?)null, lightColor * arrowAlpha, bowRotation, drawOrigin3, 1f, effects3, 0f);
			}
		}
		else if (((ModProjectile)this).Projectile.frame == 15 || ((ModProjectile)this).Projectile.frame == 16 || ((ModProjectile)this).Projectile.frame == 17)
		{
			Texture2D value3 = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/HarpyStaffPro_Bow", (AssetRequestMode)2).Value;
			Vector2 drawOrigin4 = Utils.Size(value3) / 2f;
			Vector2 offSet = ((((ModProjectile)this).Projectile.frame == 16) ? new Vector2(0f, 10f) : new Vector2(-6f, 10f));
			offSet = (Vector2)((((ModProjectile)this).Projectile.frame == 17) ? new Vector2(-2f, 10f) : offSet);
			Main.EntitySpriteDraw(value3, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, drawOrigin4 + offSet, 1f, (SpriteEffects)1, 0f);
		}
	}

	public override void AI()
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (player.dead)
		{
			modPlayer.minionHarpyStaff = false;
		}
		if (modPlayer.minionHarpyStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
			return;
		}
		hasRally = modPlayer.GetFamiliarRally(out var rally);
		Vector2 restingLocation;
		if (hasRally)
		{
			restingLocation = rally;
			if (oldRally != rally || !reachedRally)
			{
				reachedRally = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingLocation) < (float)(((Entity)((ModProjectile)this).Projectile).height * ((Entity)((ModProjectile)this).Projectile).width);
			}
			if (oldRally != rally)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y -= 1f;
				oldRally = rally;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 1000000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
				modPlayer.SetFamiliarRally(ThoriumPlayer.familiarRallyDefault, broadcast: true);
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		else
		{
			reachedRally = false;
			restingLocation = ((Entity)player).Center + new Vector2(0f, -50f);
			oldRally = ThoriumPlayer.familiarRallyDefault;
			if (((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 250000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
		}
		float maxVelocity = 8f;
		float velocityWeight = ((((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingLocation) < 2500f) ? 0.01f : 0.1f);
		Vector2 direction = restingLocation - ((Entity)((ModProjectile)this).Projectile).Center;
		direction *= maxVelocity / ((Vector2)(ref direction)).Length();
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * (1f - velocityWeight);
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity + direction * velocityWeight;
		((ModProjectile)this).Projectile.spriteDirection = ((bowTarget.X > ((Entity)((ModProjectile)this).Projectile).Center.X) ? 1 : (-1));
		wingFrameCounter++;
		if (wingFrameCounter > 4)
		{
			wingFrame++;
			wingFrame = ((wingFrame >= wingFrameMax) ? 6 : wingFrame);
			wingFrameCounter = 0;
		}
		bowRotation = Utils.ToRotation(bowTarget - ((Entity)((ModProjectile)this).Projectile).Center);
		Vector2 rotVector = Utils.ToRotationVector2(bowRotation - MathHelper.ToRadians(0f)) * 32f;
		arrowPosition = rotVector + new Vector2(0f, 7f);
		if (doSpecialAttack)
		{
			wingFrame = 7;
			wingFrameCounter = 0;
			forwardRotation = true;
			((ModProjectile)this).Projectile.friendly = true;
			maxVelocity = 15f;
			velocityWeight = ((((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingLocation) < 2500f) ? 0.01f : 0.1f);
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingLocation) < 50f)
			{
				doSpecialAttack = false;
			}
			direction = restingLocation - ((Entity)((ModProjectile)this).Projectile).Center;
			direction *= maxVelocity / ((Vector2)(ref direction)).Length();
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * (1f - velocityWeight);
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity + direction * velocityWeight;
			if (((ModProjectile)this).Projectile.frame < 13)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				((ModProjectile)this).Projectile.frame = 13;
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile6 = ((ModProjectile)this).Projectile;
				projectile6.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (((ModProjectile)this).Projectile.frame > 18)
				{
					((ModProjectile)this).Projectile.frame = 13;
				}
			}
			return;
		}
		forwardRotation = false;
		((ModProjectile)this).Projectile.rotation = 0f;
		((ModProjectile)this).Projectile.frame = 10;
		((ModProjectile)this).Projectile.friendly = false;
		NPC minionTarget = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
		minionTarget = ((((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC == null) ? ((ModProjectile)this).Projectile.FindNearestNPC(450f, absoluteDistance: false) : minionTarget);
		if (minionTarget != null)
		{
			bowTarget = ((Entity)minionTarget).Center;
			if (attackStage == 2)
			{
				bowFrameCounter++;
				if (bowFrameCounter > 2)
				{
					bowFrame++;
					bowFrameCounter = 0;
					if (bowFrame >= bowFrameMax)
					{
						bowFrame = 0;
						attackStage = -1;
					}
				}
				return;
			}
			if (attackStage == 1)
			{
				bowFrame = bowFrameSteady;
				bowFrameCounter = 0;
				((ModProjectile)this).Projectile.ai[1] += 1f;
				if (((ModProjectile)this).Projectile.ai[1] > (float)attackFrequency)
				{
					SoundStyle val = SoundID.Item5;
					val = ((SoundStyle)(ref val)).WithPitchOffset(-0.5f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					Vector2 vector = ((Entity)minionTarget).Center - ((Entity)((ModProjectile)this).Projectile).Center;
					float speed = 15f;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, 6f), vector, ModContent.ProjectileType<HarpyStaffPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					arrowAlpha = 0f;
					((ModProjectile)this).Projectile.ai[1] = 0f;
					attackStage = 2;
				}
				return;
			}
			if (attackStage == 0)
			{
				bowFrameCounter++;
				if (bowFrameCounter > 2)
				{
					bowFrame++;
					bowFrameCounter = 0;
					if (bowFrame >= bowFrameSteady)
					{
						bowFrame = bowFrameSteady;
						attackStage = 1;
					}
				}
				arrowAlpha += 0.15f;
				if (arrowAlpha >= 1f && arrowAlpha < 1.25f)
				{
					for (int k = 0; k < 6; k++)
					{
						Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center + arrowPosition + new Vector2(0f, -6f), 10, 10, 91, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 0.75f).noGravity = true;
					}
					arrowAlpha = 1.25f;
				}
				return;
			}
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > (float)attackFrequency)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				attackStage = 0;
				bowFrameCounter = 0;
				if (bowFrame != 0)
				{
					bowFrame = 0;
				}
			}
		}
		else
		{
			bowTarget = Main.MouseWorld;
			bowFrameCounter = 0;
			bowFrame = 0;
		}
	}
}
