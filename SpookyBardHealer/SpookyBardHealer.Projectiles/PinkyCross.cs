using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class PinkyCross : ModProjectile
{
	private List<int> hitEnemies = new List<int>();

	public override string GlowTexture => "Terraria/Images/Extra_89";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 86;
		((Entity)((ModProjectile)this).Projectile).height = 86;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 17;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 1;
		((ModProjectile)this).Projectile.ArmorPenetration = 10;
	}

	public override void AI()
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((Entity)player).active && !player.dead && player.itemAnimation != 0 && player.HeldItem.ModItem is global::SpookyBardHealer.Items.PinkyCross)
		{
			((ModProjectile)this).Projectile.timeLeft = 17;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 24)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 4;
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 17;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha -= 17;
		}
		if (player.itemTime == 1)
		{
			hitEnemies.Clear();
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && (((Entity)npc).Distance(Main.MouseWorld) < 320f || Math.Abs(Utils.ToRotation(((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center) - Utils.ToRotation(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center)) < (float)Math.PI / 10f))
				{
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
					((ModProjectile)this).Projectile.Damage();
					hitEnemies.Add(((Entity)npc).whoAmI);
				}
			}
		}
		player.compositeFrontArm.enabled = ((ModProjectile)this).Projectile.timeLeft > 2;
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
		player.compositeFrontArm.rotation = ((ModProjectile)this).Projectile.Opacity * ((float)Math.PI / 4f) * 2.5f * (float)((Entity)player).direction;
		player.compositeBackArm.enabled = ((ModProjectile)this).Projectile.timeLeft > 2;
		player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
		player.compositeBackArm.rotation = ((ModProjectile)this).Projectile.Opacity * ((float)Math.PI / 4f) * 2.5f * (float)(-((Entity)player).direction);
		player.lifeRegen += hitEnemies.Count;
		player.lifeRegenTime += (float)hitEnemies.Count;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Top;
		((Entity)((ModProjectile)this).Projectile).position.Y -= ((ModProjectile)this).Projectile.Opacity * 50f;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (target.boss)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 2f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Rectangle frame = default(Rectangle);
		((Rectangle)(ref frame))._002Ector(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type] - 2);
		Vector2 origin = new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type] - 2)) / 2f;
		float glow = (float)Math.Sin(Main.GlobalTimeWrappedHourly * (float)Math.PI);
		Vector2 val;
		for (int i = 0; i < 4; i++)
		{
			Texture2D obj = texture;
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 unitY = Vector2.UnitY;
			double num = (float)Math.PI / 2f * (float)i;
			val = default(Vector2);
			Main.EntitySpriteDraw(obj, center + Utils.RotatedBy(unitY, num, val) * glow * 4f - Main.screenPosition, (Rectangle?)frame, ((glow < 0f) ? new Color(0, 0, 255, 0) : new Color(255, 0, 0, 0)) * ((ModProjectile)this).Projectile.Opacity, 0f, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, lightColor * ((ModProjectile)this).Projectile.Opacity, 0f, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float eyeFlash = (float)player.itemTime / (float)player.itemTimeMax;
		Vector2 center2 = ((Entity)((ModProjectile)this).Projectile).Top + Vector2.UnitY * 35f;
		foreach (int i2 in hitEnemies)
		{
			Texture2D obj2 = texture;
			Vector2 val2 = center2 - Main.screenPosition;
			Rectangle? val3 = new Rectangle(0, 0, texture.Width, texture.Height / 2);
			Color val4 = new Color(255, 0, 0, 0) * eyeFlash;
			float num2 = Utils.ToRotation(center2 - ((Entity)Main.npc[i2]).Center) - (float)Math.PI / 2f;
			Vector2 val5 = Utils.Size(texture) * 0.5f;
			float scale = ((ModProjectile)this).Projectile.scale;
			float num3 = eyeFlash * (Main.npc[i2].boss ? 0.9f : 0.75f);
			val = center2 - ((Entity)Main.npc[i2]).Center;
			Main.EntitySpriteDraw(obj2, val2, val3, val4, num2, val5, scale * new Vector2(num3, ((Vector2)(ref val)).Length() / (float)(texture.Height / 2 - 15)), (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)Main.npc[i2]).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * eyeFlash, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f) - (float)i2, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f, 1.75f) * eyeFlash, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture, ((Entity)Main.npc[i2]).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * eyeFlash, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f) - (float)i2 + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f, 1.75f) * eyeFlash, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, center2 - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * eyeFlash, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f) - (float)((Entity)player).whoAmI, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f, 1.75f) * eyeFlash, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, center2 - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * eyeFlash, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f) - (float)((Entity)player).whoAmI + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f, 1.75f) * eyeFlash, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		if (Main.player[((ModProjectile)this).Projectile.owner].itemTime != 1)
		{
			return false;
		}
		return null;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
