using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossBoreanStrider;

[LegacyName(new string[] { "GlacierFang" })]
public class Glacier : ModItem
{
	public override void SetDefaults()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 50;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 111, 0f, 0f, 0, default(Color), 0.75f);
		Main.dust[dust].noGravity = true;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(ModContent.BuffType<Freezing>(), 120, false);
		}
		if (thoriumPlayer.itemGlacierCooldown <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 15; k++)
			{
				int dust = Dust.NewDust(((Entity)target).Center, 10, 10, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 175, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
			IEntitySource source_OnHit = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
			int offSet = ((((Entity)player).direction > 0) ? 30 : (-30));
			float dirSpeed = ((((Entity)player).direction > 0) ? 8f : (-8f));
			Projectile.NewProjectile(source_OnHit, ((Entity)player).Center.X + (float)offSet, ((Entity)player).Bottom.Y - 20f, dirSpeed, 0f, ModContent.ProjectileType<GlacierPro>(), (int)((float)((HitInfo)(ref hit)).SourceDamage * 0.5f), hit.Knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			thoriumPlayer.itemGlacierCooldown = 240;
		}
	}
}
