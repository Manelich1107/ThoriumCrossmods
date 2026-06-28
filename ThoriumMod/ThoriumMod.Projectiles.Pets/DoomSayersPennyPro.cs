using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.PetPreviewHandler;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public abstract class DoomSayersPennyPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__PetPreview;
	}

	private const int MaxPos = 3;

	private Vector2 oldPlayerCenter = Vector2.Zero;

	private int posSwapTimer;

	private const int posSwapTimerMax = 1800;

	private int lockedInCooldownTimer;

	private const int lockedInCooldownTimerMax = 900;

	private int lockedInDurationTimer;

	private const int lockedInDurationTimerMax = 600;

	public int ParentIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	private int PosIndexBacking
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public int PosIndex => (PosIndexBacking + PosOffset) % 3;

	public bool LockedIn { get; private set; }

	public abstract bool IsMain { get; }

	public abstract int PosOffset { get; }

	public override void SetStaticDefaults()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, Main.projFrames[((ModProjectile)this).Projectile.type], 8, false).WithOffset(0f, 0f);
		int? num = 7;
		SettingsForCharacterPreview obj2 = obj.WhenSelected((int?)null, (int?)null, num, (bool?)null).WithSpriteDirection(-1);
		object obj3 = _003C_003EO._003C0_003E__PetPreview;
		if (obj3 == null)
		{
			CustomAnimationCode val = PetPreview;
			_003C_003EO._003C0_003E__PetPreview = val;
			obj3 = (object)val;
		}
		characterPreviewAnimations[type] = obj2.WithCode((CustomAnimationCode)obj3);
		if (!IsMain)
		{
			PetPreviewSystem.AddToMainProj(ModContent.ProjectileType<DoomSayersPennySlagPro>(), ((ModProjectile)this).Projectile.type);
		}
	}

	public static void PetPreview(Projectile proj, bool walking)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		CharacterPreview.Float(proj, walking);
		if (proj.type == ModContent.ProjectileType<DoomSayersPennySlagPro>())
		{
			((Entity)proj).position = ((Entity)proj).position + new Vector2(0f, -10f);
		}
		else if (proj.type == ModContent.ProjectileType<DoomSayersPennyOmniPro>())
		{
			((Entity)proj).position = ((Entity)proj).position + new Vector2(-14f, 14f);
		}
		else if (proj.type == ModContent.ProjectileType<DoomSayersPennyAquaPro>())
		{
			((Entity)proj).position = ((Entity)proj).position + new Vector2(14f, 14f);
		}
		((Entity)proj).position.Y -= 8f;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 125) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				ParentIdentity = parent.identity;
			}
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(LockedIn);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		LockedIn = reader.ReadBoolean();
	}

	public override void AI()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petDoomSayersPenny = false;
		}
		if (modPlayer.petDoomSayersPenny)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (oldPlayerCenter == Vector2.Zero)
		{
			oldPlayerCenter = ((Entity)player).Center;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).Center = ((Entity)projectile).Center + (((Entity)player).Center - oldPlayerCenter);
		HandleSecondaryState();
		HandleSecondarySpawns();
		HandleLockedInState();
		Vector2 restingOffset = GetRestingOffset();
		if (!LockedIn)
		{
			HandlePosSwap();
			Vector2 offset = default(Vector2);
			((Vector2)(ref offset))._002Ector(-60f, 60f);
			offset += restingOffset;
			ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, 1f, 0.7f, random: true, -1, offset.X, offset.Y);
			((ModProjectile)this).Projectile.rotation = 0f;
		}
		else
		{
			Vector2 restingPos = ((Entity)player).Center + restingOffset;
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingPos) > 100f)
			{
				float inertia = 10f;
				Vector2 directionTo = restingPos - ((Entity)((ModProjectile)this).Projectile).Center;
				((Vector2)(ref directionTo)).Normalize();
				directionTo *= 4f;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + directionTo) / inertia;
			}
			else
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0f;
				((Entity)((ModProjectile)this).Projectile).Center = restingPos;
				((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(restingOffset.X > 0f));
			}
		}
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		oldPlayerCenter = ((Entity)player).Center;
	}

	private void HandleSecondaryState()
	{
		if (IsMain)
		{
			return;
		}
		if (ParentIdentity <= -1 || ParentIdentity > Main.maxProjectiles)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<DoomSayersPennySlagPro>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		if (!((Entity)parent).active || parent.type != ModContent.ProjectileType<DoomSayersPennySlagPro>() || !(parent.ModProjectile is DoomSayersPennyPro main))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		PosIndexBacking = main.PosIndexBacking;
		LockedIn = main.LockedIn;
	}

	private void HandleSecondarySpawns()
	{
		if (IsMain && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int aqua = ModContent.ProjectileType<DoomSayersPennyAquaPro>();
			int omni = ModContent.ProjectileType<DoomSayersPennyOmniPro>();
			SpawnSecondary(aqua);
			SpawnSecondary(omni);
		}
		void SpawnSecondary(int type)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			if (player.ownedProjectileCounts[type] <= 0)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}

	private void HandlePosSwap()
	{
		if (IsMain && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			posSwapTimer += Main.rand.Next(1, 3);
			if (posSwapTimer >= 1800)
			{
				posSwapTimer = 0;
				PosIndexBacking = (PosIndexBacking + 1) % 3;
				((ModProjectile)this).Projectile.NetSync();
			}
		}
	}

	private void HandleLockedInState()
	{
		if (!IsMain || Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		if (LockedIn)
		{
			lockedInDurationTimer++;
			if (lockedInDurationTimer < 600)
			{
				return;
			}
			lockedInDurationTimer = 0;
		}
		else
		{
			lockedInCooldownTimer++;
			if (lockedInCooldownTimer < 900)
			{
				return;
			}
			lockedInCooldownTimer = 0;
		}
		LockedIn = !LockedIn;
		((ModProjectile)this).Projectile.NetSync();
	}

	public Vector2 GetRestingOffset()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		return (Vector2)(PosIndex switch
		{
			0 => new Vector2(0f, -60f), 
			1 => new Vector2(45f, 50f), 
			_ => new Vector2(-45f, 50f), 
		});
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 8)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
