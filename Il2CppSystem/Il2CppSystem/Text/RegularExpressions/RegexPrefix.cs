using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F7 RID: 247
	public sealed class RegexPrefix : ValueType
	{
		// Token: 0x06000CE1 RID: 3297 RVA: 0x000427F4 File Offset: 0x000409F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576867, RefRangeEnd = 576869, XrefRangeStart = 576866, XrefRangeEnd = 576867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexPrefix(string prefix, bool ci)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ci;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexPrefix.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00042870 File Offset: 0x00040A70
		public unsafe bool CaseInsensitive
		{
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexPrefix.NativeMethodInfoPtr_get_CaseInsensitive_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x000428C8 File Offset: 0x00040AC8
		public unsafe static RegexPrefix Empty
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 576901, XrefRangeEnd = 576905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexPrefix.NativeMethodInfoPtr_get_Empty_Internal_Static_get_RegexPrefix_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RegexPrefix(intPtr);
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00042904 File Offset: 0x00040B04
		public unsafe string Prefix
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexPrefix.NativeMethodInfoPtr_get_Prefix_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00042954 File Offset: 0x00040B54
		// Note: this type is marked as 'beforefieldinit'.
		static RegexPrefix()
		{
			Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexPrefix");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr);
			RegexPrefix.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, "<CaseInsensitive>k__BackingField");
			RegexPrefix.NativeFieldInfoPtr_field_Private_Static_RegexPrefix_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, "<Empty>k__BackingField");
			RegexPrefix.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, "<Prefix>k__BackingField");
			RegexPrefix.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, 100664859);
			RegexPrefix.NativeMethodInfoPtr_get_CaseInsensitive_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, 100664860);
			RegexPrefix.NativeMethodInfoPtr_get_Empty_Internal_Static_get_RegexPrefix_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, 100664861);
			RegexPrefix.NativeMethodInfoPtr_get_Prefix_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, 100664862);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x000042F3 File Offset: 0x000024F3
		public RegexPrefix(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00042A10 File Offset: 0x00040C10
		public RegexPrefix()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr))
		{
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00042A24 File Offset: 0x00040C24
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x00042A4C File Offset: 0x00040C4C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexPrefix.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexPrefix.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00042A70 File Offset: 0x00040C70
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x00042AB3 File Offset: 0x00040CB3
		public unsafe static RegexPrefix field_Private_Static_RegexPrefix_0
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(RegexPrefix.NativeFieldInfoPtr_field_Private_Static_RegexPrefix_0, intPtr);
				return new RegexPrefix(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RegexPrefix>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexPrefix.NativeFieldInfoPtr_field_Private_Static_RegexPrefix_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00042AD0 File Offset: 0x00040CD0
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x00042AF9 File Offset: 0x00040CF9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexPrefix.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexPrefix.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000A20 RID: 2592
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000A21 RID: 2593
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_RegexPrefix_0;

		// Token: 0x04000A22 RID: 2594
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000A23 RID: 2595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_0;

		// Token: 0x04000A24 RID: 2596
		private static readonly IntPtr NativeMethodInfoPtr_get_CaseInsensitive_Internal_get_Boolean_0;

		// Token: 0x04000A25 RID: 2597
		private static readonly IntPtr NativeMethodInfoPtr_get_Empty_Internal_Static_get_RegexPrefix_0;

		// Token: 0x04000A26 RID: 2598
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Internal_get_String_0;
	}
}
