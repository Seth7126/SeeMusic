using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x0200012E RID: 302
	public static class AnimationPlayableGraphExtensions : Object
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0000B94C File Offset: 0x00009B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167404, XrefRangeEnd = 1167406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InternalCreateAnimationOutput(ref PlayableGraph graph, string name, out PlayableOutputHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableGraphExtensions.NativeMethodInfoPtr_InternalCreateAnimationOutput_Internal_Static_Boolean_byref_PlayableGraph_String_byref_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0000B9CC File Offset: 0x00009BCC
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationPlayableGraphExtensions()
		{
			Il2CppClassPointerStore<AnimationPlayableGraphExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationPlayableGraphExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationPlayableGraphExtensions>.NativeClassPtr);
			AnimationPlayableGraphExtensions.NativeMethodInfoPtr_InternalCreateAnimationOutput_Internal_Static_Boolean_byref_PlayableGraph_String_byref_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableGraphExtensions>.NativeClassPtr, 100663420);
			AnimationPlayableGraphExtensions.InternalSyncUpdateAndTimeModeDelegateField = IL2CPP.ResolveICall<AnimationPlayableGraphExtensions.InternalSyncUpdateAndTimeModeDelegate>("UnityEngine.Animations.AnimationPlayableGraphExtensions::InternalSyncUpdateAndTimeMode");
			AnimationPlayableGraphExtensions.InternalDestroyOutputDelegateField = IL2CPP.ResolveICall<AnimationPlayableGraphExtensions.InternalDestroyOutputDelegate>("UnityEngine.Animations.AnimationPlayableGraphExtensions::InternalDestroyOutput");
			AnimationPlayableGraphExtensions.InternalAnimationOutputCountDelegateField = IL2CPP.ResolveICall<AnimationPlayableGraphExtensions.InternalAnimationOutputCountDelegate>("UnityEngine.Animations.AnimationPlayableGraphExtensions::InternalAnimationOutputCount");
			AnimationPlayableGraphExtensions.InternalGetAnimationOutputDelegateField = IL2CPP.ResolveICall<AnimationPlayableGraphExtensions.InternalGetAnimationOutputDelegate>("UnityEngine.Animations.AnimationPlayableGraphExtensions::InternalGetAnimationOutput");
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00002F64 File Offset: 0x00001164
		public AnimationPlayableGraphExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0000BA4C File Offset: 0x00009C4C
		public static void SyncUpdateAndTimeMode(PlayableGraph graph, Animator animator)
		{
			AnimationPlayableGraphExtensions.InternalSyncUpdateAndTimeMode(ref graph, animator);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0000BA58 File Offset: 0x00009C58
		public static void DestroyOutput(PlayableGraph graph, PlayableOutputHandle handle)
		{
			AnimationPlayableGraphExtensions.InternalDestroyOutput(ref graph, ref handle);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0000BA65 File Offset: 0x00009C65
		public static void InternalSyncUpdateAndTimeMode(ref PlayableGraph graph, Animator animator)
		{
			AnimationPlayableGraphExtensions.InternalSyncUpdateAndTimeModeDelegateField(ref graph, IL2CPP.Il2CppObjectBaseToPtr(animator));
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0000BA7E File Offset: 0x00009C7E
		public static void InternalDestroyOutput(ref PlayableGraph graph, ref PlayableOutputHandle handle)
		{
			AnimationPlayableGraphExtensions.InternalDestroyOutputDelegateField(ref graph, ref handle);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0000BA92 File Offset: 0x00009C92
		public static int InternalAnimationOutputCount(ref PlayableGraph graph)
		{
			return AnimationPlayableGraphExtensions.InternalAnimationOutputCountDelegateField(ref graph);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0000BAA2 File Offset: 0x00009CA2
		public static bool InternalGetAnimationOutput(ref PlayableGraph graph, int index, out PlayableOutputHandle handle)
		{
			return AnimationPlayableGraphExtensions.InternalGetAnimationOutputDelegateField(ref graph, index, out handle);
		}

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_InternalCreateAnimationOutput_Internal_Static_Boolean_byref_PlayableGraph_String_byref_PlayableOutputHandle_0;

		// Token: 0x04000200 RID: 512
		private static readonly AnimationPlayableGraphExtensions.InternalSyncUpdateAndTimeModeDelegate InternalSyncUpdateAndTimeModeDelegateField;

		// Token: 0x04000201 RID: 513
		private static readonly AnimationPlayableGraphExtensions.InternalDestroyOutputDelegate InternalDestroyOutputDelegateField;

		// Token: 0x04000202 RID: 514
		private static readonly AnimationPlayableGraphExtensions.InternalAnimationOutputCountDelegate InternalAnimationOutputCountDelegateField;

		// Token: 0x04000203 RID: 515
		private static readonly AnimationPlayableGraphExtensions.InternalGetAnimationOutputDelegate InternalGetAnimationOutputDelegateField;

		// Token: 0x0200012F RID: 303
		// (Invoke) Token: 0x0600058C RID: 1420
		private delegate void InternalSyncUpdateAndTimeModeDelegate(IntPtr graph, IntPtr animator);

		// Token: 0x02000130 RID: 304
		// (Invoke) Token: 0x0600058E RID: 1422
		private delegate void InternalDestroyOutputDelegate(IntPtr graph, IntPtr handle);

		// Token: 0x02000131 RID: 305
		// (Invoke) Token: 0x06000590 RID: 1424
		private delegate int InternalAnimationOutputCountDelegate(IntPtr graph);

		// Token: 0x02000132 RID: 306
		// (Invoke) Token: 0x06000592 RID: 1426
		private delegate bool InternalGetAnimationOutputDelegate(IntPtr graph, int index, [Out] IntPtr handle);
	}
}
