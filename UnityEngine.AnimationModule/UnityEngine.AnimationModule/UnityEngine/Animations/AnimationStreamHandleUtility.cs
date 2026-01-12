using System;
using Il2CppInterop.Runtime;
using Unity.Collections;

namespace UnityEngine.Animations
{
	// Token: 0x0200022B RID: 555
	public static class AnimationStreamHandleUtility
	{
		// Token: 0x06000957 RID: 2391 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void WriteInts(AnimationStream stream, NativeArray<PropertyStreamHandle> handles, NativeArray<int> buffer, bool useMask)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void WriteFloats(AnimationStream stream, NativeArray<PropertyStreamHandle> handles, NativeArray<float> buffer, bool useMask)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void ReadInts(AnimationStream stream, NativeArray<PropertyStreamHandle> handles, NativeArray<int> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void ReadFloats(AnimationStream stream, NativeArray<PropertyStreamHandle> handles, NativeArray<float> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0001076B File Offset: 0x0000E96B
		public unsafe static void ReadStreamIntsInternal(ref AnimationStream stream, void* propertyStreamHandles, void* intBuffer, int count)
		{
			AnimationStreamHandleUtility.ReadStreamIntsInternalDelegateField(ref stream, IL2CPP.Il2CppObjectBaseToPtr(propertyStreamHandles), IL2CPP.Il2CppObjectBaseToPtr(intBuffer), count);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x000107CF File Offset: 0x0000E9CF
		public unsafe static void ReadStreamFloatsInternal(ref AnimationStream stream, void* propertyStreamHandles, void* floatBuffer, int count)
		{
			AnimationStreamHandleUtility.ReadStreamFloatsInternalDelegateField(ref stream, IL2CPP.Il2CppObjectBaseToPtr(propertyStreamHandles), IL2CPP.Il2CppObjectBaseToPtr(floatBuffer), count);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x000107F5 File Offset: 0x0000E9F5
		public unsafe static void WriteStreamIntsInternal(ref AnimationStream stream, void* propertyStreamHandles, void* intBuffer, int count, bool useMask)
		{
			AnimationStreamHandleUtility.WriteStreamIntsInternalDelegateField(ref stream, IL2CPP.Il2CppObjectBaseToPtr(propertyStreamHandles), IL2CPP.Il2CppObjectBaseToPtr(intBuffer), count, useMask);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0001081F File Offset: 0x0000EA1F
		public unsafe static void WriteStreamFloatsInternal(ref AnimationStream stream, void* propertyStreamHandles, void* floatBuffer, int count, bool useMask)
		{
			AnimationStreamHandleUtility.WriteStreamFloatsInternalDelegateField(ref stream, IL2CPP.Il2CppObjectBaseToPtr(propertyStreamHandles), IL2CPP.Il2CppObjectBaseToPtr(floatBuffer), count, useMask);
		}

		// Token: 0x040003EB RID: 1003
		private static readonly AnimationStreamHandleUtility.ReadStreamIntsInternalDelegate ReadStreamIntsInternalDelegateField = IL2CPP.ResolveICall<AnimationStreamHandleUtility.ReadStreamIntsInternalDelegate>("UnityEngine.Animations.AnimationStreamHandleUtility::ReadStreamIntsInternal");

		// Token: 0x040003EC RID: 1004
		private static readonly AnimationStreamHandleUtility.ReadStreamFloatsInternalDelegate ReadStreamFloatsInternalDelegateField = IL2CPP.ResolveICall<AnimationStreamHandleUtility.ReadStreamFloatsInternalDelegate>("UnityEngine.Animations.AnimationStreamHandleUtility::ReadStreamFloatsInternal");

		// Token: 0x040003ED RID: 1005
		private static readonly AnimationStreamHandleUtility.WriteStreamIntsInternalDelegate WriteStreamIntsInternalDelegateField = IL2CPP.ResolveICall<AnimationStreamHandleUtility.WriteStreamIntsInternalDelegate>("UnityEngine.Animations.AnimationStreamHandleUtility::WriteStreamIntsInternal");

		// Token: 0x040003EE RID: 1006
		private static readonly AnimationStreamHandleUtility.WriteStreamFloatsInternalDelegate WriteStreamFloatsInternalDelegateField = IL2CPP.ResolveICall<AnimationStreamHandleUtility.WriteStreamFloatsInternalDelegate>("UnityEngine.Animations.AnimationStreamHandleUtility::WriteStreamFloatsInternal");

		// Token: 0x0200022C RID: 556
		// (Invoke) Token: 0x06000961 RID: 2401
		private delegate void ReadStreamIntsInternalDelegate(IntPtr stream, IntPtr propertyStreamHandles, IntPtr intBuffer, int count);

		// Token: 0x0200022D RID: 557
		// (Invoke) Token: 0x06000963 RID: 2403
		private delegate void ReadStreamFloatsInternalDelegate(IntPtr stream, IntPtr propertyStreamHandles, IntPtr floatBuffer, int count);

		// Token: 0x0200022E RID: 558
		// (Invoke) Token: 0x06000965 RID: 2405
		private delegate void WriteStreamIntsInternalDelegate(IntPtr stream, IntPtr propertyStreamHandles, IntPtr intBuffer, int count, bool useMask);

		// Token: 0x0200022F RID: 559
		// (Invoke) Token: 0x06000967 RID: 2407
		private delegate void WriteStreamFloatsInternalDelegate(IntPtr stream, IntPtr propertyStreamHandles, IntPtr floatBuffer, int count, bool useMask);
	}
}
