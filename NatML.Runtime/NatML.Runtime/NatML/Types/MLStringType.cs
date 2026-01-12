using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace NatML.Types
{
	// Token: 0x02000021 RID: 33
	public class MLStringType : MLFeatureType
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00007EF4 File Offset: 0x000060F4
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00007F50 File Offset: 0x00006150
		public unsafe virtual int length
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLStringType.NativeMethodInfoPtr_get_length_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLStringType.NativeMethodInfoPtr_set_length_Protected_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007FB0 File Offset: 0x000061B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1120785, RefRangeEnd = 1120788, XrefRangeStart = 1120776, XrefRangeEnd = 1120785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLStringType(int length, string name = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLStringType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLStringType.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008028 File Offset: 0x00006228
		// Note: this type is marked as 'beforefieldinit'.
		static MLStringType()
		{
			Il2CppClassPointerStore<MLStringType>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Types", "MLStringType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLStringType>.NativeClassPtr);
			MLStringType.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLStringType>.NativeClassPtr, "<length>k__BackingField");
			MLStringType.NativeMethodInfoPtr_get_length_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringType>.NativeClassPtr, 100663413);
			MLStringType.NativeMethodInfoPtr_set_length_Protected_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringType>.NativeClassPtr, 100663414);
			MLStringType.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringType>.NativeClassPtr, 100663415);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006FFC File Offset: 0x000051FC
		public MLStringType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000080A8 File Offset: 0x000062A8
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000080D0 File Offset: 0x000062D0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLStringType.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLStringType.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_get_length_Public_Virtual_New_get_Int32_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_set_length_Protected_Virtual_New_set_Void_Int32_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;
	}
}
