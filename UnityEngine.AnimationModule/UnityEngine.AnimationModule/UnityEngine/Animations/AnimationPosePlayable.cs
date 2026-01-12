using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x02000135 RID: 309
	[StructLayout(2)]
	public struct AnimationPosePlayable
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167472, XrefRangeEnd = 1167481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationPosePlayable(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPosePlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0000BF08 File Offset: 0x0000A108
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPosePlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0000BF4C File Offset: 0x0000A14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167481, XrefRangeEnd = 1167489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimationPosePlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPosePlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationPosePlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationPosePlayable()
		{
			Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationPosePlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr);
			AnimationPosePlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr, "m_Handle");
			AnimationPosePlayable.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr, "m_NullPlayable");
			AnimationPosePlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr, 100663429);
			AnimationPosePlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr, 100663430);
			AnimationPosePlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationPosePlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr, 100663431);
			AnimationPosePlayable.GetMustReadPreviousPoseInternalDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.GetMustReadPreviousPoseInternalDelegate>("UnityEngine.Animations.AnimationPosePlayable::GetMustReadPreviousPoseInternal");
			AnimationPosePlayable.SetMustReadPreviousPoseInternalDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.SetMustReadPreviousPoseInternalDelegate>("UnityEngine.Animations.AnimationPosePlayable::SetMustReadPreviousPoseInternal");
			AnimationPosePlayable.GetReadDefaultPoseInternalDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.GetReadDefaultPoseInternalDelegate>("UnityEngine.Animations.AnimationPosePlayable::GetReadDefaultPoseInternal");
			AnimationPosePlayable.SetReadDefaultPoseInternalDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.SetReadDefaultPoseInternalDelegate>("UnityEngine.Animations.AnimationPosePlayable::SetReadDefaultPoseInternal");
			AnimationPosePlayable.GetApplyFootIKInternalDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.GetApplyFootIKInternalDelegate>("UnityEngine.Animations.AnimationPosePlayable::GetApplyFootIKInternal");
			AnimationPosePlayable.SetApplyFootIKInternalDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.SetApplyFootIKInternalDelegate>("UnityEngine.Animations.AnimationPosePlayable::SetApplyFootIKInternal");
			AnimationPosePlayable.CreateHandleInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationPosePlayable.CreateHandleInternal_InjectedDelegate>("UnityEngine.Animations.AnimationPosePlayable::CreateHandleInternal_Injected");
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0000C09D File Offset: 0x0000A29D
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationPosePlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0000C0CE File Offset: 0x0000A2CE
		public unsafe static AnimationPosePlayable m_NullPlayable
		{
			get
			{
				AnimationPosePlayable animationPosePlayable;
				IL2CPP.il2cpp_field_static_get_value(AnimationPosePlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&animationPosePlayable));
				return animationPosePlayable;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationPosePlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&value));
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		public static AnimationPosePlayable Null
		{
			get
			{
				return AnimationPosePlayable.m_NullPlayable;
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public static AnimationPosePlayable Create(PlayableGraph graph)
		{
			PlayableHandle playableHandle = AnimationPosePlayable.CreateHandle(graph);
			return new AnimationPosePlayable(playableHandle);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0000C118 File Offset: 0x0000A318
		public static PlayableHandle CreateHandle(PlayableGraph graph)
		{
			PlayableHandle @null = PlayableHandle.Null;
			bool flag = !AnimationPosePlayable.CreateHandleInternal(graph, ref @null);
			PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = PlayableHandle.Null;
			}
			else
			{
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0000C148 File Offset: 0x0000A348
		public static implicit operator Playable(AnimationPosePlayable playable)
		{
			return new Playable(playable.GetHandle());
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0000C168 File Offset: 0x0000A368
		public static explicit operator AnimationPosePlayable(Playable playable)
		{
			return new AnimationPosePlayable(playable.GetHandle());
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0000C188 File Offset: 0x0000A388
		public bool GetMustReadPreviousPose()
		{
			return AnimationPosePlayable.GetMustReadPreviousPoseInternal(ref this.m_Handle);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0000C1A5 File Offset: 0x0000A3A5
		public void SetMustReadPreviousPose(bool value)
		{
			AnimationPosePlayable.SetMustReadPreviousPoseInternal(ref this.m_Handle, value);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
		public bool GetReadDefaultPose()
		{
			return AnimationPosePlayable.GetReadDefaultPoseInternal(ref this.m_Handle);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0000C1D5 File Offset: 0x0000A3D5
		public void SetReadDefaultPose(bool value)
		{
			AnimationPosePlayable.SetReadDefaultPoseInternal(ref this.m_Handle, value);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		public bool GetApplyFootIK()
		{
			return AnimationPosePlayable.GetApplyFootIKInternal(ref this.m_Handle);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0000C205 File Offset: 0x0000A405
		public void SetApplyFootIK(bool value)
		{
			AnimationPosePlayable.SetApplyFootIKInternal(ref this.m_Handle, value);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0000C215 File Offset: 0x0000A415
		public static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle)
		{
			return AnimationPosePlayable.CreateHandleInternal_Injected(ref graph, ref handle);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0000C21F File Offset: 0x0000A41F
		public static bool GetMustReadPreviousPoseInternal(ref PlayableHandle handle)
		{
			return AnimationPosePlayable.GetMustReadPreviousPoseInternalDelegateField(ref handle);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0000C22F File Offset: 0x0000A42F
		public static void SetMustReadPreviousPoseInternal(ref PlayableHandle handle, bool value)
		{
			AnimationPosePlayable.SetMustReadPreviousPoseInternalDelegateField(ref handle, value);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0000C243 File Offset: 0x0000A443
		public static bool GetReadDefaultPoseInternal(ref PlayableHandle handle)
		{
			return AnimationPosePlayable.GetReadDefaultPoseInternalDelegateField(ref handle);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0000C253 File Offset: 0x0000A453
		public static void SetReadDefaultPoseInternal(ref PlayableHandle handle, bool value)
		{
			AnimationPosePlayable.SetReadDefaultPoseInternalDelegateField(ref handle, value);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000C267 File Offset: 0x0000A467
		public static bool GetApplyFootIKInternal(ref PlayableHandle handle)
		{
			return AnimationPosePlayable.GetApplyFootIKInternalDelegateField(ref handle);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0000C277 File Offset: 0x0000A477
		public static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value)
		{
			AnimationPosePlayable.SetApplyFootIKInternalDelegateField(ref handle, value);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0000C28B File Offset: 0x0000A48B
		public static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle)
		{
			return AnimationPosePlayable.CreateHandleInternal_InjectedDelegateField(ref graph, ref handle);
		}

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationPosePlayable_0;

		// Token: 0x04000214 RID: 532
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x04000215 RID: 533
		private static readonly AnimationPosePlayable.GetMustReadPreviousPoseInternalDelegate GetMustReadPreviousPoseInternalDelegateField;

		// Token: 0x04000216 RID: 534
		private static readonly AnimationPosePlayable.SetMustReadPreviousPoseInternalDelegate SetMustReadPreviousPoseInternalDelegateField;

		// Token: 0x04000217 RID: 535
		private static readonly AnimationPosePlayable.GetReadDefaultPoseInternalDelegate GetReadDefaultPoseInternalDelegateField;

		// Token: 0x04000218 RID: 536
		private static readonly AnimationPosePlayable.SetReadDefaultPoseInternalDelegate SetReadDefaultPoseInternalDelegateField;

		// Token: 0x04000219 RID: 537
		private static readonly AnimationPosePlayable.GetApplyFootIKInternalDelegate GetApplyFootIKInternalDelegateField;

		// Token: 0x0400021A RID: 538
		private static readonly AnimationPosePlayable.SetApplyFootIKInternalDelegate SetApplyFootIKInternalDelegateField;

		// Token: 0x0400021B RID: 539
		private static readonly AnimationPosePlayable.CreateHandleInternal_InjectedDelegate CreateHandleInternal_InjectedDelegateField;

		// Token: 0x02000136 RID: 310
		// (Invoke) Token: 0x060005BC RID: 1468
		private delegate bool GetMustReadPreviousPoseInternalDelegate(IntPtr handle);

		// Token: 0x02000137 RID: 311
		// (Invoke) Token: 0x060005BE RID: 1470
		private delegate void SetMustReadPreviousPoseInternalDelegate(IntPtr handle, bool value);

		// Token: 0x02000138 RID: 312
		// (Invoke) Token: 0x060005C0 RID: 1472
		private delegate bool GetReadDefaultPoseInternalDelegate(IntPtr handle);

		// Token: 0x02000139 RID: 313
		// (Invoke) Token: 0x060005C2 RID: 1474
		private delegate void SetReadDefaultPoseInternalDelegate(IntPtr handle, bool value);

		// Token: 0x0200013A RID: 314
		// (Invoke) Token: 0x060005C4 RID: 1476
		private delegate bool GetApplyFootIKInternalDelegate(IntPtr handle);

		// Token: 0x0200013B RID: 315
		// (Invoke) Token: 0x060005C6 RID: 1478
		private delegate void SetApplyFootIKInternalDelegate(IntPtr handle, bool value);

		// Token: 0x0200013C RID: 316
		// (Invoke) Token: 0x060005C8 RID: 1480
		private delegate bool CreateHandleInternal_InjectedDelegate(IntPtr graph, IntPtr handle);
	}
}
