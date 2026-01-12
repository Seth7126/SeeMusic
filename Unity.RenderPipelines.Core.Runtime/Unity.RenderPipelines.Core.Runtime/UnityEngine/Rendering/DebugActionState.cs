using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000CA RID: 202
	public class DebugActionState : Object
	{
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0002EE94 File Offset: 0x0002D094
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x0002EEE4 File Offset: 0x0002D0E4
		public unsafe bool runningAction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_get_runningAction_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_set_runningAction_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0002EF38 File Offset: 0x0002D138
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x0002EF88 File Offset: 0x0002D188
		public unsafe float actionState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_get_actionState_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_set_actionState_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002EFDC File Offset: 0x0002D1DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 929893, RefRangeEnd = 929897, XrefRangeStart = 929888, XrefRangeEnd = 929893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Trigger(int triggerCount, float state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref triggerCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_Trigger_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002F044 File Offset: 0x0002D244
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929904, RefRangeEnd = 929905, XrefRangeStart = 929897, XrefRangeEnd = 929904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TriggerWithButton(Il2CppStringArray buttons, float state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buttons);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_TriggerWithButton_Public_Void_Il2CppStringArray_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002F0B0 File Offset: 0x0002D2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929905, XrefRangeEnd = 929907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TriggerWithAxis(string axis, float state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(axis);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_TriggerWithAxis_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002F11C File Offset: 0x0002D31C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929914, RefRangeEnd = 929915, XrefRangeStart = 929907, XrefRangeEnd = 929914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TriggerWithKey(Il2CppStructArray<KeyCode> keys, float state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keys);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_TriggerWithKey_Public_Void_Il2CppStructArray_1_KeyCode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002F188 File Offset: 0x0002D388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929915, XrefRangeEnd = 929916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002F1CC File Offset: 0x0002D3CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929926, RefRangeEnd = 929928, XrefRangeStart = 929916, XrefRangeEnd = 929926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(DebugActionDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr_Update_Public_Void_DebugActionDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002F228 File Offset: 0x0002D428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929928, XrefRangeEnd = 929933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugActionState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0002F274 File Offset: 0x0002D474
		// Note: this type is marked as 'beforefieldinit'.
		static DebugActionState()
		{
			Il2CppClassPointerStore<DebugActionState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DebugActionState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr);
			DebugActionState.NativeFieldInfoPtr_m_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "m_Type");
			DebugActionState.NativeFieldInfoPtr_m_PressedButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "m_PressedButtons");
			DebugActionState.NativeFieldInfoPtr_m_PressedAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "m_PressedAxis");
			DebugActionState.NativeFieldInfoPtr_m_PressedKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "m_PressedKeys");
			DebugActionState.NativeFieldInfoPtr_m_TriggerPressedUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "m_TriggerPressedUp");
			DebugActionState.NativeFieldInfoPtr_m_Timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "m_Timer");
			DebugActionState.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "<runningAction>k__BackingField");
			DebugActionState.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, "<actionState>k__BackingField");
			DebugActionState.NativeMethodInfoPtr_get_runningAction_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664278);
			DebugActionState.NativeMethodInfoPtr_set_runningAction_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664279);
			DebugActionState.NativeMethodInfoPtr_get_actionState_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664280);
			DebugActionState.NativeMethodInfoPtr_set_actionState_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664281);
			DebugActionState.NativeMethodInfoPtr_Trigger_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664282);
			DebugActionState.NativeMethodInfoPtr_TriggerWithButton_Public_Void_Il2CppStringArray_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664283);
			DebugActionState.NativeMethodInfoPtr_TriggerWithAxis_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664284);
			DebugActionState.NativeMethodInfoPtr_TriggerWithKey_Public_Void_Il2CppStructArray_1_KeyCode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664285);
			DebugActionState.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664286);
			DebugActionState.NativeMethodInfoPtr_Update_Public_Void_DebugActionDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664287);
			DebugActionState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionState>.NativeClassPtr, 100664288);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DebugActionState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0002F420 File Offset: 0x0002D620
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0002F448 File Offset: 0x0002D648
		public unsafe DebugActionState.DebugActionKeyType m_Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_Type)) = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0002F46C File Offset: 0x0002D66C
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0002F4A0 File Offset: 0x0002D6A0
		public unsafe Il2CppStringArray m_PressedButtons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_PressedButtons);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_PressedButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0002F4C8 File Offset: 0x0002D6C8
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x0002F4F1 File Offset: 0x0002D6F1
		public unsafe string m_PressedAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_PressedAxis);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_PressedAxis), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0002F518 File Offset: 0x0002D718
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0002F54C File Offset: 0x0002D74C
		public unsafe Il2CppStructArray<KeyCode> m_PressedKeys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_PressedKeys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<KeyCode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_PressedKeys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0002F574 File Offset: 0x0002D774
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0002F5A8 File Offset: 0x0002D7A8
		public unsafe Il2CppStructArray<bool> m_TriggerPressedUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_TriggerPressedUp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_TriggerPressedUp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0002F5D0 File Offset: 0x0002D7D0
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		public unsafe float m_Timer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_Timer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_m_Timer)) = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0002F61C File Offset: 0x0002D81C
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0002F644 File Offset: 0x0002D844
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002F668 File Offset: 0x0002D868
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0002F690 File Offset: 0x0002D890
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionState.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeFieldInfoPtr_m_Type;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeFieldInfoPtr_m_PressedButtons;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeFieldInfoPtr_m_PressedAxis;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeFieldInfoPtr_m_PressedKeys;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeFieldInfoPtr_m_TriggerPressedUp;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeFieldInfoPtr_m_Timer;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeMethodInfoPtr_get_runningAction_Internal_get_Boolean_0;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_set_runningAction_Private_set_Void_Boolean_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_get_actionState_Internal_get_Single_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_set_actionState_Private_set_Void_Single_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr_Trigger_Private_Void_Int32_Single_0;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr_TriggerWithButton_Public_Void_Il2CppStringArray_Single_0;

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeMethodInfoPtr_TriggerWithAxis_Public_Void_String_Single_0;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeMethodInfoPtr_TriggerWithKey_Public_Void_Il2CppStructArray_1_KeyCode_Single_0;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_DebugActionDesc_0;

		// Token: 0x04000730 RID: 1840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000CB RID: 203
		public enum DebugActionKeyType
		{
			// Token: 0x04000732 RID: 1842
			Button,
			// Token: 0x04000733 RID: 1843
			Axis,
			// Token: 0x04000734 RID: 1844
			Key
		}
	}
}
