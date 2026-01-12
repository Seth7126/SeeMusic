using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Jobs;

namespace UnityEngine.Animations
{
	// Token: 0x02000231 RID: 561
	public static class AnimatorJobExtensions
	{
		// Token: 0x06000968 RID: 2408 RVA: 0x00010849 File Offset: 0x0000EA49
		public static void AddJobDependency(Animator animator, JobHandle jobHandle)
		{
			AnimatorJobExtensions.InternalAddJobDependency(animator, jobHandle);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00010854 File Offset: 0x0000EA54
		public static TransformStreamHandle BindStreamTransform(Animator animator, Transform transform)
		{
			TransformStreamHandle transformStreamHandle = default(TransformStreamHandle);
			AnimatorJobExtensions.InternalBindStreamTransform(animator, transform, out transformStreamHandle);
			return transformStreamHandle;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001087C File Offset: 0x0000EA7C
		public static PropertyStreamHandle BindStreamProperty(Animator animator, Transform transform, Type type, string property)
		{
			return AnimatorJobExtensions.BindStreamProperty(animator, transform, type, property, false);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00010898 File Offset: 0x0000EA98
		public static PropertyStreamHandle BindCustomStreamProperty(Animator animator, string property, CustomStreamPropertyType type)
		{
			PropertyStreamHandle propertyStreamHandle = default(PropertyStreamHandle);
			AnimatorJobExtensions.InternalBindCustomStreamProperty(animator, property, type, out propertyStreamHandle);
			return propertyStreamHandle;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000108C0 File Offset: 0x0000EAC0
		public static PropertyStreamHandle BindStreamProperty(Animator animator, Transform transform, Type type, string property, bool isObjectReference)
		{
			PropertyStreamHandle propertyStreamHandle = default(PropertyStreamHandle);
			AnimatorJobExtensions.InternalBindStreamProperty(animator, transform, type, property, isObjectReference, out propertyStreamHandle);
			return propertyStreamHandle;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000108EC File Offset: 0x0000EAEC
		public static TransformSceneHandle BindSceneTransform(Animator animator, Transform transform)
		{
			TransformSceneHandle transformSceneHandle = default(TransformSceneHandle);
			AnimatorJobExtensions.InternalBindSceneTransform(animator, transform, out transformSceneHandle);
			return transformSceneHandle;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00010914 File Offset: 0x0000EB14
		public static PropertySceneHandle BindSceneProperty(Animator animator, Transform transform, Type type, string property)
		{
			return AnimatorJobExtensions.BindSceneProperty(animator, transform, type, property, false);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00010930 File Offset: 0x0000EB30
		public static PropertySceneHandle BindSceneProperty(Animator animator, Transform transform, Type type, string property, bool isObjectReference)
		{
			PropertySceneHandle propertySceneHandle = default(PropertySceneHandle);
			AnimatorJobExtensions.InternalBindSceneProperty(animator, transform, type, property, isObjectReference, out propertySceneHandle);
			return propertySceneHandle;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0001095C File Offset: 0x0000EB5C
		public static bool OpenAnimationStream(Animator animator, ref AnimationStream stream)
		{
			return AnimatorJobExtensions.InternalOpenAnimationStream(animator, ref stream);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00010975 File Offset: 0x0000EB75
		public static void CloseAnimationStream(Animator animator, ref AnimationStream stream)
		{
			AnimatorJobExtensions.InternalCloseAnimationStream(animator, ref stream);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00010980 File Offset: 0x0000EB80
		public static void ResolveAllStreamHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalResolveAllStreamHandles(animator);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0001098A File Offset: 0x0000EB8A
		public static void ResolveAllSceneHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalResolveAllSceneHandles(animator);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00010994 File Offset: 0x0000EB94
		public static void UnbindAllHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalUnbindAllStreamHandles(animator);
			AnimatorJobExtensions.InternalUnbindAllSceneHandles(animator);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000109A5 File Offset: 0x0000EBA5
		public static void UnbindAllStreamHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalUnbindAllStreamHandles(animator);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x000109AF File Offset: 0x0000EBAF
		public static void UnbindAllSceneHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalUnbindAllSceneHandles(animator);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x000109B9 File Offset: 0x0000EBB9
		public static void InternalAddJobDependency(Animator animator, JobHandle jobHandle)
		{
			AnimatorJobExtensions.InternalAddJobDependency_Injected(animator, ref jobHandle);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000109C3 File Offset: 0x0000EBC3
		public static void InternalBindStreamTransform(Animator animator, Transform transform, out TransformStreamHandle transformStreamHandle)
		{
			AnimatorJobExtensions.InternalBindStreamTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), IL2CPP.Il2CppObjectBaseToPtr(transform), out transformStreamHandle);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00010AA9 File Offset: 0x0000ECA9
		public static void InternalBindStreamProperty(Animator animator, Transform transform, Type type, string property, bool isObjectReference, out PropertyStreamHandle propertyStreamHandle)
		{
			AnimatorJobExtensions.InternalBindStreamPropertyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), IL2CPP.Il2CppObjectBaseToPtr(transform), IL2CPP.Il2CppObjectBaseToPtr(type), IL2CPP.ManagedStringToIl2Cpp(property), isObjectReference, out propertyStreamHandle);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00010AE1 File Offset: 0x0000ECE1
		public static void InternalBindCustomStreamProperty(Animator animator, string property, CustomStreamPropertyType propertyType, out PropertyStreamHandle propertyStreamHandle)
		{
			AnimatorJobExtensions.InternalBindCustomStreamPropertyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), IL2CPP.ManagedStringToIl2Cpp(property), propertyType, out propertyStreamHandle);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00010B07 File Offset: 0x0000ED07
		public static void InternalBindSceneTransform(Animator animator, Transform transform, out TransformSceneHandle transformSceneHandle)
		{
			AnimatorJobExtensions.InternalBindSceneTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), IL2CPP.Il2CppObjectBaseToPtr(transform), out transformSceneHandle);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00010B29 File Offset: 0x0000ED29
		public static void InternalBindSceneProperty(Animator animator, Transform transform, Type type, string property, bool isObjectReference, out PropertySceneHandle propertySceneHandle)
		{
			AnimatorJobExtensions.InternalBindScenePropertyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), IL2CPP.Il2CppObjectBaseToPtr(transform), IL2CPP.Il2CppObjectBaseToPtr(type), IL2CPP.ManagedStringToIl2Cpp(property), isObjectReference, out propertySceneHandle);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00010B61 File Offset: 0x0000ED61
		public static bool InternalOpenAnimationStream(Animator animator, ref AnimationStream stream)
		{
			return AnimatorJobExtensions.InternalOpenAnimationStreamDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), ref stream);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00010B7A File Offset: 0x0000ED7A
		public static void InternalCloseAnimationStream(Animator animator, ref AnimationStream stream)
		{
			AnimatorJobExtensions.InternalCloseAnimationStreamDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), ref stream);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00010B93 File Offset: 0x0000ED93
		public static void InternalResolveAllStreamHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalResolveAllStreamHandlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator));
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00010BA8 File Offset: 0x0000EDA8
		public static void InternalResolveAllSceneHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalResolveAllSceneHandlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator));
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00010BBD File Offset: 0x0000EDBD
		public static void InternalUnbindAllStreamHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalUnbindAllStreamHandlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator));
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00010BD2 File Offset: 0x0000EDD2
		public static void InternalUnbindAllSceneHandles(Animator animator)
		{
			AnimatorJobExtensions.InternalUnbindAllSceneHandlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator));
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00010BE7 File Offset: 0x0000EDE7
		public static void InternalAddJobDependency_Injected(Animator animator, ref JobHandle jobHandle)
		{
			AnimatorJobExtensions.InternalAddJobDependency_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(animator), ref jobHandle);
		}

		// Token: 0x040003F3 RID: 1011
		private static readonly AnimatorJobExtensions.InternalBindStreamTransformDelegate InternalBindStreamTransformDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalBindStreamTransformDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalBindStreamTransform");

		// Token: 0x040003F4 RID: 1012
		private static readonly AnimatorJobExtensions.InternalBindStreamPropertyDelegate InternalBindStreamPropertyDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalBindStreamPropertyDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalBindStreamProperty");

		// Token: 0x040003F5 RID: 1013
		private static readonly AnimatorJobExtensions.InternalBindCustomStreamPropertyDelegate InternalBindCustomStreamPropertyDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalBindCustomStreamPropertyDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalBindCustomStreamProperty");

		// Token: 0x040003F6 RID: 1014
		private static readonly AnimatorJobExtensions.InternalBindSceneTransformDelegate InternalBindSceneTransformDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalBindSceneTransformDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalBindSceneTransform");

		// Token: 0x040003F7 RID: 1015
		private static readonly AnimatorJobExtensions.InternalBindScenePropertyDelegate InternalBindScenePropertyDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalBindScenePropertyDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalBindSceneProperty");

		// Token: 0x040003F8 RID: 1016
		private static readonly AnimatorJobExtensions.InternalOpenAnimationStreamDelegate InternalOpenAnimationStreamDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalOpenAnimationStreamDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalOpenAnimationStream");

		// Token: 0x040003F9 RID: 1017
		private static readonly AnimatorJobExtensions.InternalCloseAnimationStreamDelegate InternalCloseAnimationStreamDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalCloseAnimationStreamDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalCloseAnimationStream");

		// Token: 0x040003FA RID: 1018
		private static readonly AnimatorJobExtensions.InternalResolveAllStreamHandlesDelegate InternalResolveAllStreamHandlesDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalResolveAllStreamHandlesDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalResolveAllStreamHandles");

		// Token: 0x040003FB RID: 1019
		private static readonly AnimatorJobExtensions.InternalResolveAllSceneHandlesDelegate InternalResolveAllSceneHandlesDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalResolveAllSceneHandlesDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalResolveAllSceneHandles");

		// Token: 0x040003FC RID: 1020
		private static readonly AnimatorJobExtensions.InternalUnbindAllStreamHandlesDelegate InternalUnbindAllStreamHandlesDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalUnbindAllStreamHandlesDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalUnbindAllStreamHandles");

		// Token: 0x040003FD RID: 1021
		private static readonly AnimatorJobExtensions.InternalUnbindAllSceneHandlesDelegate InternalUnbindAllSceneHandlesDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalUnbindAllSceneHandlesDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalUnbindAllSceneHandles");

		// Token: 0x040003FE RID: 1022
		private static readonly AnimatorJobExtensions.InternalAddJobDependency_InjectedDelegate InternalAddJobDependency_InjectedDelegateField = IL2CPP.ResolveICall<AnimatorJobExtensions.InternalAddJobDependency_InjectedDelegate>("UnityEngine.Animations.AnimatorJobExtensions::InternalAddJobDependency_Injected");

		// Token: 0x02000232 RID: 562
		// (Invoke) Token: 0x06000986 RID: 2438
		private delegate void InternalBindStreamTransformDelegate(IntPtr animator, IntPtr transform, [Out] IntPtr transformStreamHandle);

		// Token: 0x02000233 RID: 563
		// (Invoke) Token: 0x06000988 RID: 2440
		private delegate void InternalBindStreamPropertyDelegate(IntPtr animator, IntPtr transform, IntPtr type, IntPtr property, bool isObjectReference, [Out] IntPtr propertyStreamHandle);

		// Token: 0x02000234 RID: 564
		// (Invoke) Token: 0x0600098A RID: 2442
		private delegate void InternalBindCustomStreamPropertyDelegate(IntPtr animator, IntPtr property, CustomStreamPropertyType propertyType, [Out] IntPtr propertyStreamHandle);

		// Token: 0x02000235 RID: 565
		// (Invoke) Token: 0x0600098C RID: 2444
		private delegate void InternalBindSceneTransformDelegate(IntPtr animator, IntPtr transform, [Out] IntPtr transformSceneHandle);

		// Token: 0x02000236 RID: 566
		// (Invoke) Token: 0x0600098E RID: 2446
		private delegate void InternalBindScenePropertyDelegate(IntPtr animator, IntPtr transform, IntPtr type, IntPtr property, bool isObjectReference, [Out] IntPtr propertySceneHandle);

		// Token: 0x02000237 RID: 567
		// (Invoke) Token: 0x06000990 RID: 2448
		private delegate bool InternalOpenAnimationStreamDelegate(IntPtr animator, IntPtr stream);

		// Token: 0x02000238 RID: 568
		// (Invoke) Token: 0x06000992 RID: 2450
		private delegate void InternalCloseAnimationStreamDelegate(IntPtr animator, IntPtr stream);

		// Token: 0x02000239 RID: 569
		// (Invoke) Token: 0x06000994 RID: 2452
		private delegate void InternalResolveAllStreamHandlesDelegate(IntPtr animator);

		// Token: 0x0200023A RID: 570
		// (Invoke) Token: 0x06000996 RID: 2454
		private delegate void InternalResolveAllSceneHandlesDelegate(IntPtr animator);

		// Token: 0x0200023B RID: 571
		// (Invoke) Token: 0x06000998 RID: 2456
		private delegate void InternalUnbindAllStreamHandlesDelegate(IntPtr animator);

		// Token: 0x0200023C RID: 572
		// (Invoke) Token: 0x0600099A RID: 2458
		private delegate void InternalUnbindAllSceneHandlesDelegate(IntPtr animator);

		// Token: 0x0200023D RID: 573
		// (Invoke) Token: 0x0600099C RID: 2460
		private delegate void InternalAddJobDependency_InjectedDelegate(IntPtr animator, IntPtr jobHandle);
	}
}
