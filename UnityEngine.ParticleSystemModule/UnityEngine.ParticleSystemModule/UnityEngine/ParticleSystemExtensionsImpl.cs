using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000074 RID: 116
	public class ParticleSystemExtensionsImpl
	{
		// Token: 0x06000203 RID: 515 RVA: 0x0000785D File Offset: 0x00005A5D
		public static int GetSafeCollisionEventSize(ParticleSystem ps)
		{
			return ParticleSystemExtensionsImpl.GetSafeCollisionEventSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ps));
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000078DB File Offset: 0x00005ADB
		public static int GetCollisionEventsDeprecated(ParticleSystem ps, GameObject go, [Out] Il2CppStructArray<ParticleCollisionEvent> collisionEvents)
		{
			return ParticleSystemExtensionsImpl.GetCollisionEventsDeprecatedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ps), IL2CPP.Il2CppObjectBaseToPtr(go), IL2CPP.Il2CppObjectBaseToPtr(collisionEvents));
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00007902 File Offset: 0x00005B02
		public static int GetSafeTriggerParticlesSize(ParticleSystem ps, int type)
		{
			return ParticleSystemExtensionsImpl.GetSafeTriggerParticlesSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ps), type);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000791B File Offset: 0x00005B1B
		public static int GetCollisionEvents(ParticleSystem ps, GameObject go, List<ParticleCollisionEvent> collisionEvents)
		{
			return ParticleSystemExtensionsImpl.GetCollisionEventsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ps), IL2CPP.Il2CppObjectBaseToPtr(go), IL2CPP.Il2CppObjectBaseToPtr(collisionEvents));
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00007942 File Offset: 0x00005B42
		public static int GetTriggerParticles(ParticleSystem ps, int type, List<ParticleSystem.Particle> particles)
		{
			return ParticleSystemExtensionsImpl.GetTriggerParticlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ps), type, IL2CPP.Il2CppObjectBaseToPtr(particles));
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00007964 File Offset: 0x00005B64
		public static void SetTriggerParticles(ParticleSystem ps, int type, List<ParticleSystem.Particle> particles, int offset, int count)
		{
			ParticleSystemExtensionsImpl.SetTriggerParticlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ps), type, IL2CPP.Il2CppObjectBaseToPtr(particles), offset, count);
		}

		// Token: 0x0400014A RID: 330
		private static readonly ParticleSystemExtensionsImpl.GetSafeCollisionEventSizeDelegate GetSafeCollisionEventSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemExtensionsImpl.GetSafeCollisionEventSizeDelegate>("UnityEngine.ParticleSystemExtensionsImpl::GetSafeCollisionEventSize");

		// Token: 0x0400014B RID: 331
		private static readonly ParticleSystemExtensionsImpl.GetCollisionEventsDeprecatedDelegate GetCollisionEventsDeprecatedDelegateField = IL2CPP.ResolveICall<ParticleSystemExtensionsImpl.GetCollisionEventsDeprecatedDelegate>("UnityEngine.ParticleSystemExtensionsImpl::GetCollisionEventsDeprecated");

		// Token: 0x0400014C RID: 332
		private static readonly ParticleSystemExtensionsImpl.GetSafeTriggerParticlesSizeDelegate GetSafeTriggerParticlesSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemExtensionsImpl.GetSafeTriggerParticlesSizeDelegate>("UnityEngine.ParticleSystemExtensionsImpl::GetSafeTriggerParticlesSize");

		// Token: 0x0400014D RID: 333
		private static readonly ParticleSystemExtensionsImpl.GetCollisionEventsDelegate GetCollisionEventsDelegateField = IL2CPP.ResolveICall<ParticleSystemExtensionsImpl.GetCollisionEventsDelegate>("UnityEngine.ParticleSystemExtensionsImpl::GetCollisionEvents");

		// Token: 0x0400014E RID: 334
		private static readonly ParticleSystemExtensionsImpl.GetTriggerParticlesDelegate GetTriggerParticlesDelegateField = IL2CPP.ResolveICall<ParticleSystemExtensionsImpl.GetTriggerParticlesDelegate>("UnityEngine.ParticleSystemExtensionsImpl::GetTriggerParticles");

		// Token: 0x0400014F RID: 335
		private static readonly ParticleSystemExtensionsImpl.SetTriggerParticlesDelegate SetTriggerParticlesDelegateField = IL2CPP.ResolveICall<ParticleSystemExtensionsImpl.SetTriggerParticlesDelegate>("UnityEngine.ParticleSystemExtensionsImpl::SetTriggerParticles");

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x0600020B RID: 523
		private delegate int GetSafeCollisionEventSizeDelegate(IntPtr ps);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x0600020D RID: 525
		private delegate int GetCollisionEventsDeprecatedDelegate(IntPtr ps, IntPtr go, [Out] IntPtr collisionEvents);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x0600020F RID: 527
		private delegate int GetSafeTriggerParticlesSizeDelegate(IntPtr ps, int type);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x06000211 RID: 529
		private delegate int GetCollisionEventsDelegate(IntPtr ps, IntPtr go, IntPtr collisionEvents);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x06000213 RID: 531
		private delegate int GetTriggerParticlesDelegate(IntPtr ps, int type, IntPtr particles);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x06000215 RID: 533
		private delegate void SetTriggerParticlesDelegate(IntPtr ps, int type, IntPtr particles, int offset, int count);
	}
}
