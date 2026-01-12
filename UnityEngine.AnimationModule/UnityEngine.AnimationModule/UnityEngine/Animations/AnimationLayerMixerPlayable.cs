using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x02000121 RID: 289
	[StructLayout(2)]
	public struct AnimationLayerMixerPlayable
	{
		// Token: 0x0600051E RID: 1310 RVA: 0x0000A0A4 File Offset: 0x000082A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1167007, RefRangeEnd = 1167009, XrefRangeStart = 1166982, XrefRangeEnd = 1167007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationLayerMixerPlayable_PlayableGraph_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000A10C File Offset: 0x0000830C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167009, XrefRangeEnd = 1167031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount, bool singleLayerOptimization)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref singleLayerOptimization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationLayerMixerPlayable_PlayableGraph_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0000A188 File Offset: 0x00008388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167031, XrefRangeEnd = 1167049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0000A1F0 File Offset: 0x000083F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1167063, RefRangeEnd = 1167066, XrefRangeStart = 1167049, XrefRangeEnd = 1167063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationLayerMixerPlayable(PlayableHandle handle, bool singleLayerOptimization = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref singleLayerOptimization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000A248 File Offset: 0x00008448
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0000A28C File Offset: 0x0000848C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167070, RefRangeEnd = 1167071, XrefRangeStart = 1167066, XrefRangeEnd = 1167070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Playable(AnimationLayerMixerPlayable playable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationLayerMixerPlayable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0000A2E0 File Offset: 0x000084E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167071, XrefRangeEnd = 1167078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimationLayerMixerPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationLayerMixerPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0000A334 File Offset: 0x00008534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167115, RefRangeEnd = 1167116, XrefRangeStart = 1167078, XrefRangeEnd = 1167115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLayerMaskFromAvatarMask(uint layerIndex, AvatarMask mask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_SetLayerMaskFromAvatarMask_Public_Void_UInt32_AvatarMask_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000A394 File Offset: 0x00008594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167116, XrefRangeEnd = 1167121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0000A3FC File Offset: 0x000085FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167121, XrefRangeEnd = 1167130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSingleLayerOptimizationInternal(ref PlayableHandle handle, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_SetSingleLayerOptimizationInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000A458 File Offset: 0x00008658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167130, XrefRangeEnd = 1167132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLayerMaskFromAvatarMaskInternal(ref PlayableHandle handle, uint layerIndex, AvatarMask mask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mask);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_SetLayerMaskFromAvatarMaskInternal_Private_Static_Void_byref_PlayableHandle_UInt32_AvatarMask_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000A4CC File Offset: 0x000086CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167132, XrefRangeEnd = 1167134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationLayerMixerPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000A534 File Offset: 0x00008734
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationLayerMixerPlayable()
		{
			Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationLayerMixerPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr);
			AnimationLayerMixerPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, "m_Handle");
			AnimationLayerMixerPlayable.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, "m_NullPlayable");
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationLayerMixerPlayable_PlayableGraph_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663376);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationLayerMixerPlayable_PlayableGraph_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663377);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663378);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663379);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663380);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationLayerMixerPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663381);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationLayerMixerPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663382);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_SetLayerMaskFromAvatarMask_Public_Void_UInt32_AvatarMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663383);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663384);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_SetSingleLayerOptimizationInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663385);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_SetLayerMaskFromAvatarMaskInternal_Private_Static_Void_byref_PlayableHandle_UInt32_AvatarMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663386);
			AnimationLayerMixerPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, 100663388);
			AnimationLayerMixerPlayable.IsLayerAdditiveInternalDelegateField = IL2CPP.ResolveICall<AnimationLayerMixerPlayable.IsLayerAdditiveInternalDelegate>("UnityEngine.Animations.AnimationLayerMixerPlayable::IsLayerAdditiveInternal");
			AnimationLayerMixerPlayable.SetLayerAdditiveInternalDelegateField = IL2CPP.ResolveICall<AnimationLayerMixerPlayable.SetLayerAdditiveInternalDelegate>("UnityEngine.Animations.AnimationLayerMixerPlayable::SetLayerAdditiveInternal");
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000A69A File Offset: 0x0000889A
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationLayerMixerPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0000A6AC File Offset: 0x000088AC
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0000A6CA File Offset: 0x000088CA
		public unsafe static AnimationLayerMixerPlayable m_NullPlayable
		{
			get
			{
				AnimationLayerMixerPlayable animationLayerMixerPlayable;
				IL2CPP.il2cpp_field_static_get_value(AnimationLayerMixerPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&animationLayerMixerPlayable));
				return animationLayerMixerPlayable;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationLayerMixerPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000A6DC File Offset: 0x000088DC
		public static AnimationLayerMixerPlayable Null
		{
			get
			{
				return AnimationLayerMixerPlayable.m_NullPlayable;
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0000A6F4 File Offset: 0x000088F4
		public static explicit operator AnimationLayerMixerPlayable(Playable playable)
		{
			return new AnimationLayerMixerPlayable(playable.GetHandle(), true);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0000A714 File Offset: 0x00008914
		public bool IsLayerAdditive(uint layerIndex)
		{
			bool flag = (ulong)layerIndex >= (ulong)((long)this.m_Handle.GetInputCount());
			if (flag)
			{
				throw new ArgumentOutOfRangeException("layerIndex", string.Format("layerIndex {0} must be in the range of 0 to {1}.", layerIndex, this.m_Handle.GetInputCount() - 1));
			}
			return AnimationLayerMixerPlayable.IsLayerAdditiveInternal(ref this.m_Handle, layerIndex);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0000A778 File Offset: 0x00008978
		public void SetLayerAdditive(uint layerIndex, bool value)
		{
			bool flag = (ulong)layerIndex >= (ulong)((long)this.m_Handle.GetInputCount());
			if (flag)
			{
				throw new ArgumentOutOfRangeException("layerIndex", string.Format("layerIndex {0} must be in the range of 0 to {1}.", layerIndex, this.m_Handle.GetInputCount() - 1));
			}
			AnimationLayerMixerPlayable.SetLayerAdditiveInternal(ref this.m_Handle, layerIndex, value);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0000A7D8 File Offset: 0x000089D8
		public static bool IsLayerAdditiveInternal(ref PlayableHandle handle, uint layerIndex)
		{
			return AnimationLayerMixerPlayable.IsLayerAdditiveInternalDelegateField(ref handle, layerIndex);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0000A7EC File Offset: 0x000089EC
		public static void SetLayerAdditiveInternal(ref PlayableHandle handle, uint layerIndex, bool value)
		{
			AnimationLayerMixerPlayable.SetLayerAdditiveInternalDelegateField(ref handle, layerIndex, value);
		}

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationLayerMixerPlayable_PlayableGraph_Int32_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationLayerMixerPlayable_PlayableGraph_Int32_Boolean_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_Int32_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_Boolean_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationLayerMixerPlayable_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationLayerMixerPlayable_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_SetLayerMaskFromAvatarMask_Public_Void_UInt32_AvatarMask_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_byref_PlayableHandle_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_SetSingleLayerOptimizationInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_SetLayerMaskFromAvatarMaskInternal_Private_Static_Void_byref_PlayableHandle_UInt32_AvatarMask_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_0;

		// Token: 0x040001D1 RID: 465
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x040001D2 RID: 466
		private static readonly AnimationLayerMixerPlayable.IsLayerAdditiveInternalDelegate IsLayerAdditiveInternalDelegateField;

		// Token: 0x040001D3 RID: 467
		private static readonly AnimationLayerMixerPlayable.SetLayerAdditiveInternalDelegate SetLayerAdditiveInternalDelegateField;

		// Token: 0x02000122 RID: 290
		// (Invoke) Token: 0x06000535 RID: 1333
		private delegate bool IsLayerAdditiveInternalDelegate(IntPtr handle, uint layerIndex);

		// Token: 0x02000123 RID: 291
		// (Invoke) Token: 0x06000537 RID: 1335
		private delegate void SetLayerAdditiveInternalDelegate(IntPtr handle, uint layerIndex, bool value);
	}
}
