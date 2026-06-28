using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class DyingReality : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Type] = -1;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 3200;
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
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 5;
		((ModProjectile)this).Projectile.timeLeft = 600;
	}

	public override void AI()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (!NPC.AnyNPCs(ModLoader.GetMod("ThoriumMod").Find<ModNPC>("DreamEater").Type))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.timeLeft % 10 == 0 && ((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			for (int i = ((ModProjectile)this).Projectile.oldPos.Length - 1; i > 0; i--)
			{
				((ModProjectile)this).Projectile.oldPos[i] = ((ModProjectile)this).Projectile.oldPos[i - 1];
			}
			((ModProjectile)this).Projectile.oldPos[0] = ((Entity)((ModProjectile)this).Projectile).Center;
			if (Main.netMode != 1)
			{
				if ((((ModProjectile)this).Projectile.ai[0] -= 1f) % 10f == 0f)
				{
					Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(Utils.NextBool(Main.rand, 2) ? ((float)Math.PI / 4f) : (-(float)Math.PI / 4f)), default(Vector2)) * 0.5f, ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, ((ModProjectile)this).Projectile.ai[1], 0f).timeLeft = ((ModProjectile)this).Projectile.timeLeft;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 4f) * (float)((((ModProjectile)this).Projectile.timeLeft % 20 == 0) ? 1 : (-1)) * 0.5f), default(Vector2));
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (((ModProjectile)this).Projectile.ai[1] < (float)(((ModProjectile)this).Projectile.oldPos.Length - 1))
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 51)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 5;
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (target.HasBuff(ModContent.BuffType<LucidRetaliation>()))
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 30f, Main.rgbToHsl(Color.Purple).X, 0f);
			Main.projectile[p].localAI[0] = 1f;
			Main.projectile[p].localAI[1] = 0f;
			target.ClearBuff(ModContent.BuffType<LucidRetaliation>());
		}
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("FlamesoftheUniverseBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 240, true, false);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		bool trailHit = false;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			trailHit |= ((Rectangle)(ref targetHitbox)).Intersects(new Rectangle((int)((ModProjectile)this).Projectile.oldPos[i].X, (int)((ModProjectile)this).Projectile.oldPos[i].Y, projHitbox.Width, projHitbox.Height));
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox) || trailHit;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		float size = ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[0] - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2, texture.Width, texture.Height / 2), new Color(255, 255, 255, 0), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[0] - ((ModProjectile)this).Projectile.oldPos[1]) - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(size * 0.75f, 1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[0] - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2, 10, texture.Height / 2), Color.Black, Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[0] - ((ModProjectile)this).Projectile.oldPos[1]) - (float)Math.PI / 2f, new Vector2(5f, -1f), new Vector2(size * 0.75f, 1f), (SpriteEffects)0, 0f);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			if (i > 0 && ((ModProjectile)this).Projectile.oldPos[i] != ((ModProjectile)this).Projectile.oldPos[i - 1] && ((ModProjectile)this).Projectile.oldPos[i] != Vector2.Zero)
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i - 1] - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), new Color(255, 255, 255, 0), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) - (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f, 0f), new Vector2(size, Vector2.Distance(((ModProjectile)this).Projectile.oldPos[i], ((ModProjectile)this).Projectile.oldPos[i - 1])), (SpriteEffects)0, 0f);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i - 1] - Main.screenPosition, (Rectangle?)new Rectangle(31, texture.Height / 2 - 1, 10, 1), Color.Black, Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) - (float)Math.PI / 2f, new Vector2(5f, 0f), new Vector2(size * 0.75f, Vector2.Distance(((ModProjectile)this).Projectile.oldPos[i], ((ModProjectile)this).Projectile.oldPos[i - 1])), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	public override bool? CanDamage()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero))
		{
			return false;
		}
		return null;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
