using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E4 RID: 484
	public class FocusEventBase<T> : EventBase<T> where T : FocusEventBase<T>, new()
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x00079FCC File Offset: 0x000781CC
		// (set) Token: 0x060019AD RID: 6573 RVA: 0x0007A024 File Offset: 0x00078224
		public unsafe virtual Focusable relatedTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_get_relatedTarget_Public_Virtual_Final_New_get_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_set_relatedTarget_Private_set_Void_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x0007A080 File Offset: 0x00078280
		// (set) Token: 0x060019AF RID: 6575 RVA: 0x0007A0D8 File Offset: 0x000782D8
		public unsafe virtual FocusChangeDirection direction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_get_direction_Public_Virtual_Final_New_get_FocusChangeDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_set_direction_Private_set_Void_FocusChangeDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060019B0 RID: 6576 RVA: 0x0007A134 File Offset: 0x00078334
		// (set) Token: 0x060019B1 RID: 6577 RVA: 0x0007A18C File Offset: 0x0007838C
		public unsafe FocusController focusController
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_get_focusController_Protected_get_FocusController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_set_focusController_Private_set_Void_FocusController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x0007A1E8 File Offset: 0x000783E8
		// (set) Token: 0x060019B3 RID: 6579 RVA: 0x0007A238 File Offset: 0x00078438
		public unsafe bool IsFocusDelegated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_get_IsFocusDelegated_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_set_IsFocusDelegated_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0007A28C File Offset: 0x0007848C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648805, RefRangeEnd = 648807, XrefRangeStart = 648805, XrefRangeEnd = 648807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FocusEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x0007A2DC File Offset: 0x000784DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649957, XrefRangeEnd = 649965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0007A320 File Offset: 0x00078520
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 649979, RefRangeEnd = 649983, XrefRangeStart = 649965, XrefRangeEnd = 649979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController, bool bIsFocusDelegated = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relatedTarget);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(focusController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsFocusDelegated;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IEventHandler_Focusable_FocusChangeDirection_FocusController_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0007A3D0 File Offset: 0x000785D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 649989, RefRangeEnd = 649993, XrefRangeStart = 649983, XrefRangeEnd = 649989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FocusEventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0007A41C File Offset: 0x0007861C
		// Note: this type is marked as 'beforefieldinit'.
		static FocusEventBase()
		{
			Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "FocusEventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr);
			FocusEventBase<T>.NativeFieldInfoPtr_field_Private_Focusable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, "<relatedTarget>k__BackingField");
			FocusEventBase<T>.NativeFieldInfoPtr_field_Private_FocusChangeDirection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, "<direction>k__BackingField");
			FocusEventBase<T>.NativeFieldInfoPtr_field_Private_FocusController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, "<focusController>k__BackingField");
			FocusEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, "<IsFocusDelegated>k__BackingField");
			FocusEventBase<T>.NativeMethodInfoPtr_get_relatedTarget_Public_Virtual_Final_New_get_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666238);
			FocusEventBase<T>.NativeMethodInfoPtr_set_relatedTarget_Private_set_Void_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666239);
			FocusEventBase<T>.NativeMethodInfoPtr_get_direction_Public_Virtual_Final_New_get_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666240);
			FocusEventBase<T>.NativeMethodInfoPtr_set_direction_Private_set_Void_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666241);
			FocusEventBase<T>.NativeMethodInfoPtr_get_focusController_Protected_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666242);
			FocusEventBase<T>.NativeMethodInfoPtr_set_focusController_Private_set_Void_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666243);
			FocusEventBase<T>.NativeMethodInfoPtr_get_IsFocusDelegated_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666244);
			FocusEventBase<T>.NativeMethodInfoPtr_set_IsFocusDelegated_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666245);
			FocusEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666246);
			FocusEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666247);
			FocusEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IEventHandler_Focusable_FocusChangeDirection_FocusController_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666248);
			FocusEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusEventBase<T>>.NativeClassPtr, 100666249);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x00073A6B File Offset: 0x00071C6B
		public FocusEventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x0007A5C8 File Offset: 0x000787C8
		// (set) Token: 0x060019BB RID: 6587 RVA: 0x0007A5FC File Offset: 0x000787FC
		public unsafe Focusable field_Private_Focusable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_Focusable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_Focusable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x0007A624 File Offset: 0x00078824
		// (set) Token: 0x060019BD RID: 6589 RVA: 0x0007A658 File Offset: 0x00078858
		public unsafe FocusChangeDirection field_Private_FocusChangeDirection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_FocusChangeDirection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_FocusChangeDirection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x0007A680 File Offset: 0x00078880
		// (set) Token: 0x060019BF RID: 6591 RVA: 0x0007A6B4 File Offset: 0x000788B4
		public unsafe FocusController field_Private_FocusController_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_FocusController_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_FocusController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x0007A6DC File Offset: 0x000788DC
		// (set) Token: 0x060019C1 RID: 6593 RVA: 0x0007A704 File Offset: 0x00078904
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusEventBase<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x040011A7 RID: 4519
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Focusable_0;

		// Token: 0x040011A8 RID: 4520
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FocusChangeDirection_0;

		// Token: 0x040011A9 RID: 4521
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FocusController_0;

		// Token: 0x040011AA RID: 4522
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040011AB RID: 4523
		private static readonly IntPtr NativeMethodInfoPtr_get_relatedTarget_Public_Virtual_Final_New_get_Focusable_0;

		// Token: 0x040011AC RID: 4524
		private static readonly IntPtr NativeMethodInfoPtr_set_relatedTarget_Private_set_Void_Focusable_0;

		// Token: 0x040011AD RID: 4525
		private static readonly IntPtr NativeMethodInfoPtr_get_direction_Public_Virtual_Final_New_get_FocusChangeDirection_0;

		// Token: 0x040011AE RID: 4526
		private static readonly IntPtr NativeMethodInfoPtr_set_direction_Private_set_Void_FocusChangeDirection_0;

		// Token: 0x040011AF RID: 4527
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Protected_get_FocusController_0;

		// Token: 0x040011B0 RID: 4528
		private static readonly IntPtr NativeMethodInfoPtr_set_focusController_Private_set_Void_FocusController_0;

		// Token: 0x040011B1 RID: 4529
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFocusDelegated_Internal_get_Boolean_0;

		// Token: 0x040011B2 RID: 4530
		private static readonly IntPtr NativeMethodInfoPtr_set_IsFocusDelegated_Private_set_Void_Boolean_0;

		// Token: 0x040011B3 RID: 4531
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040011B4 RID: 4532
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040011B5 RID: 4533
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_IEventHandler_Focusable_FocusChangeDirection_FocusController_Boolean_0;

		// Token: 0x040011B6 RID: 4534
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
