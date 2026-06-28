using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Enemy;

public class BloodMagePro : ModProjectile
{
	public int NPCWhoAmI { get; private set; } = -1;

	public bool HasNPCWhoAmI
	{
		get
		{
			if (NPCWhoAmI > -1)
			{
				return NPCWhoAmI < Main.maxNPCs;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 12;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 108;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			NPC npc = (NPC)(object)((entity is NPC) ? entity : null);
			if (npc != null)
			{
				NPCWhoAmI = ((Entity)npc).whoAmI;
			}
		}
	}

	public override void AI()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		if (!HasNPCWhoAmI)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		NPC npc = Main.npc[NPCWhoAmI];
		if (!((Entity)npc).active || npc.confused)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Top + new Vector2(0f, -25f);
		((ModProjectile)this).Projectile.gfxOffY = npc.gfxOffY;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.7f, 0.1f, 0.8f);
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-75, 76), (float)Main.rand.Next(-75, 76));
		Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - 15f, ((Entity)((ModProjectile)this).Projectile).Center.Y - 15f) + offset, 30, 30, 183, 0f, 0f, 0, default(Color), 1.5f);
		obj.noGravity = true;
		obj.velocity = -offset * 0.075f;
		((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
		Dust obj2 = Dust.NewDustDirect(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - 15f, ((Entity)((ModProjectile)this).Projectile).Center.Y - 15f) + offset, 30, 30, 5, 0f, 0f, 150, default(Color), 1.35f);
		obj2.noGravity = true;
		obj2.velocity = -offset * 0.05f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
		{
			((ModProjectile)this).Projectile.frame = Main.projFrames[((ModProjectile)this).Projectile.type] - 1;
		}
	}
}
