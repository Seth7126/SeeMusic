using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x020000EF RID: 239
	[StructLayout(2)]
	public struct AnimationClipPlayable
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x00008AB0 File Offset: 0x00006CB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166940, RefRangeEnd = 1166941, XrefRangeStart = 1166921, XrefRangeEnd = 1166940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationClipPlayable Create(PlayableGraph graph, AnimationClip clip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationClipPlayable_PlayableGraph_AnimationClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00008B1C File Offset: 0x00006D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166941, XrefRangeEnd = 1166951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableHandle CreateHandle(PlayableGraph graph, AnimationClip clip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_AnimationClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00008B88 File Offset: 0x00006D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166951, XrefRangeEnd = 1166960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationClipPlayable(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00008BD0 File Offset: 0x00006DD0
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00008C14 File Offset: 0x00006E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166961, RefRangeEnd = 1166962, XrefRangeStart = 1166960, XrefRangeEnd = 1166961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Playable(AnimationClipPlayable playable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationClipPlayable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00008C68 File Offset: 0x00006E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166962, XrefRangeEnd = 1166966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimationClipPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationClipPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00008CBC File Offset: 0x00006EBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166968, RefRangeEnd = 1166969, XrefRangeStart = 1166966, XrefRangeEnd = 1166968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetApplyFootIK(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetApplyFootIK_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00008D04 File Offset: 0x00006F04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166971, RefRangeEnd = 1166972, XrefRangeStart = 1166969, XrefRangeEnd = 1166971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRemoveStartOffset(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetRemoveStartOffset_Internal_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00008D4C File Offset: 0x00006F4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166974, RefRangeEnd = 1166975, XrefRangeStart = 1166972, XrefRangeEnd = 1166974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOverrideLoopTime(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetOverrideLoopTime_Internal_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00008D94 File Offset: 0x00006F94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166977, RefRangeEnd = 1166978, XrefRangeStart = 1166975, XrefRangeEnd = 1166977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLoopTime(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetLoopTime_Internal_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00008DDC File Offset: 0x00006FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166978, XrefRangeEnd = 1166980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateHandleInternal(PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_AnimationClip_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00008E5C File Offset: 0x0000705C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166968, RefRangeEnd = 1166969, XrefRangeStart = 1166968, XrefRangeEnd = 1166969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetApplyFootIKInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00008EB8 File Offset: 0x000070B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166971, RefRangeEnd = 1166972, XrefRangeStart = 1166971, XrefRangeEnd = 1166972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRemoveStartOffsetInternal(ref PlayableHandle handle, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetRemoveStartOffsetInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00008F14 File Offset: 0x00007114
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166974, RefRangeEnd = 1166975, XrefRangeStart = 1166974, XrefRangeEnd = 1166975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetOverrideLoopTimeInternal(ref PlayableHandle handle, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetOverrideLoopTimeInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00008F70 File Offset: 0x00007170
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166977, RefRangeEnd = 1166978, XrefRangeStart = 1166977, XrefRangeEnd = 1166978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLoopTimeInternal(ref PlayableHandle handle, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_SetLoopTimeInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00008FCC File Offset: 0x000071CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166980, XrefRangeEnd = 1166982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateHandleInternal_Injected(ref PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClipPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_AnimationClip_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000904C File Offset: 0x0000724C
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationClipPlayable()
		{
			Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationClipPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr);
			AnimationClipPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, "m_Handle");
			AnimationClipPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationClipPlayable_PlayableGraph_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663360);
			AnimationClipPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663361);
			AnimationClipPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663362);
			AnimationClipPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663363);
			AnimationClipPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationClipPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663364);
			AnimationClipPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationClipPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663365);
			AnimationClipPlayable.NativeMethodInfoPtr_SetApplyFootIK_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663366);
			AnimationClipPlayable.NativeMethodInfoPtr_SetRemoveStartOffset_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663367);
			AnimationClipPlayable.NativeMethodInfoPtr_SetOverrideLoopTime_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663368);
			AnimationClipPlayable.NativeMethodInfoPtr_SetLoopTime_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663369);
			AnimationClipPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_AnimationClip_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663370);
			AnimationClipPlayable.NativeMethodInfoPtr_SetApplyFootIKInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663371);
			AnimationClipPlayable.NativeMethodInfoPtr_SetRemoveStartOffsetInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663372);
			AnimationClipPlayable.NativeMethodInfoPtr_SetOverrideLoopTimeInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663373);
			AnimationClipPlayable.NativeMethodInfoPtr_SetLoopTimeInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663374);
			AnimationClipPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_AnimationClip_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, 100663375);
			AnimationClipPlayable.GetAnimationClipInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetAnimationClipInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetAnimationClipInternal");
			AnimationClipPlayable.GetApplyFootIKInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetApplyFootIKInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetApplyFootIKInternal");
			AnimationClipPlayable.GetApplyPlayableIKInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetApplyPlayableIKInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetApplyPlayableIKInternal");
			AnimationClipPlayable.SetApplyPlayableIKInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.SetApplyPlayableIKInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::SetApplyPlayableIKInternal");
			AnimationClipPlayable.GetRemoveStartOffsetInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetRemoveStartOffsetInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetRemoveStartOffsetInternal");
			AnimationClipPlayable.GetOverrideLoopTimeInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetOverrideLoopTimeInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetOverrideLoopTimeInternal");
			AnimationClipPlayable.GetLoopTimeInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetLoopTimeInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetLoopTimeInternal");
			AnimationClipPlayable.GetSampleRateInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.GetSampleRateInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::GetSampleRateInternal");
			AnimationClipPlayable.SetSampleRateInternalDelegateField = IL2CPP.ResolveICall<AnimationClipPlayable.SetSampleRateInternalDelegate>("UnityEngine.Animations.AnimationClipPlayable::SetSampleRateInternal");
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00009257 File Offset: 0x00007457
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationClipPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000926C File Offset: 0x0000746C
		public static explicit operator AnimationClipPlayable(Playable playable)
		{
			return new AnimationClipPlayable(playable.GetHandle());
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000928C File Offset: 0x0000748C
		public AnimationClip GetAnimationClip()
		{
			return AnimationClipPlayable.GetAnimationClipInternal(ref this.m_Handle);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x000092AC File Offset: 0x000074AC
		public bool GetApplyFootIK()
		{
			return AnimationClipPlayable.GetApplyFootIKInternal(ref this.m_Handle);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000092CC File Offset: 0x000074CC
		public bool GetApplyPlayableIK()
		{
			return AnimationClipPlayable.GetApplyPlayableIKInternal(ref this.m_Handle);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000092E9 File Offset: 0x000074E9
		public void SetApplyPlayableIK(bool value)
		{
			AnimationClipPlayable.SetApplyPlayableIKInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000092FC File Offset: 0x000074FC
		public bool GetRemoveStartOffset()
		{
			return AnimationClipPlayable.GetRemoveStartOffsetInternal(ref this.m_Handle);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000931C File Offset: 0x0000751C
		public bool GetOverrideLoopTime()
		{
			return AnimationClipPlayable.GetOverrideLoopTimeInternal(ref this.m_Handle);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000933C File Offset: 0x0000753C
		public bool GetLoopTime()
		{
			return AnimationClipPlayable.GetLoopTimeInternal(ref this.m_Handle);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000935C File Offset: 0x0000755C
		public float GetSampleRate()
		{
			return AnimationClipPlayable.GetSampleRateInternal(ref this.m_Handle);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00009379 File Offset: 0x00007579
		public void SetSampleRate(float value)
		{
			AnimationClipPlayable.SetSampleRateInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000938C File Offset: 0x0000758C
		public static AnimationClip GetAnimationClipInternal(ref PlayableHandle handle)
		{
			IntPtr intPtr = AnimationClipPlayable.GetAnimationClipInternalDelegateField(ref handle);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000093BF File Offset: 0x000075BF
		public static bool GetApplyFootIKInternal(ref PlayableHandle handle)
		{
			return AnimationClipPlayable.GetApplyFootIKInternalDelegateField(ref handle);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000093CF File Offset: 0x000075CF
		public static bool GetApplyPlayableIKInternal(ref PlayableHandle handle)
		{
			return AnimationClipPlayable.GetApplyPlayableIKInternalDelegateField(ref handle);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000093DF File Offset: 0x000075DF
		public static void SetApplyPlayableIKInternal(ref PlayableHandle handle, bool value)
		{
			AnimationClipPlayable.SetApplyPlayableIKInternalDelegateField(ref handle, value);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000093F3 File Offset: 0x000075F3
		public static bool GetRemoveStartOffsetInternal(ref PlayableHandle handle)
		{
			return AnimationClipPlayable.GetRemoveStartOffsetInternalDelegateField(ref handle);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00009403 File Offset: 0x00007603
		public static bool GetOverrideLoopTimeInternal(ref PlayableHandle handle)
		{
			return AnimationClipPlayable.GetOverrideLoopTimeInternalDelegateField(ref handle);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00009413 File Offset: 0x00007613
		public static bool GetLoopTimeInternal(ref PlayableHandle handle)
		{
			return AnimationClipPlayable.GetLoopTimeInternalDelegateField(ref handle);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00009423 File Offset: 0x00007623
		public static float GetSampleRateInternal(ref PlayableHandle handle)
		{
			return AnimationClipPlayable.GetSampleRateInternalDelegateField(ref handle);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00009433 File Offset: 0x00007633
		public static void SetSampleRateInternal(ref PlayableHandle handle, float value)
		{
			AnimationClipPlayable.SetSampleRateInternalDelegateField(ref handle, value);
		}

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationClipPlayable_PlayableGraph_AnimationClip_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_AnimationClip_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationClipPlayable_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationClipPlayable_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_SetApplyFootIK_Public_Void_Boolean_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_SetRemoveStartOffset_Internal_Void_Boolean_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_SetOverrideLoopTime_Internal_Void_Boolean_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_SetLoopTime_Internal_Void_Boolean_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_AnimationClip_byref_PlayableHandle_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_SetApplyFootIKInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_SetRemoveStartOffsetInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_SetOverrideLoopTimeInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_SetLoopTimeInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_AnimationClip_byref_PlayableHandle_0;

		// Token: 0x04000190 RID: 400
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x04000191 RID: 401
		private static readonly AnimationClipPlayable.GetAnimationClipInternalDelegate GetAnimationClipInternalDelegateField;

		// Token: 0x04000192 RID: 402
		private static readonly AnimationClipPlayable.GetApplyFootIKInternalDelegate GetApplyFootIKInternalDelegateField;

		// Token: 0x04000193 RID: 403
		private static readonly AnimationClipPlayable.GetApplyPlayableIKInternalDelegate GetApplyPlayableIKInternalDelegateField;

		// Token: 0x04000194 RID: 404
		private static readonly AnimationClipPlayable.SetApplyPlayableIKInternalDelegate SetApplyPlayableIKInternalDelegateField;

		// Token: 0x04000195 RID: 405
		private static readonly AnimationClipPlayable.GetRemoveStartOffsetInternalDelegate GetRemoveStartOffsetInternalDelegateField;

		// Token: 0x04000196 RID: 406
		private static readonly AnimationClipPlayable.GetOverrideLoopTimeInternalDelegate GetOverrideLoopTimeInternalDelegateField;

		// Token: 0x04000197 RID: 407
		private static readonly AnimationClipPlayable.GetLoopTimeInternalDelegate GetLoopTimeInternalDelegateField;

		// Token: 0x04000198 RID: 408
		private static readonly AnimationClipPlayable.GetSampleRateInternalDelegate GetSampleRateInternalDelegateField;

		// Token: 0x04000199 RID: 409
		private static readonly AnimationClipPlayable.SetSampleRateInternalDelegate SetSampleRateInternalDelegateField;

		// Token: 0x020000F0 RID: 240
		// (Invoke) Token: 0x06000445 RID: 1093
		private delegate IntPtr GetAnimationClipInternalDelegate(IntPtr handle);

		// Token: 0x020000F1 RID: 241
		// (Invoke) Token: 0x06000447 RID: 1095
		private delegate bool GetApplyFootIKInternalDelegate(IntPtr handle);

		// Token: 0x020000F2 RID: 242
		// (Invoke) Token: 0x06000449 RID: 1097
		private delegate bool GetApplyPlayableIKInternalDelegate(IntPtr handle);

		// Token: 0x020000F3 RID: 243
		// (Invoke) Token: 0x0600044B RID: 1099
		private delegate void SetApplyPlayableIKInternalDelegate(IntPtr handle, bool value);

		// Token: 0x020000F4 RID: 244
		// (Invoke) Token: 0x0600044D RID: 1101
		private delegate bool GetRemoveStartOffsetInternalDelegate(IntPtr handle);

		// Token: 0x020000F5 RID: 245
		// (Invoke) Token: 0x0600044F RID: 1103
		private delegate bool GetOverrideLoopTimeInternalDelegate(IntPtr handle);

		// Token: 0x020000F6 RID: 246
		// (Invoke) Token: 0x06000451 RID: 1105
		private delegate bool GetLoopTimeInternalDelegate(IntPtr handle);

		// Token: 0x020000F7 RID: 247
		// (Invoke) Token: 0x06000453 RID: 1107
		private delegate float GetSampleRateInternalDelegate(IntPtr handle);

		// Token: 0x020000F8 RID: 248
		// (Invoke) Token: 0x06000455 RID: 1109
		private delegate void SetSampleRateInternalDelegate(IntPtr handle, float value);
	}
}
