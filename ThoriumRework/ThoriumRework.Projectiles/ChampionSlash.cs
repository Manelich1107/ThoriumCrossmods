using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ChampionSlash : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().champ;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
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
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override void AI()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
		((ModProjectile)this).Projectile.scale = npc.scale;
		((ModProjectile)this).Projectile.rotation = npc.rotation + (npc.localAI[0] + npc.localAI[1]) * (float)npc.spriteDirection;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center + Utils.RotatedBy(new Vector2((float)(9 * npc.spriteDirection), 2f), (double)npc.rotation, default(Vector2)) * npc.scale;
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)npc).direction;
		((ModProjectile)this).Projectile.spriteDirection = npc.spriteDirection;
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("DefenselessBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 180, true, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		((Color)(ref lightColor)).A = 0;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * MathHelper.SmoothStep(0f, 0.5f, MathHelper.SmoothStep(0f, 0.5f, Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 10f), default(Vector2)).Y)), ((ModProjectile)this).Projectile.rotation + MathHelper.SmoothStep((float)Math.PI * 3f / 8f, (float)Math.PI * 5f / 8f, (float)((ModProjectile)this).Projectile.timeLeft / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Vector2 newHitbox = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f * (float)((Entity)((ModProjectile)this).Projectile).direction) * 31f * ((ModProjectile)this).Projectile.scale * (float)((Entity)((ModProjectile)this).Projectile).direction;
		hitbox = new Rectangle((int)newHitbox.X - (int)(22f * ((ModProjectile)this).Projectile.scale), (int)newHitbox.Y - (int)(22f * ((ModProjectile)this).Projectile.scale), (int)(44f * ((ModProjectile)this).Projectile.scale), (int)(44f * ((ModProjectile)this).Projectile.scale));
	}

	public override bool CanHitPlayer(Player target)
	{
		return target.dashTime == 0;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
