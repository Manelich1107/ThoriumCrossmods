using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles;

public abstract class TentacleArmBase : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_ItemCheck_MeleeHitNPCs _003C0_003E__On_Player_ItemCheck_MeleeHitNPCs;
	}

	protected int hitCooldown;

	protected float angleSpeed;

	protected float lengthSpeed;

	protected int attachedWhoAmI = -1;

	protected float maxLengthSpeed = 1f;

	private int netUpdateCounter;

	private const float angleBuffer = (float)Math.PI / 12f;

	protected bool spawned;

	private static bool loaded;

	private static HashSet<int> tentacleProj;

	public virtual string TipTexture => ((ModProjectile)this).Texture + "Tip";

	public abstract int AttachedType { get; }

	public virtual float MaxAngleSpeed => 0.015f;

	public virtual float MinLength => 25f;

	public virtual float MaxLength => 250f;

	public float Width
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public float Length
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

	public float MinAngle
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[2];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[2] = value;
		}
	}

	public float MaxAngle
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public static bool IsTentacleProj(int projType)
	{
		return tentacleProj.Contains(projType);
	}

	public override void Load()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (!loaded)
		{
			loaded = true;
			tentacleProj = new HashSet<int>();
			object obj = _003C_003EO._003C0_003E__On_Player_ItemCheck_MeleeHitNPCs;
			if (obj == null)
			{
				hook_ItemCheck_MeleeHitNPCs val = On_Player_ItemCheck_MeleeHitNPCs;
				_003C_003EO._003C0_003E__On_Player_ItemCheck_MeleeHitNPCs = val;
				obj = (object)val;
			}
			On_Player.ItemCheck_MeleeHitNPCs += (hook_ItemCheck_MeleeHitNPCs)obj;
		}
	}

	public override void Unload()
	{
		loaded = false;
	}

	private static void On_Player_ItemCheck_MeleeHitNPCs(orig_ItemCheck_MeleeHitNPCs orig, Player self, Item sItem, Rectangle itemRectangle, int originalDamage, float knockBack)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		orig.Invoke(self, sItem, itemRectangle, originalDamage, knockBack);
		HandleArmKnockback(self, sItem, itemRectangle, knockBack);
	}

	private static void HandleArmKnockback(Player player, Item item, Rectangle itemRectangle, float knockBack)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer)
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (!((Entity)proj).active || !IsTentacleProj(proj.type) || !(proj.ModProjectile is TentacleArmBase { hitCooldown: <=0 } arm))
			{
				continue;
			}
			float point = 0f;
			Vector2 armStretch = arm.Length * Utils.ToRotationVector2(proj.rotation);
			if (!Collision.CheckAABBvLineCollision(Utils.TopLeft(itemRectangle), Utils.Size(itemRectangle), ((Entity)proj).position, ((Entity)proj).position + armStretch, arm.Width, ref point))
			{
				continue;
			}
			arm.hitCooldown = Math.Max(1, (int)((float)item.useAnimation * 0.333f));
			float lengthBefore = arm.Length;
			float amountToCut = arm.Length - point + knockBack;
			bool playSound = true;
			arm.ModifyArmCut(armStretch, ref amountToCut, ref playSound);
			arm.Length = Math.Max(0f, arm.Length - amountToCut);
			if (Main.netMode == 1)
			{
				ThoriumNetHandler.TentacleArmDamageSend(proj, arm.Length);
			}
			if (playSound && lengthBefore > 20f)
			{
				SoundStyle? sound = Main.npc[arm.attachedWhoAmI].HitSound;
				if (sound.HasValue)
				{
					SoundStyle val = sound.Value;
					val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)proj).position, (SoundUpdateCallback)null);
				}
			}
		}
	}

	public virtual void ModifyArmCut(Vector2 armStretch, ref float amountToCut, ref bool playSound)
	{
	}

	public override void SetStaticDefaults()
	{
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
		tentacleProj.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is TentacleEntitySource tentacleSource)
		{
			Entity entity = ((EntitySource_Parent)tentacleSource).Entity;
			NPC npc = (NPC)(object)((entity is NPC) ? entity : null);
			if (npc != null)
			{
				attachedWhoAmI = ((Entity)npc).whoAmI;
				Width = 16f;
				Length = MinLength;
				MinAngle = ((float)tentacleSource.Index - 0.5f) * (float)Math.PI / 3f;
				MaxAngle = ((float)tentacleSource.Index + 0.5f) * (float)Math.PI / 3f;
			}
		}
	}

	public virtual void SafePreAI(NPC npc, Player player)
	{
	}

	public bool IsValid(out NPC npc)
	{
		npc = null;
		if (attachedWhoAmI <= -1)
		{
			return false;
		}
		npc = Main.npc[attachedWhoAmI];
		if (!((Entity)npc).active || npc.type != AttachedType || npc.target == -1 || npc.target == 255)
		{
			return false;
		}
		return true;
	}

	public sealed override void AI()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (attachedWhoAmI <= -1)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			if (!IsValid(out var npc))
			{
				return;
			}
			Player player = Main.player[npc.target];
			SafePreAI(npc, player);
			if (!spawned)
			{
				spawned = true;
				((ModProjectile)this).Projectile.rotation = (MinAngle + MaxAngle) / 2f;
			}
			if (hitCooldown > 0)
			{
				hitCooldown--;
			}
			((ModProjectile)this).Projectile.timeLeft = 2;
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)npc).Center + npc.netOffset;
			((ModProjectile)this).Projectile.gfxOffY = npc.gfxOffY;
			Vector2 offset = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).position;
			float distance = ((Vector2)(ref offset)).Length() + 32f;
			Angle currAngle = new Angle(((ModProjectile)this).Projectile.rotation);
			Angle angleToPlayer = new Angle((float)Math.Atan2(offset.Y, offset.X));
			Angle min = new Angle(MinAngle);
			Angle max = new Angle(MaxAngle);
			Angle limit = new Angle((MinAngle + MaxAngle) / 2f);
			if (limit.Between(min, max))
			{
				limit = limit.Opposite();
			}
			Angle buffer = new Angle((float)Math.PI / 12f);
			if (angleToPlayer.Between(min - buffer, max + buffer))
			{
				if (currAngle.Between(max, limit))
				{
					angleSpeed -= MaxAngleSpeed / 10f;
				}
				else if (currAngle.Between(limit, min))
				{
					angleSpeed += MaxAngleSpeed / 10f;
				}
				else if (currAngle.ClockwiseFrom(angleToPlayer))
				{
					angleSpeed += MaxAngleSpeed / 10f;
				}
				else
				{
					angleSpeed -= MaxAngleSpeed / 10f;
				}
				if (Length > MaxLength)
				{
					lengthSpeed -= maxLengthSpeed / 10f;
				}
				else if (Length < MinLength)
				{
					lengthSpeed += maxLengthSpeed / 10f;
				}
				else if (distance > Length)
				{
					lengthSpeed += maxLengthSpeed / 10f;
				}
				else if (distance < Length)
				{
					lengthSpeed -= maxLengthSpeed / 10f;
				}
			}
			else
			{
				if (currAngle.Between(max, limit))
				{
					angleSpeed -= MaxAngleSpeed / 10f;
				}
				else if (currAngle.Between(limit, min))
				{
					angleSpeed += MaxAngleSpeed / 10f;
				}
				else if (angleSpeed > 0f)
				{
					angleSpeed += MaxAngleSpeed / 20f;
				}
				else if (angleSpeed < 0f)
				{
					angleSpeed -= MaxAngleSpeed / 20f;
				}
				else
				{
					angleSpeed = MaxAngleSpeed / 20f;
				}
				if (Length > MinLength)
				{
					lengthSpeed -= maxLengthSpeed / 10f;
				}
				else
				{
					lengthSpeed += maxLengthSpeed / 10f;
				}
			}
			if (angleSpeed > MaxAngleSpeed)
			{
				angleSpeed = MaxAngleSpeed;
			}
			else if (angleSpeed < 0f - MaxAngleSpeed)
			{
				angleSpeed = 0f - MaxAngleSpeed;
			}
			if (lengthSpeed > maxLengthSpeed)
			{
				lengthSpeed = maxLengthSpeed;
			}
			else if (lengthSpeed < 0f - maxLengthSpeed)
			{
				lengthSpeed = 0f - maxLengthSpeed;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += angleSpeed;
			Length += lengthSpeed;
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				netUpdateCounter++;
				if (netUpdateCounter >= 300)
				{
					((ModProjectile)this).Projectile.netUpdate = true;
					netUpdateCounter = 0;
				}
			}
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(((ModProjectile)this).Projectile.rotation);
		writer.Write(MaxAngle);
		writer.Write(angleSpeed);
		writer.Write(lengthSpeed);
		writer.Write((short)attachedWhoAmI);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		((ModProjectile)this).Projectile.rotation = reader.ReadSingle();
		MaxAngle = reader.ReadSingle();
		angleSpeed = reader.ReadSingle();
		lengthSpeed = reader.ReadSingle();
		attachedWhoAmI = reader.ReadInt16();
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).position + Length * Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation), Width, ref point);
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation %= (float)Math.PI * 2f;
		if (((ModProjectile)this).Projectile.rotation % (float)Math.PI == 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = -((Entity)target).direction;
			return;
		}
		if (((ModProjectile)this).Projectile.rotation % (float)Math.PI / 2f == 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = ((!(((Entity)target).Center.X < ((Entity)((ModProjectile)this).Projectile).position.X)) ? 1 : (-1));
			return;
		}
		float yOffset = ((Entity)target).Center.Y - ((Entity)((ModProjectile)this).Projectile).position.Y;
		float x = ((Entity)((ModProjectile)this).Projectile).position.X + yOffset / (float)Math.Tan(((ModProjectile)this).Projectile.rotation);
		((Entity)((ModProjectile)this).Projectile).direction = ((!(((Entity)target).Center.X < x)) ? 1 : (-1));
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		Texture2D unit = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		int unitLength = unit.Width;
		int numUnits = (int)Math.Ceiling(Length / (float)unitLength);
		float increment = 0f;
		if (numUnits > 1)
		{
			increment = (Length - (float)unitLength) / (float)(numUnits - 1);
		}
		Vector2 direction = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation);
		SpriteEffects effects = (SpriteEffects)0;
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			effects = (SpriteEffects)2;
		}
		for (int k = 1; k <= numUnits; k++)
		{
			Texture2D image = unit;
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).position + direction * (increment * (float)(k - 1) + (float)unitLength / 2f);
			Color? segmentColor = GetSegmentColor(pos, k, numUnits);
			if (k == numUnits)
			{
				image = ModContent.Request<Texture2D>(TipTexture, (AssetRequestMode)2).Value;
			}
			Color color = (Color)(((_003F?)segmentColor) ?? Lighting.GetColor((int)(pos.X / 16f), (int)(pos.Y / 16f)));
			Main.EntitySpriteDraw(image, pos - Main.screenPosition, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(color), ((ModProjectile)this).Projectile.rotation, Utils.Size(unit) / 2f, 1f, effects, 0f);
		}
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCs.Add(index);
	}

	public virtual Color? GetSegmentColor(Vector2 pos, int segmentIndex, int segmentCount)
	{
		return null;
	}
}
