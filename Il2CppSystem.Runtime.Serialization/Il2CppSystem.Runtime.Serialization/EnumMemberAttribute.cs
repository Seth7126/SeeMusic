using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x02000004 RID: 4
	public sealed class EnumMemberAttribute : Attribute
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002490 File Offset: 0x00000690
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumMemberAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMemberAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000024DC File Offset: 0x000006DC
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002528 File Offset: 0x00000728
		public unsafe string Value
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMemberAttribute.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186007, XrefRangeEnd = 1186008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMemberAttribute.NativeMethodInfoPtr_set_Value_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002584 File Offset: 0x00000784
		// Note: this type is marked as 'beforefieldinit'.
		static EnumMemberAttribute()
		{
			Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Runtime.Serialization.dll", "System.Runtime.Serialization", "EnumMemberAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr);
			EnumMemberAttribute.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr, "value");
			EnumMemberAttribute.NativeFieldInfoPtr_isValueSetExplicitly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr, "isValueSetExplicitly");
			EnumMemberAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr, 100663302);
			EnumMemberAttribute.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr, 100663303);
			EnumMemberAttribute.NativeMethodInfoPtr_set_Value_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMemberAttribute>.NativeClassPtr, 100663304);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000020F8 File Offset: 0x000002F8
		public EnumMemberAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002618 File Offset: 0x00000818
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002641 File Offset: 0x00000841
		public unsafe string value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMemberAttribute.NativeFieldInfoPtr_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMemberAttribute.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002668 File Offset: 0x00000868
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002690 File Offset: 0x00000890
		public unsafe bool isValueSetExplicitly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMemberAttribute.NativeFieldInfoPtr_isValueSetExplicitly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMemberAttribute.NativeFieldInfoPtr_isValueSetExplicitly)) = value;
			}
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_isValueSetExplicitly;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_String_0;
	}
}
