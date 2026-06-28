using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class TideDagger : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/Thrower/TideDagger";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 16);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			double rotOff = Utils.ToRotation(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center) - Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			if (rotOff > 3.1415927410125732)
			{
				rotOff -= 6.2831854820251465;
			}
			if (rotOff < -3.1415927410125732)
			{
				rotOff += 6.2831854820251465;
			}
			if (rotOff < 0.006000000052154064 && rotOff > -0.006000000052154064)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, rotOff * 0.006000000052154064, default(Vector2));
			}
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }))
		{
			ModBuff debuff = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("OceanicMaulBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 300, true, false);
			}
			if (FargoSouls.TryFind<ModBuff>("DefenselessBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 240, true, false);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min(15f, (float)((ModProjectile)this).Projectile.timeLeft) / 15f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f), ((ModProjectile)this).Projectile.scale * 0.75f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(100, 100, 100, 0) * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f), ((ModProjectile)this).Projectile.scale * 0.75f + (Utils.RotatedBy(Vector2.UnitY, (double)(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f)), default(Vector2)).X * 0.1f + 0.1f), (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(100, 100, 100, 0) * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width * 0.5f), ((ModProjectile)this).Projectile.scale * 0.75f + (Utils.RotatedBy(Vector2.UnitX, (double)(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f)), default(Vector2)).X * 0.1f + 0.1f), (SpriteEffects)0, 0f);
		return false;
	}
}
