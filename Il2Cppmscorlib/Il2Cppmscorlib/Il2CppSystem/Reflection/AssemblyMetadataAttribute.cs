using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E3 RID: 1507
	public sealed class AssemblyMetadataAttribute : Attribute
	{
		// Token: 0x06004626 RID: 17958 RVA: 0x00178BDC File Offset: 0x00176DDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577527, XrefRangeEnd = 577530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyMetadataAttribute(string key, string value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyMetadataAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyMetadataAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x00178C58 File Offset: 0x00176E58
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyMetadataAttribute()
		{
			Il2CppClassPointerStore<AssemblyMetadataAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyMetadataAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyMetadataAttribute>.NativeClassPtr);
			AssemblyMetadataAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyMetadataAttribute>.NativeClassPtr, "<Key>k__BackingField");
			AssemblyMetadataAttribute.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyMetadataAttribute>.NativeClassPtr, "<Value>k__BackingField");
			AssemblyMetadataAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyMetadataAttribute>.NativeClassPtr, 100672524);
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyMetadataAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06004629 RID: 17961 RVA: 0x00178CC4 File Offset: 0x00176EC4
		// (set) Token: 0x0600462A RID: 17962 RVA: 0x00178CED File Offset: 0x00176EED
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyMetadataAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyMetadataAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x0600462B RID: 17963 RVA: 0x00178D14 File Offset: 0x00176F14
		// (set) Token: 0x0600462C RID: 17964 RVA: 0x00178D3D File Offset: 0x00176F3D
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyMetadataAttribute.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyMetadataAttribute.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A21 RID: 14881
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A22 RID: 14882
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04003A23 RID: 14883
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
	}
}
