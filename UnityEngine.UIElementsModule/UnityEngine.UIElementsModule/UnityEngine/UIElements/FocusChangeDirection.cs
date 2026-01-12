using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002F RID: 47
	public class FocusChangeDirection : Object
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000B1D4 File Offset: 0x000093D4
		public unsafe static FocusChangeDirection unspecified
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622317, XrefRangeEnd = 622321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusChangeDirection.NativeMethodInfoPtr_get_unspecified_Public_Static_get_FocusChangeDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000B21C File Offset: 0x0000941C
		public unsafe static FocusChangeDirection none
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622321, XrefRangeEnd = 622325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusChangeDirection.NativeMethodInfoPtr_get_none_Public_Static_get_FocusChangeDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000B264 File Offset: 0x00009464
		public unsafe static FocusChangeDirection lastValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622325, XrefRangeEnd = 622329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusChangeDirection.NativeMethodInfoPtr_get_lastValue_Protected_Static_get_FocusChangeDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000B2AC File Offset: 0x000094AC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FocusChangeDirection(int value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusChangeDirection.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000B30C File Offset: 0x0000950C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622329, RefRangeEnd = 622330, XrefRangeStart = 622329, XrefRangeEnd = 622329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator int(FocusChangeDirection fcd)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fcd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusChangeDirection.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_FocusChangeDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000B364 File Offset: 0x00009564
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593651, RefRangeEnd = 593653, XrefRangeStart = 593651, XrefRangeEnd = 593653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusChangeDirection.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000B3A8 File Offset: 0x000095A8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FocusChangeDirection.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000B3F8 File Offset: 0x000095F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622330, XrefRangeEnd = 622331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ApplyTo(FocusController focusController, Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusController);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FocusChangeDirection.NativeMethodInfoPtr_ApplyTo_Internal_Virtual_New_Void_FocusController_Focusable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B474 File Offset: 0x00009674
		// Note: this type is marked as 'beforefieldinit'.
		static FocusChangeDirection()
		{
			Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "FocusChangeDirection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr);
			FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, "<unspecified>k__BackingField");
			FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, "<none>k__BackingField");
			FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, "<lastValue>k__BackingField");
			FocusChangeDirection.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, "m_Value");
			FocusChangeDirection.NativeMethodInfoPtr_get_unspecified_Public_Static_get_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663514);
			FocusChangeDirection.NativeMethodInfoPtr_get_none_Public_Static_get_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663515);
			FocusChangeDirection.NativeMethodInfoPtr_get_lastValue_Protected_Static_get_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663516);
			FocusChangeDirection.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663517);
			FocusChangeDirection.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663518);
			FocusChangeDirection.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663519);
			FocusChangeDirection.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663520);
			FocusChangeDirection.NativeMethodInfoPtr_ApplyTo_Internal_Virtual_New_Void_FocusController_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusChangeDirection>.NativeClassPtr, 100663521);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000022B4 File Offset: 0x000004B4
		public FocusChangeDirection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000B594 File Offset: 0x00009794
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000B5BF File Offset: 0x000097BF
		public unsafe static FocusChangeDirection field_Private_Static_FocusChangeDirection_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000B5D4 File Offset: 0x000097D4
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000B5FF File Offset: 0x000097FF
		public unsafe static FocusChangeDirection field_Private_Static_FocusChangeDirection_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000B614 File Offset: 0x00009814
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000B63F File Offset: 0x0000983F
		public unsafe static FocusChangeDirection field_Private_Static_FocusChangeDirection_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FocusChangeDirection.NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000B654 File Offset: 0x00009854
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000B67C File Offset: 0x0000987C
		public unsafe int m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusChangeDirection.NativeFieldInfoPtr_m_Value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusChangeDirection.NativeFieldInfoPtr_m_Value)) = value;
			}
		}

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_1;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_FocusChangeDirection_2;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_get_unspecified_Public_Static_get_FocusChangeDirection_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_get_none_Public_Static_get_FocusChangeDirection_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_get_lastValue_Protected_Static_get_FocusChangeDirection_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_FocusChangeDirection_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTo_Internal_Virtual_New_Void_FocusController_Focusable_0;
	}
}
