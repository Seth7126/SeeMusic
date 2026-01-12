using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E5 RID: 1509
	public sealed class AssemblyProductAttribute : Attribute
	{
		// Token: 0x0600462D RID: 17965 RVA: 0x00178D64 File Offset: 0x00176F64
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyProductAttribute(string product)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyProductAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyProductAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x00178DC8 File Offset: 0x00176FC8
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyProductAttribute()
		{
			Il2CppClassPointerStore<AssemblyProductAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyProductAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyProductAttribute>.NativeClassPtr);
			AssemblyProductAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyProductAttribute>.NativeClassPtr, "<Product>k__BackingField");
			AssemblyProductAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyProductAttribute>.NativeClassPtr, 100672525);
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyProductAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06004630 RID: 17968 RVA: 0x00178E20 File Offset: 0x00177020
		// (set) Token: 0x06004631 RID: 17969 RVA: 0x00178E49 File Offset: 0x00177049
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyProductAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyProductAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A2A RID: 14890
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A2B RID: 14891
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
