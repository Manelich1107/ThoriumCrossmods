using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace SpookyBardHealer.Projectiles;

public class Olfactor : ScythePro
{
	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(126f);
		base.dustCount = 2;
		base.dustType = 184;
		base.dustOffset = new Vector2(-32f, 32f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		return false;
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		dust.velocity += Utils.NextVector2Circular(Main.rand, 2f, 2f);
		dust.position += Utils.NextVector2Circular(Main.rand, 2f, 2f);
		dust.alpha = 125;
		dust.noGravity = true;
	}

	public override void SafeAI()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		if (!((((ModProjectile)this).Projectile.ai[1] += 1f) >= 10f))
		{
			return;
		}
		NPC npc = null;
		float maxRange = 360f;
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC targets = enumerator.Current;
			if (targets.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)targets).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
			{
				maxRange = ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)targets).Center);
				npc = targets;
			}
		}
		if (npc != null)
		{
			Vector2 vector = ((Entity)npc).Center + ((Entity)npc).velocity - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 12f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 184, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 125, default(Color), 1f);
				Main.dust[dust].alpha = 125;
				Main.dust[dust].noGravity = true;
			}
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<OlfactorySnot>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
	}
}
