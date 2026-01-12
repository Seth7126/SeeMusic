using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Versioning
{
	// Token: 0x020004AB RID: 1195
	public sealed class TargetFrameworkAttribute : Attribute
	{
		// Token: 0x06003A07 RID: 14855 RVA: 0x00140CB8 File Offset: 0x0013EEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326719, XrefRangeEnd = 1326728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TargetFrameworkAttribute(string frameworkName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(frameworkName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TargetFrameworkAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (set) Token: 0x06003A08 RID: 14856 RVA: 0x00140D1C File Offset: 0x0013EF1C
		public unsafe string FrameworkDisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TargetFrameworkAttribute.NativeMethodInfoPtr_set_FrameworkDisplayName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x00140D78 File Offset: 0x0013EF78
		// Note: this type is marked as 'beforefieldinit'.
		static TargetFrameworkAttribute()
		{
			Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Versioning", "TargetFrameworkAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr);
			TargetFrameworkAttribute.NativeFieldInfoPtr__frameworkName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr, "_frameworkName");
			TargetFrameworkAttribute.NativeFieldInfoPtr__frameworkDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr, "_frameworkDisplayName");
			TargetFrameworkAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr, 100671335);
			TargetFrameworkAttribute.NativeMethodInfoPtr_set_FrameworkDisplayName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TargetFrameworkAttribute>.NativeClassPtr, 100671336);
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public TargetFrameworkAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06003A0B RID: 14859 RVA: 0x00140DF8 File Offset: 0x0013EFF8
		// (set) Token: 0x06003A0C RID: 14860 RVA: 0x00140E21 File Offset: 0x0013F021
		public unsafe string _frameworkName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TargetFrameworkAttribute.NativeFieldInfoPtr__frameworkName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TargetFrameworkAttribute.NativeFieldInfoPtr__frameworkName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06003A0D RID: 14861 RVA: 0x00140E48 File Offset: 0x0013F048
		// (set) Token: 0x06003A0E RID: 14862 RVA: 0x00140E71 File Offset: 0x0013F071
		public unsafe string _frameworkDisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TargetFrameworkAttribute.NativeFieldInfoPtr__frameworkDisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TargetFrameworkAttribute.NativeFieldInfoPtr__frameworkDisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400317F RID: 12671
		private static readonly IntPtr NativeFieldInfoPtr__frameworkName;

		// Token: 0x04003180 RID: 12672
		private static readonly IntPtr NativeFieldInfoPtr__frameworkDisplayName;

		// Token: 0x04003181 RID: 12673
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04003182 RID: 12674
		private static readonly IntPtr NativeMethodInfoPtr_set_FrameworkDisplayName_Public_set_Void_String_0;
	}
}
