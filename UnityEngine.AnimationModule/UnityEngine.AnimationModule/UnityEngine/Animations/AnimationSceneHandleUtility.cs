using System;
using Il2CppInterop.Runtime;
using Unity.Collections;

namespace UnityEngine.Animations
{
	// Token: 0x02000228 RID: 552
	public static class AnimationSceneHandleUtility
	{
		// Token: 0x0600094E RID: 2382 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void ReadInts(AnimationStream stream, NativeArray<PropertySceneHandle> handles, NativeArray<int> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void ReadFloats(AnimationStream stream, NativeArray<PropertySceneHandle> handles, NativeArray<float> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000106FF File Offset: 0x0000E8FF
		public unsafe static void ReadSceneIntsInternal(ref AnimationStream stream, void* propertySceneHandles, void* intBuffer, int count)
		{
			AnimationSceneHandleUtility.ReadSceneIntsInternalDelegateField(ref stream, IL2CPP.Il2CppObjectBaseToPtr(propertySceneHandles), IL2CPP.Il2CppObjectBaseToPtr(intBuffer), count);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00010745 File Offset: 0x0000E945
		public unsafe static void ReadSceneFloatsInternal(ref AnimationStream stream, void* propertySceneHandles, void* floatBuffer, int count)
		{
			AnimationSceneHandleUtility.ReadSceneFloatsInternalDelegateField(ref stream, IL2CPP.Il2CppObjectBaseToPtr(propertySceneHandles), IL2CPP.Il2CppObjectBaseToPtr(floatBuffer), count);
		}

		// Token: 0x040003E9 RID: 1001
		private static readonly AnimationSceneHandleUtility.ReadSceneIntsInternalDelegate ReadSceneIntsInternalDelegateField = IL2CPP.ResolveICall<AnimationSceneHandleUtility.ReadSceneIntsInternalDelegate>("UnityEngine.Animations.AnimationSceneHandleUtility::ReadSceneIntsInternal");

		// Token: 0x040003EA RID: 1002
		private static readonly AnimationSceneHandleUtility.ReadSceneFloatsInternalDelegate ReadSceneFloatsInternalDelegateField = IL2CPP.ResolveICall<AnimationSceneHandleUtility.ReadSceneFloatsInternalDelegate>("UnityEngine.Animations.AnimationSceneHandleUtility::ReadSceneFloatsInternal");

		// Token: 0x02000229 RID: 553
		// (Invoke) Token: 0x06000954 RID: 2388
		private delegate void ReadSceneIntsInternalDelegate(IntPtr stream, IntPtr propertySceneHandles, IntPtr intBuffer, int count);

		// Token: 0x0200022A RID: 554
		// (Invoke) Token: 0x06000956 RID: 2390
		private delegate void ReadSceneFloatsInternalDelegate(IntPtr stream, IntPtr propertySceneHandles, IntPtr floatBuffer, int count);
	}
}
