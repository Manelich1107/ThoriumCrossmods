using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class DevilsClawPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].TryGetMousePosition(out var mousePosition))
		{
			((Entity)((ModProjectile)this).Projectile).position = mousePosition - new Vector2(10f);
		}
		if (((ModProjectile)this).Projectile.timeLeft == 10 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int choice = Main.rand.Next(4);
			float x = ((Entity)((ModProjectile)this).Projectile).Center.X;
			float y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			int type = ModContent.ProjectileType<DevilsClawPro2>();
			int damage = (int)((double)((ModProjectile)this).Projectile.damage * 1.25);
			float kb = 1f;
			switch (choice)
			{
			case 0:
				Projectile.NewProjectile(source, x - 15f, y + 40f, (float)Main.rand.Next(-2, 2), -5f, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x, y + 40f, (float)Main.rand.Next(-2, 2), -5f, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x + 15f, y + 40f, (float)Main.rand.Next(-2, 2), -5f, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				break;
			case 1:
				Projectile.NewProjectile(source, x - 15f, y - 40f, (float)Main.rand.Next(-2, 2), 5f, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x, y - 40f, (float)Main.rand.Next(-2, 2), 5f, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x + 15f, y - 40f, (float)Main.rand.Next(-2, 2), 5f, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				break;
			case 2:
				Projectile.NewProjectile(source, x + 40f, y - 15f, -5f, (float)Main.rand.Next(-2, 2), type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x + 40f, y, -5f, (float)Main.rand.Next(-2, 2), type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x + 40f, y + 15f, -5f, (float)Main.rand.Next(-2, 2), type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				break;
			case 3:
				Projectile.NewProjectile(source, x - 40f, y - 15f, 5f, (float)Main.rand.Next(-2, 2), type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x - 40f, y, 5f, (float)Main.rand.Next(-2, 2), type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, x - 40f, y + 15f, 5f, (float)Main.rand.Next(-2, 2), type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				break;
			}
		}
	}
}
