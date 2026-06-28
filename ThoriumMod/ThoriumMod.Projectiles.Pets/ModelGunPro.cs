using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class ModelGunPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__PetPreview;
	}

	public int yOffset;

	public bool spawnCheck = true;

	public override void SetStaticDefaults()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 0, 4, false).WithOffset(0f, -18f).WhenSelected((int?)0, (int?)Main.projFrames[((ModProjectile)this).Projectile.type], (int?)10, (bool?)null)
			.WithSpriteDirection(1);
		object obj2 = _003C_003EO._003C0_003E__PetPreview;
		if (obj2 == null)
		{
			CustomAnimationCode val = PetPreview;
			_003C_003EO._003C0_003E__PetPreview = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public static void PetPreview(Projectile proj, bool walking)
	{
		ModelGunPro pet = (ModelGunPro)(object)proj.ModProjectile;
		if (walking)
		{
			pet.UpdateYOffset();
		}
		else
		{
			pet.yOffset = 0;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 36;
		((Entity)((ModProjectile)this).Projectile).height = 36;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length) * ((ModProjectile)this).Projectile.Opacity;
			Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Pets/ModelGunPro_Effect", (AssetRequestMode)2).Value, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - (float)(((ModProjectile)this).Projectile.spriteDirection * 8), ((Entity)((ModProjectile)this).Projectile).Center.Y - 12f - (float)yOffset) - Main.screenPosition, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0), 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petPersona = false;
		}
		if (modPlayer.petPersona)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (spawnCheck)
		{
			SpawnEffects(player);
			spawnCheck = false;
		}
		if (((ModProjectile)this).Projectile.Opacity < 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.Opacity += 0.05f;
		}
		UpdateYOffset();
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		if (((Entity)player).direction == 1)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 44f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X + 8f;
		}
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 54f;
	}

	public void UpdateYOffset()
	{
		((ModProjectile)this).Projectile.ai[0] += 0.05f;
		if (((ModProjectile)this).Projectile.ai[0] > (float)Math.PI * 2f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		yOffset = (int)(Math.Sin(((ModProjectile)this).Projectile.ai[0]) * 4.0);
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 10)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	private void SpawnEffects(Player player)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		SoundStyle item = SoundID.Item68;
		((SoundStyle)(ref item)).PitchVariance = 0.15f;
		SoundStyle val = ((SoundStyle)(ref item)).WithVolumeScale(0.75f);
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		((ModProjectile)this).Projectile.Opacity = 0f;
		for (int i = 0; i < 15; i++)
		{
			Vector2 vector = Vector2.UnitY * -4f;
			vector = Utils.RotatedByRandom(Utils.RotatedBy(vector, (double)(-(float)Math.PI / 2f * (float)((Entity)player).direction), default(Vector2)), (double)MathHelper.ToRadians(10f));
			Dust.NewDustDirect(new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y - 16f), 10, 10, 68, vector.X, vector.Y, 255, default(Color), 2.5f).noGravity = true;
		}
	}
}
