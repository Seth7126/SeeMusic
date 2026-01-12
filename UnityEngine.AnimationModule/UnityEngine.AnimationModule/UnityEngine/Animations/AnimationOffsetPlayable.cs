using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x02000127 RID: 295
	[StructLayout(2)]
	public struct AnimationOffsetPlayable
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x0000B194 File Offset: 0x00009394
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1167341, RefRangeEnd = 1167344, XrefRangeStart = 1167311, XrefRangeEnd = 1167341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationOffsetPlayable Create(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationOffsetPlayable_PlayableGraph_Vector3_Quaternion_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0000B220 File Offset: 0x00009420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167344, XrefRangeEnd = 1167362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableHandle CreateHandle(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_Vector3_Quaternion_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0000B2AC File Offset: 0x000094AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167362, XrefRangeEnd = 1167371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationOffsetPlayable(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0000B2F4 File Offset: 0x000094F4
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0000B338 File Offset: 0x00009538
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1167375, RefRangeEnd = 1167378, XrefRangeStart = 1167371, XrefRangeEnd = 1167375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Playable(AnimationOffsetPlayable playable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationOffsetPlayable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0000B38C File Offset: 0x0000958C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167378, XrefRangeEnd = 1167386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimationOffsetPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationOffsetPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0000B3E0 File Offset: 0x000095E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167386, XrefRangeEnd = 1167391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateHandleInternal(PlayableGraph graph, Vector3 position, Quaternion rotation, ref PlayableHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_Vector3_Quaternion_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0000B470 File Offset: 0x00009670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167391, XrefRangeEnd = 1167393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref Vector3 position, ref Quaternion rotation, ref PlayableHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOffsetPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_Vector3_byref_Quaternion_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0000B500 File Offset: 0x00009700
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationOffsetPlayable()
		{
			Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationOffsetPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr);
			AnimationOffsetPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, "m_Handle");
			AnimationOffsetPlayable.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, "m_NullPlayable");
			AnimationOffsetPlayable.NativeMethodInfoPtr_Create_Public_Static_AnimationOffsetPlayable_PlayableGraph_Vector3_Quaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663409);
			AnimationOffsetPlayable.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_Vector3_Quaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663410);
			AnimationOffsetPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663411);
			AnimationOffsetPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663412);
			AnimationOffsetPlayable.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationOffsetPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663413);
			AnimationOffsetPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationOffsetPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663414);
			AnimationOffsetPlayable.NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_Vector3_Quaternion_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663415);
			AnimationOffsetPlayable.NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_Vector3_byref_Quaternion_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, 100663417);
			AnimationOffsetPlayable.GetPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationOffsetPlayable.GetPositionInternal_InjectedDelegate>("UnityEngine.Animations.AnimationOffsetPlayable::GetPositionInternal_Injected");
			AnimationOffsetPlayable.SetPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationOffsetPlayable.SetPositionInternal_InjectedDelegate>("UnityEngine.Animations.AnimationOffsetPlayable::SetPositionInternal_Injected");
			AnimationOffsetPlayable.GetRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationOffsetPlayable.GetRotationInternal_InjectedDelegate>("UnityEngine.Animations.AnimationOffsetPlayable::GetRotationInternal_Injected");
			AnimationOffsetPlayable.SetRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationOffsetPlayable.SetRotationInternal_InjectedDelegate>("UnityEngine.Animations.AnimationOffsetPlayable::SetRotationInternal_Injected");
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0000B634 File Offset: 0x00009834
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationOffsetPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000B648 File Offset: 0x00009848
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0000B666 File Offset: 0x00009866
		public unsafe static AnimationOffsetPlayable m_NullPlayable
		{
			get
			{
				AnimationOffsetPlayable animationOffsetPlayable;
				IL2CPP.il2cpp_field_static_get_value(AnimationOffsetPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&animationOffsetPlayable));
				return animationOffsetPlayable;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationOffsetPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&value));
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000B678 File Offset: 0x00009878
		public static AnimationOffsetPlayable Null
		{
			get
			{
				return AnimationOffsetPlayable.m_NullPlayable;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0000B690 File Offset: 0x00009890
		public static explicit operator AnimationOffsetPlayable(Playable playable)
		{
			return new AnimationOffsetPlayable(playable.GetHandle());
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0000B6B0 File Offset: 0x000098B0
		public Vector3 GetPosition()
		{
			return AnimationOffsetPlayable.GetPositionInternal(ref this.m_Handle);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0000B6CD File Offset: 0x000098CD
		public void SetPosition(Vector3 value)
		{
			AnimationOffsetPlayable.SetPositionInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000B6E0 File Offset: 0x000098E0
		public Quaternion GetRotation()
		{
			return AnimationOffsetPlayable.GetRotationInternal(ref this.m_Handle);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000B6FD File Offset: 0x000098FD
		public void SetRotation(Quaternion value)
		{
			AnimationOffsetPlayable.SetRotationInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000B710 File Offset: 0x00009910
		public static Vector3 GetPositionInternal(ref PlayableHandle handle)
		{
			Vector3 vector;
			AnimationOffsetPlayable.GetPositionInternal_Injected(ref handle, out vector);
			return vector;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0000B726 File Offset: 0x00009926
		public static void SetPositionInternal(ref PlayableHandle handle, Vector3 value)
		{
			AnimationOffsetPlayable.SetPositionInternal_Injected(ref handle, ref value);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0000B730 File Offset: 0x00009930
		public static Quaternion GetRotationInternal(ref PlayableHandle handle)
		{
			Quaternion quaternion;
			AnimationOffsetPlayable.GetRotationInternal_Injected(ref handle, out quaternion);
			return quaternion;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0000B746 File Offset: 0x00009946
		public static void SetRotationInternal(ref PlayableHandle handle, Quaternion value)
		{
			AnimationOffsetPlayable.SetRotationInternal_Injected(ref handle, ref value);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000B750 File Offset: 0x00009950
		public static void GetPositionInternal_Injected(ref PlayableHandle handle, out Vector3 ret)
		{
			AnimationOffsetPlayable.GetPositionInternal_InjectedDelegateField(ref handle, out ret);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000B764 File Offset: 0x00009964
		public static void SetPositionInternal_Injected(ref PlayableHandle handle, ref Vector3 value)
		{
			AnimationOffsetPlayable.SetPositionInternal_InjectedDelegateField(ref handle, ref value);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0000B778 File Offset: 0x00009978
		public static void GetRotationInternal_Injected(ref PlayableHandle handle, out Quaternion ret)
		{
			AnimationOffsetPlayable.GetRotationInternal_InjectedDelegateField(ref handle, out ret);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0000B78C File Offset: 0x0000998C
		public static void SetRotationInternal_Injected(ref PlayableHandle handle, ref Quaternion value)
		{
			AnimationOffsetPlayable.SetRotationInternal_InjectedDelegateField(ref handle, ref value);
		}

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationOffsetPlayable_PlayableGraph_Vector3_Quaternion_Int32_0;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_Vector3_Quaternion_Int32_0;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_AnimationOffsetPlayable_0;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationOffsetPlayable_0;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Private_Static_Boolean_PlayableGraph_Vector3_Quaternion_byref_PlayableHandle_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandleInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_Vector3_byref_Quaternion_byref_PlayableHandle_0;

		// Token: 0x040001F7 RID: 503
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x040001F8 RID: 504
		private static readonly AnimationOffsetPlayable.GetPositionInternal_InjectedDelegate GetPositionInternal_InjectedDelegateField;

		// Token: 0x040001F9 RID: 505
		private static readonly AnimationOffsetPlayable.SetPositionInternal_InjectedDelegate SetPositionInternal_InjectedDelegateField;

		// Token: 0x040001FA RID: 506
		private static readonly AnimationOffsetPlayable.GetRotationInternal_InjectedDelegate GetRotationInternal_InjectedDelegateField;

		// Token: 0x040001FB RID: 507
		private static readonly AnimationOffsetPlayable.SetRotationInternal_InjectedDelegate SetRotationInternal_InjectedDelegateField;

		// Token: 0x02000128 RID: 296
		// (Invoke) Token: 0x06000576 RID: 1398
		private delegate void GetPositionInternal_InjectedDelegate(IntPtr handle, [Out] IntPtr ret);

		// Token: 0x02000129 RID: 297
		// (Invoke) Token: 0x06000578 RID: 1400
		private delegate void SetPositionInternal_InjectedDelegate(IntPtr handle, IntPtr value);

		// Token: 0x0200012A RID: 298
		// (Invoke) Token: 0x0600057A RID: 1402
		private delegate void GetRotationInternal_InjectedDelegate(IntPtr handle, [Out] IntPtr ret);

		// Token: 0x0200012B RID: 299
		// (Invoke) Token: 0x0600057C RID: 1404
		private delegate void SetRotationInternal_InjectedDelegate(IntPtr handle, IntPtr value);
	}
}
