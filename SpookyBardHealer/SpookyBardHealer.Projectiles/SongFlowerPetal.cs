using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpookyBardHealer.Projectiles;

public class SongFlowerPetal : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] > 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] -= 1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		}
		else
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.3f;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 17;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 1f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 shootDir = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref oldVelocity)).Length();
			float maxRange = 640f;
			int who = 0;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center - oldVelocity, 0, 0, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height) && ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
				{
					maxRange = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
					who = ((Entity)npc).whoAmI + 1;
				}
			}
			if (who > 0)
			{
				shootDir = Vector2.Normalize(((Entity)Main.npc[who - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref shootDir)).Length();
			}
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, shootDir, ModContent.ProjectileType<SongFlowerFlower>(), (int)MathHelper.Lerp((float)((ModProjectile)this).Projectile.damage, (float)((ModProjectile)this).Projectile.damage * 0.15f, MathHelper.Min(((ModProjectile)this).Projectile.localAI[0] / 120f, 1f)), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, (float)who, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if ((((ModProjectile)this).Projectile.ai[2] += 1f) < (float)(1 + Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().bardBounceBonus))
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
			}
			((ModProjectile)this).Projectile.localAI[0] = 40f * (float)Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().bardBounceBonus;
			return false;
		}
		return true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
