using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class DarkGatePro : ModProjectile
{
	public float rotate;

	public bool hoverDown = true;

	public int hoverAmount;

	public bool pulseShift;

	public float pulseAmount;

	public Vector2 Destination
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			((ModProjectile)this).Projectile.ai[0] = value.X;
			((ModProjectile)this).Projectile.ai[1] = value.Y;
		}
	}

	public int Heal
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public int Timer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	/// <summary>
	/// Spawns two gates, each with current and target positions swapped
	/// </summary>
	public static void Spawn(Player player)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Vector2 currentPos = default(Vector2);
		((Vector2)(ref currentPos))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 10f);
		Vector2 targetPos = Main.MouseWorld;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int heal = 10 + thoriumPlayer.healBonus;
		int timer = 720 - 30 * thoriumPlayer.healBonus;
		int gateType = ModContent.ProjectileType<DarkGatePro>();
		Vector2[] positions = (Vector2[])(object)new Vector2[2] { currentPos, targetPos };
		for (int i = 0; i < positions.Length; i++)
		{
			Vector2 currentPosition = positions[i];
			Vector2 targetPosition = positions[(i + 1) % 2];
			Projectile.NewProjectile((IEntitySource)(object)new DarkGateEntitySource((Entity)(object)player, targetPosition, heal, timer), currentPosition, Vector2.Zero, gateType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 72;
		((Entity)((ModProjectile)this).Projectile).height = 72;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 7200;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (source is DarkGateEntitySource gateSource)
		{
			Destination = gateSource.Destination;
			Heal = gateSource.Heal;
			Timer = gateSource.Timer;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write7BitEncodedInt(Heal);
		writer.Write7BitEncodedInt(Timer);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		Heal = reader.Read7BitEncodedInt();
		Timer = reader.Read7BitEncodedInt();
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		Color color = new Color(220, 180, 255, 0) * 0.1f * ((ModProjectile)this).Projectile.Opacity;
		float scaleOffset = 0.1f + pulseAmount;
		ProjectileExtras.DrawLikeVanilla(projectile, color, null, default(Vector2), null, default(Vector2), 0f, scaleOffset);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/DarkGatePro_Effect3", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(125, 100, 125, 0) * (0.05f + pulseAmount * 2f), ((ModProjectile)this).Projectile.rotation, new Vector2(36f, 36f), 1f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/DarkGatePro_Effect2", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(200, 180, 255, 75) * (0.2f + pulseAmount * 2f), rotate, new Vector2(30f, 30f), 1f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/DarkGatePro_Effect2", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(200, 180, 255, 75) * (0.5f - pulseAmount * 2f), 0f - rotate, new Vector2(30f, 30f), 1f, (SpriteEffects)1, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Main.LocalPlayer.HasBuff(ModContent.BuffType<ChaosState>()))
		{
			return new Color(255, 0, 0, 0) * 0.35f;
		}
		return new Color(255, 180, 255, 100) * 0.9f;
	}

	public override void AI()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (rotate == 0f)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 27, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 255, default(Color), 1.35f).noGravity = true;
			}
		}
		rotate += 0.05f;
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 27, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1.25f + Utils.NextFloat(Main.rand, -0.5f, 0.75f)).noGravity = true;
		}
		if (!pulseShift)
		{
			pulseAmount += 0.0025f;
			if (pulseAmount >= 0.15f)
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
