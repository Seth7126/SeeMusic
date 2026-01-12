using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200001A RID: 26
	public class AutoIncrementValue : Object
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000AA00 File Offset: 0x00008C00
		// (set) Token: 0x06000168 RID: 360 RVA: 0x0000AA50 File Offset: 0x00008C50
		public unsafe bool Auto
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementValue.NativeMethodInfoPtr_get_Auto_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementValue.NativeMethodInfoPtr_set_Auto_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000AAA4 File Offset: 0x00008CA4
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000AB08 File Offset: 0x00008D08
		public unsafe virtual Object Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_get_Current_Internal_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_set_Current_Internal_Abstract_Virtual_New_set_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000AB6C File Offset: 0x00008D6C
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000ABC8 File Offset: 0x00008DC8
		public unsafe virtual long Seed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_get_Seed_Internal_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_set_Seed_Internal_Abstract_Virtual_New_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000AC28 File Offset: 0x00008E28
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000AC84 File Offset: 0x00008E84
		public unsafe virtual long Step
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_get_Step_Internal_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_set_Step_Internal_Abstract_Virtual_New_set_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000ACE4 File Offset: 0x00008EE4
		public unsafe virtual Type DataType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_get_DataType_Internal_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000AD48 File Offset: 0x00008F48
		[CallerCount(0)]
		public unsafe virtual void SetCurrent(Object value, IFormatProvider formatProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_SetCurrent_Internal_Abstract_Virtual_New_Void_Object_IFormatProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000ADC4 File Offset: 0x00008FC4
		[CallerCount(0)]
		public unsafe virtual void SetCurrentAndIncrement(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Abstract_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000AE28 File Offset: 0x00009028
		[CallerCount(0)]
		public unsafe virtual void MoveAfter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AutoIncrementValue.NativeMethodInfoPtr_MoveAfter_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000AE78 File Offset: 0x00009078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679476, XrefRangeEnd = 679485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AutoIncrementValue Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementValue.NativeMethodInfoPtr_Clone_Internal_AutoIncrementValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AutoIncrementValue>(intPtr3) : null;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000AED0 File Offset: 0x000090D0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AutoIncrementValue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementValue.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000AF1C File Offset: 0x0000911C
		// Note: this type is marked as 'beforefieldinit'.
		static AutoIncrementValue()
		{
			Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "AutoIncrementValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr);
			AutoIncrementValue.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, "<Auto>k__BackingField");
			AutoIncrementValue.NativeMethodInfoPtr_get_Auto_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663512);
			AutoIncrementValue.NativeMethodInfoPtr_set_Auto_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663513);
			AutoIncrementValue.NativeMethodInfoPtr_get_Current_Internal_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663514);
			AutoIncrementValue.NativeMethodInfoPtr_set_Current_Internal_Abstract_Virtual_New_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663515);
			AutoIncrementValue.NativeMethodInfoPtr_get_Seed_Internal_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663516);
			AutoIncrementValue.NativeMethodInfoPtr_set_Seed_Internal_Abstract_Virtual_New_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663517);
			AutoIncrementValue.NativeMethodInfoPtr_get_Step_Internal_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663518);
			AutoIncrementValue.NativeMethodInfoPtr_set_Step_Internal_Abstract_Virtual_New_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663519);
			AutoIncrementValue.NativeMethodInfoPtr_get_DataType_Internal_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663520);
			AutoIncrementValue.NativeMethodInfoPtr_SetCurrent_Internal_Abstract_Virtual_New_Void_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663521);
			AutoIncrementValue.NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Abstract_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663522);
			AutoIncrementValue.NativeMethodInfoPtr_MoveAfter_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663523);
			AutoIncrementValue.NativeMethodInfoPtr_Clone_Internal_AutoIncrementValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663524);
			AutoIncrementValue.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementValue>.NativeClassPtr, 100663525);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000022B0 File Offset: 0x000004B0
		public AutoIncrementValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000B078 File Offset: 0x00009278
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000B0A0 File Offset: 0x000092A0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementValue.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementValue.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_get_Auto_Internal_get_Boolean_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_set_Auto_Internal_set_Void_Boolean_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Internal_Abstract_Virtual_New_get_Object_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_set_Current_Internal_Abstract_Virtual_New_set_Void_Object_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_get_Seed_Internal_Abstract_Virtual_New_get_Int64_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_set_Seed_Internal_Abstract_Virtual_New_set_Void_Int64_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_get_Step_Internal_Abstract_Virtual_New_get_Int64_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_set_Step_Internal_Abstract_Virtual_New_set_Void_Int64_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_get_DataType_Internal_Abstract_Virtual_New_get_Type_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrent_Internal_Abstract_Virtual_New_Void_Object_IFormatProvider_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Abstract_Virtual_New_Void_Object_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_MoveAfter_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_AutoIncrementValue_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
