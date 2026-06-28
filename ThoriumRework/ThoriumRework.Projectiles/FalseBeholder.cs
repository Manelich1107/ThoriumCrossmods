using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class FalseBeholder : ModProjectile
{
	public override string Texture => "ThoriumRework/NPCs/Coznix_Head_Alt";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().coznix;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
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
		((Entity)((ModProjectile)this).Projectile).width = 96;
		((Entity)((ModProjectile)this).Projectile).height = 96;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.scale = 1.25f;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 15)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 17;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 17;
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X));
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		target.AddBuff(22, 180, true, false);
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("SmiteBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 180, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		lightColor = new Color(225, 225, 225, 225) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		int frames = ((ModProjectile)this).Projectile.frame;
		if (frames < 0)
		{
			frames = 0;
		}
		Main.EntitySpriteDraw((Texture2D)ModContent.Request<Texture2D>("ThoriumRework/NPCs/Coznix_Head_Alt", (AssetRequestMode)2), center, (Rectangle?)new Rectangle(0, frames * 96, 96, 96), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(48f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw((Texture2D)ModContent.Request<Texture2D>("ThoriumRework/NPCs/Coznix_Eye", (AssetRequestMode)2), center, (Rectangle?)new Rectangle(0, 96, 96, 96), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(48f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		center -= Utils.RotatedBy(new Vector2((float)(6 * ((ModProjectile)this).Projectile.spriteDirection), 10f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.scale;
		Vector2 wingTimeFunction = Utils.RotatedBy(Vector2.UnitX, (double)(MathHelper.ToRadians((float)((Entity)((ModProjectile)this).Projectile).whoAmI) * 1.8f + Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) * 1.5f), default(Vector2));
		wingTimeFunction.X *= ((ModProjectile)this).Projectile.spriteDirection;
		frames = ((wingTimeFunction.X >= 0f && wingTimeFunction.Y < -0.85f) ? 1 : ((wingTimeFunction.X < 0f) ? ((wingTimeFunction.Y > 0.85f) ? 1 : 2) : 0));
		wingTimeFunction.Y = MathHelper.SmoothStep(-1f, 1f, (wingTimeFunction.Y + 1f) / 2f);
		Main.EntitySpriteDraw((Texture2D)ModContent.Request<Texture2D>("ThoriumRework/NPCs/Coznix_Wings_Alt", (AssetRequestMode)2), center, (Rectangle?)new Rectangle(0, frames * 48, 78, 48), lightColor, ((ModProjectile)this).Projectile.rotation + wingTimeFunction.Y * ((float)Math.PI / 4f) * 0.75f, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 6 : 72), 30f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		center = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2((float)(37 * ((ModProjectile)this).Projectile.spriteDirection), -12f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.scale - Main.screenPosition;
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindProjectiles.Add(index);
	}
}
