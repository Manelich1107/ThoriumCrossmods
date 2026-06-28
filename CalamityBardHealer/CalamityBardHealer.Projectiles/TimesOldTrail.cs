using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Projectiles;

public class TimesOldTrail : ModProjectile
{
	private Vector2 lastInkPoint = new Vector2(0f, 0f);

	private List<Vector2> inkPoints = new List<Vector2>();

	private List<Color> colorPoints = new List<Color>();

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityHunt");
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 8;
		((ModProjectile)this).Projectile.penetrate = -1;
	}

	public override void AI()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!(lastInkPoint == Vector2.Zero))
		{
			inkPoints.Add(lastInkPoint);
			lastInkPoint = Vector2.Zero;
			colorPoints.Add(Main.DiscoColor);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		if (inkPoints == null || inkPoints.Count == 0)
		{
			return false;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		float fadeOut = MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 10f);
		for (int i = 0; i < inkPoints.Count; i++)
		{
			Main.EntitySpriteDraw(texture, inkPoints[i] + offset, (Rectangle?)null, colorPoints[i], 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut, (SpriteEffects)0, 0f);
		}
		for (int j = 1; j < inkPoints.Count; j++)
		{
			if (!Utils.HasNaNs(inkPoints[j]) && inkPoints[j] != Vector2.Zero)
			{
				Vector2 val = inkPoints[j] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color val3 = Color.Lerp(colorPoints[j], colorPoints[j - 1], 0.5f);
				float num = Utils.ToRotation(inkPoints[j] - inkPoints[j - 1]);
				Vector2 val4 = new Vector2(2f, (float)texture.Height) * 0.5f;
				Vector2 val5 = inkPoints[j - 1] - inkPoints[j];
				Main.EntitySpriteDraw(texture, val, val2, val3, num, val4, new Vector2(((Vector2)(ref val5)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (inkPoints == null || inkPoints.Count == 0)
		{
			return null;
		}
		bool trailHit = false;
		for (int i = 0; i < inkPoints.Count; i++)
		{
			trailHit |= ((Rectangle)(ref targetHitbox)).Intersects(new Rectangle((int)inkPoints[i].X, (int)inkPoints[i].Y, projHitbox.Width, projHitbox.Height));
		}
		return trailHit;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ModItem modItem = player.HeldItem.ModItem;
		ScytheItem s = (ScytheItem)(object)((modItem is ScytheItem) ? modItem : null);
		if (s != null)
		{
			player.AddBuff(ModContent.BuffType<SoulEssence>(), 1800, true, false);
			CombatText.NewText(((Entity)target).Hitbox, new Color(100, 255, 200), s.scytheSoulCharge, false, true);
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			modPlayer.soulEssence += s.scytheSoulCharge;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!(lastInkPoint == Vector2.Zero))
		{
			writer.Write(lastInkPoint.X);
			writer.Write(lastInkPoint.Y);
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!(lastInkPoint == Vector2.Zero))
		{
			lastInkPoint.X = reader.ReadSingle();
			lastInkPoint.Y = reader.ReadSingle();
		}
	}

	public void AddPoint(Vector2 inkPoint)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			lastInkPoint = inkPoint;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		((ModProjectile)this).AI();
	}
}
