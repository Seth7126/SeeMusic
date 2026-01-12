using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000046 RID: 70
	public class KeyboardNavigationManipulator : Manipulator
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x0000F5EC File Offset: 0x0000D7EC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52561, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardNavigationManipulator(Action<KeyboardNavigationOperation, EventBase> action)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr__ctor_Public_Void_Action_2_KeyboardNavigationOperation_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000F650 File Offset: 0x0000D850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623456, XrefRangeEnd = 623493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RegisterCallbacksOnTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardNavigationManipulator.NativeMethodInfoPtr_RegisterCallbacksOnTarget_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623493, XrefRangeEnd = 623530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UnregisterCallbacksFromTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardNavigationManipulator.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623530, XrefRangeEnd = 623540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_OnKeyDown_Internal_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000F74C File Offset: 0x0000D94C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623540, XrefRangeEnd = 623549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRuntimeKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_OnRuntimeKeyDown_Private_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623549, XrefRangeEnd = 623562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEditorKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_OnEditorKeyDown_Private_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000F804 File Offset: 0x0000DA04
		[CallerCount(0)]
		public unsafe void OnNavigationCancel(NavigationCancelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_OnNavigationCancel_Private_Void_NavigationCancelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000F860 File Offset: 0x0000DA60
		[CallerCount(0)]
		public unsafe void OnNavigationSubmit(NavigationSubmitEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_OnNavigationSubmit_Private_Void_NavigationSubmitEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000F8BC File Offset: 0x0000DABC
		[CallerCount(0)]
		public unsafe void OnNavigationMove(NavigationMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_OnNavigationMove_Private_Void_NavigationMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000F918 File Offset: 0x0000DB18
		[CallerCount(0)]
		public unsafe void Invoke(KeyboardNavigationOperation operation, EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr_Invoke_Private_Void_KeyboardNavigationOperation_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000F984 File Offset: 0x0000DB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623562, XrefRangeEnd = 623566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static KeyboardNavigationOperation _OnRuntimeKeyDown_g__GetOperation_5_0(ref KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0 A_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr__OnRuntimeKeyDown_g__GetOperation_5_0_Internal_Static_KeyboardNavigationOperation_byref_ValueTypeCompilerGeneratedNPrivateSealedKeev0_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623566, XrefRangeEnd = 623570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static KeyboardNavigationOperation _OnEditorKeyDown_g__GetOperation_6_0(ref KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1 A_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardNavigationManipulator.NativeMethodInfoPtr__OnEditorKeyDown_g__GetOperation_6_0_Internal_Static_KeyboardNavigationOperation_byref_ValueTypeCompilerGeneratedNPrivateSealedKeev1_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000FA3C File Offset: 0x0000DC3C
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardNavigationManipulator()
		{
			Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "KeyboardNavigationManipulator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr);
			KeyboardNavigationManipulator.NativeFieldInfoPtr_m_Action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, "m_Action");
			KeyboardNavigationManipulator.NativeMethodInfoPtr__ctor_Public_Void_Action_2_KeyboardNavigationOperation_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663616);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_RegisterCallbacksOnTarget_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663617);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663618);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_OnKeyDown_Internal_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663619);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_OnRuntimeKeyDown_Private_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663620);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_OnEditorKeyDown_Private_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663621);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_OnNavigationCancel_Private_Void_NavigationCancelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663622);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_OnNavigationSubmit_Private_Void_NavigationSubmitEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663623);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_OnNavigationMove_Private_Void_NavigationMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663624);
			KeyboardNavigationManipulator.NativeMethodInfoPtr_Invoke_Private_Void_KeyboardNavigationOperation_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663625);
			KeyboardNavigationManipulator.NativeMethodInfoPtr__OnRuntimeKeyDown_g__GetOperation_5_0_Internal_Static_KeyboardNavigationOperation_byref_ValueTypeCompilerGeneratedNPrivateSealedKeev0_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663626);
			KeyboardNavigationManipulator.NativeMethodInfoPtr__OnEditorKeyDown_g__GetOperation_6_0_Internal_Static_KeyboardNavigationOperation_byref_ValueTypeCompilerGeneratedNPrivateSealedKeev1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, 100663627);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000FB70 File Offset: 0x0000DD70
		public KeyboardNavigationManipulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000FB7C File Offset: 0x0000DD7C
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000FBB0 File Offset: 0x0000DDB0
		public unsafe Action<KeyboardNavigationOperation, EventBase> m_Action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardNavigationManipulator.NativeFieldInfoPtr_m_Action);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<KeyboardNavigationOperation, EventBase>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardNavigationManipulator.NativeFieldInfoPtr_m_Action), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeFieldInfoPtr_m_Action;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_2_KeyboardNavigationOperation_EventBase_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallbacksOnTarget_Protected_Virtual_Void_0;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Protected_Virtual_Void_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr_OnKeyDown_Internal_Void_KeyDownEvent_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_OnRuntimeKeyDown_Private_Void_KeyDownEvent_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_OnEditorKeyDown_Private_Void_KeyDownEvent_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_OnNavigationCancel_Private_Void_NavigationCancelEvent_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_OnNavigationSubmit_Private_Void_NavigationSubmitEvent_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_OnNavigationMove_Private_Void_NavigationMoveEvent_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Private_Void_KeyboardNavigationOperation_EventBase_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr__OnRuntimeKeyDown_g__GetOperation_5_0_Internal_Static_KeyboardNavigationOperation_byref_ValueTypeCompilerGeneratedNPrivateSealedKeev0_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr__OnEditorKeyDown_g__GetOperation_6_0_Internal_Static_KeyboardNavigationOperation_byref_ValueTypeCompilerGeneratedNPrivateSealedKeev1_0;

		// Token: 0x02000047 RID: 71
		[ObfuscatedName("UnityEngine.UIElements.KeyboardNavigationManipulator/<>c__DisplayClass5_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedKeev0 : ValueType
		{
			// Token: 0x06000308 RID: 776 RVA: 0x0000FBD5 File Offset: 0x0000DDD5
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedKeev0()
			{
				Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0>.NativeClassPtr);
				KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0.NativeFieldInfoPtr_evt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0>.NativeClassPtr, "evt");
			}

			// Token: 0x06000309 RID: 777 RVA: 0x0000679C File Offset: 0x0000499C
			public ValueTypeCompilerGeneratedNPrivateSealedKeev0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600030A RID: 778 RVA: 0x0000FC09 File Offset: 0x0000DE09
			public ValueTypeCompilerGeneratedNPrivateSealedKeev0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0>.NativeClassPtr))
			{
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x0600030B RID: 779 RVA: 0x0000FC1C File Offset: 0x0000DE1C
			// (set) Token: 0x0600030C RID: 780 RVA: 0x0000FC50 File Offset: 0x0000DE50
			public unsafe KeyDownEvent evt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0.NativeFieldInfoPtr_evt);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyDownEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev0.NativeFieldInfoPtr_evt), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400020F RID: 527
			private static readonly IntPtr NativeFieldInfoPtr_evt;
		}

		// Token: 0x02000048 RID: 72
		[ObfuscatedName("UnityEngine.UIElements.KeyboardNavigationManipulator/<>c__DisplayClass6_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedKeev1 : ValueType
		{
			// Token: 0x0600030D RID: 781 RVA: 0x0000FC75 File Offset: 0x0000DE75
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedKeev1()
			{
				Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KeyboardNavigationManipulator>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1>.NativeClassPtr);
				KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1.NativeFieldInfoPtr_evt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1>.NativeClassPtr, "evt");
			}

			// Token: 0x0600030E RID: 782 RVA: 0x0000679C File Offset: 0x0000499C
			public ValueTypeCompilerGeneratedNPrivateSealedKeev1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600030F RID: 783 RVA: 0x0000FCA9 File Offset: 0x0000DEA9
			public ValueTypeCompilerGeneratedNPrivateSealedKeev1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1>.NativeClassPtr))
			{
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000310 RID: 784 RVA: 0x0000FCBC File Offset: 0x0000DEBC
			// (set) Token: 0x06000311 RID: 785 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
			public unsafe KeyDownEvent evt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1.NativeFieldInfoPtr_evt);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyDownEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardNavigationManipulator.ValueTypeCompilerGeneratedNPrivateSealedKeev1.NativeFieldInfoPtr_evt), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000210 RID: 528
			private static readonly IntPtr NativeFieldInfoPtr_evt;
		}
	}
}
