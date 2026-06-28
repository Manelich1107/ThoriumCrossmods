using Microsoft.Xna.Framework;
using Terraria;

namespace ThoriumMod.Core.Handlers.ScreenShakeHandler;

/// <summary>
/// Intended for clientside use with <see cref="T:ThoriumMod.Core.Handlers.ScreenShakeHandler.ScreenShakeSystem" />. Allows you do create screen shake effects
/// </summary>
public class ScreenShake
{
	protected readonly int duration;

	protected readonly float intensity;

	private readonly Vector2? epicenter;

	public Vector2 Epicenter => (Vector2)(((_003F?)epicenter) ?? ((Entity)Main.LocalPlayer).Center);

	public int Timer { get; protected set; }

	public bool UpdatedOnce { get; protected set; }

	/// <param name="duration">Duration of the screen shake in ticks, causes linear drop-off while ongoing</param>
	/// <param name="intensity">(Initial) radius of the screen shake in pixels</param>
	/// <param name="epicenter">For distance drop-off. Leave at null if shake should be focused on the player at all times</param>
	public ScreenShake(int duration, float intensity, Vector2? epicenter = null)
	{
		this.duration = duration;
		Timer = duration;
		this.intensity = intensity;
		this.epicenter = epicenter;
	}

	/// <summary>
	/// Decrements timer, sets UpdatedOnce to true so it can start applying
	/// </summary>
	/// <returns>true if timer decremented to 0, so it will be removed from the list of active screen shakes</returns>
	public virtual bool Update()
	{
		UpdatedOnce = true;
		Timer--;
		return Timer <= 0;
	}

	/// <summary>
	/// Calculates the final intensity based on timer, distance from epicenter, and starting intensity
	/// </summary>
	/// <param name="currentPosition">Current position to compare with the epicenter</param>
	public float GetIntensity(Vector2 currentPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		float distRatio = Vector2.DistanceSquared(Epicenter, currentPosition) / 1166400f;
		distRatio = 1f - Utils.Clamp<float>(distRatio, 0f, 1f);
		float timerRatio = (float)Timer / (float)duration;
		float usedIntensity = intensity;
		ModifyIntensity(ref distRatio, ref timerRatio, ref usedIntensity);
		return distRatio * timerRatio * usedIntensity;
	}

	/// <summary>
	/// Override in a custom class to modify or change the formula used to calculate final intensity
	/// </summary>
	/// <param name="distRatio">0f = too far away, 1f = directly in the epicenter</param>
	/// <param name="timerRatio">0f = screen shake about to stop, 1f = just started</param>
	/// <param name="intensity">default intensity (reference point: in the epicenter, just started)</param>
	protected virtual void ModifyIntensity(ref float distRatio, ref float timerRatio, ref float intensity)
	{
	}
}
