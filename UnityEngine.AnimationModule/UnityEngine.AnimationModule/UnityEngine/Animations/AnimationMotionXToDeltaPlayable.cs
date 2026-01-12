using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x02000125 RID: 293
	[StructLayout(2)]
	public struct AnimationMotionXToDeltaPlayable
	{
		// Token: 0x06000547 RID: 1351 RVA: 0x0000AC68 File Offset: 0x00008E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167244, RefRangeEnd = 1167245, XrefRangeStart = 1167214, XrefRangeEnd = 1167244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationMotionXToDeltaPlayable Create(PlayableGraph graph)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationMotionXToDeltaPlayable_PlayableGraph_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0000ACBC File Offset: 0x00008EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167245, XrefRangeEnd = 1167260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableHandle CreateHandle(PlayableGraph graph)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0000AD10 File Offset: 0x00008F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167260, XrefRangeEnd = 1167269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationMotionXToDeltaPlayable(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr__ctor_Private_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000AD58 File Offset: 0x00008F58
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000AD9C File Offset: 0x00008F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167273, RefRangeEnd = 1167274, XrefRangeStart = 1167269, XrefRangeEnd = 1167273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Playable(AnimationMotionXToDeltaPlayable playable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationMotionXToDeltaPlayable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167274, XrefRangeEnd = 1167281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimationMotionXToDeltaPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationMotionXToDeltaPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000AE44 File Offset: 0x00009044
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167301, RefRangeEnd = 1167302, XrefRangeStart = 1167281, XrefRangeEnd = 1167301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAbsoluteMotion(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_SetAbsoluteMotion_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0000AE8C File Offset: 0x0000908C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167302, XrefRangeEnd = 1167307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000AEF4 File Offset: 0x000090F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167307, XrefRangeEnd = 1167309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetAbsoluteMotionInternal(ref PlayableHandle handle, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_SetAbsoluteMotionInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0000AF50 File Offset: 0x00009150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167309, XrefRangeEnd = 1167311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0000AFB8 File Offset: 0x000091B8
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationMotionXToDeltaPlayable()
		{
			Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationMotionXToDeltaPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr);
			AnimationMotionXToDeltaPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, "m_Handle");
			AnimationMotionXToDeltaPlayable.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, "m_NullPlayable");
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationMotionXToDeltaPlayable_PlayableGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663398);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663399);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr__ctor_Private_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663400);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663401);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationMotionXToDeltaPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663402);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationMotionXToDeltaPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663403);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_SetAbsoluteMotion_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663404);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663405);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_SetAbsoluteMotionInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663406);
			AnimationMotionXToDeltaPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, 100663408);
			AnimationMotionXToDeltaPlayable.IsAbsoluteMotionInternalDelegateField = IL2CPP.ResolveICall<AnimationMotionXToDeltaPlayable.IsAbsoluteMotionInternalDelegate>("UnityEngine.Animations.AnimationMotionXToDeltaPlayable::IsAbsoluteMotionInternal");
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0000B0E7 File Offset: 0x000092E7
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationMotionXToDeltaPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0000B0FC File Offset: 0x000092FC
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0000B11A File Offset: 0x0000931A
		public unsafe static AnimationMotionXToDeltaPlayable m_NullPlayable
		{
			get
			{
				AnimationMotionXToDeltaPlayable animationMotionXToDeltaPlayable;
				IL2CPP.il2cpp_field_static_get_value(AnimationMotionXToDeltaPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&animationMotionXToDeltaPlayable));
				return animationMotionXToDeltaPlayable;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationMotionXToDeltaPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0000B12C File Offset: 0x0000932C
		public static AnimationMotionXToDeltaPlayable Null
		{
			get
			{
				return AnimationMotionXToDeltaPlayable.m_NullPlayable;
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0000B144 File Offset: 0x00009344
		public static explicit operator AnimationMotionXToDeltaPlayable(Playable playable)
		{
			return new AnimationMotionXToDeltaPlayable(playable.GetHandle());
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000B164 File Offset: 0x00009364
		public bool IsAbsoluteMotion()
		{
			return AnimationMotionXToDeltaPlayable.IsAbsoluteMotionInternal(ref this.m_Handle);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0000B181 File Offset: 0x00009381
		public static bool IsAbsoluteMotionInternal(ref PlayableHandle handle)
		{
			return AnimationMotionXToDeltaPlayable.IsAbsoluteMotionInternalDelegateField(ref handle);
		}

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationMotionXToDeltaPlayable_PlayableGraph_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_PlayableHandle_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationMotionXToDeltaPlayable_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationMotionXToDeltaPlayable_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_SetAbsoluteMotion_Public_Void_Boolean_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_byref_PlayableHandle_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_SetAbsoluteMotionInternal_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_0;

		// Token: 0x040001EB RID: 491
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x040001EC RID: 492
		private static readonly AnimationMotionXToDeltaPlayable.IsAbsoluteMotionInternalDelegate IsAbsoluteMotionInternalDelegateField;

		// Token: 0x02000126 RID: 294
		// (Invoke) Token: 0x0600055A RID: 1370
		private delegate bool IsAbsoluteMotionInternalDelegate(IntPtr handle);
	}
}
