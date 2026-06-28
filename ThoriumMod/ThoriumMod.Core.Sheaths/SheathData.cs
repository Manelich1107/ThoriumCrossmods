using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.ModSupport.ModSupportModules;

namespace ThoriumMod.Core.Sheaths;

public abstract class SheathData : ModType
{
	public virtual float DamageMultiplier => 1f;

	public virtual float MultihitPenalty => 0.5f;

	public virtual int Cooldown => 180;

	public virtual SoundStyle? HitSound => SoundID.Item71;

	public virtual int HitDustType => 1;

	public virtual int DustType => 0;

	public virtual int DustAlpha => 0;

	public virtual float DustScale => 1f;

	public int Type { get; internal set; }

	protected override void Register()
	{
		Type = SheathDataLoader.Register(this);
	}

	public sealed override void SetupContent()
	{
		((ModType)this).SetStaticDefaults();
	}

	public bool CanTriggerStrike(Player player, NPC target, int timer)
	{
		if (Sets.ProjectileNPC[target.type])
		{
			return false;
		}
		if (timer < Cooldown)
		{
			return false;
		}
		return CanTriggerStrikeOnNPC(player, target);
	}

	protected virtual bool CanTriggerStrikeOnNPC(Player player, NPC target)
	{
		return true;
	}

	public virtual bool PreApplyDamageFormula(Player player, NPC target, ref HitModifiers modifiers, int hitCount)
	{
		return true;
	}

	public void Strike(Player player, NPC target, HitInfo hit, int damageDone, int hitCount)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		DoStrikeEffects(player, target, hitCount);
		OnHit(player, target, hit, damageDone, hitCount);
	}

	private void DoStrikeEffects(Player player, NPC target, int hitCount)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (hitCount != 0)
		{
			return;
		}
		SoundStyle? hitSound = HitSound;
		SoundEngine.PlaySound(ref hitSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		if (HitDustType > -1)
		{
			for (int i = 0; i < 10; i++)
			{
				Dust obj = Dust.NewDustDirect(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, HitDustType, 0f, 0f, 100, default(Color), 1f);
				obj.velocity *= Utils.NextFloat(Main.rand) * 2f + 0.5f;
				obj.scale = Utils.NextFloat(Main.rand) + 1.5f;
				obj.fadeIn = 1f;
				obj.noGravity = true;
			}
		}
	}

	protected virtual void OnHit(Player player, NPC target, HitInfo hit, int damageDone, int hitCount)
	{
	}

	public static bool ValidItem(Item item)
	{
		Item origItem = ContentSamples.ItemsByType[item.type];
		if (origItem.damage > 0 && !origItem.noMelee)
		{
			return origItem.CountsAsClass(DamageClass.Melee);
		}
		return false;
	}

	public static bool MeleeButNotValidItem(Item item)
	{
		Item origItem = ContentSamples.ItemsByType[item.type];
		if (origItem.damage > 0 && origItem.noMelee)
		{
			return origItem.CountsAsClass(DamageClass.Melee);
		}
		return false;
	}

	public void HandleStrikeCooldown(Player player, ref int timer)
	{
		int maxTimer = Cooldown;
		if (timer < maxTimer)
		{
			DoStrikeReadyEffects(player, timer, maxTimer);
			timer++;
			if (NewBeginningsSupportHelper.PlayerHasOrigin(player, "Ronin") && Math.Abs(((Entity)player).velocity.X) <= 0.005f && Math.Abs(((Entity)player).velocity.Y) <= 0.005f && timer < maxTimer)
			{
				timer++;
			}
		}
		else
		{
			player.AddBuff(ModContent.BuffType<SheathBuff>(), 2, true, false);
		}
	}

	private void DoStrikeReadyEffects(Player player, int timer, int maxTimer)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (timer != maxTimer - 1 || Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.MaxMana, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		int dustType = DustType;
		if (dustType > 0)
		{
			float count = 30f;
			for (int i = 0; (float)i < count; i++)
			{
				Vector2 vector = Vector2.Zero;
				vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / count), default(Vector2)) * new Vector2(28f, 28f);
				vector = Utils.RotatedBy(vector, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				Dust obj = Dust.NewDustDirect(((Entity)player).Center, 0, 0, dustType, 0f, 0f, DustAlpha, default(Color), DustScale);
				obj.noGravity = true;
				obj.position = ((Entity)player).Center + vector;
				obj.velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector, Vector2.UnitY) * 1f;
			}
		}
	}
}
