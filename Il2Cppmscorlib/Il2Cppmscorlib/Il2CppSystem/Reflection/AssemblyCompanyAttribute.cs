using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005D8 RID: 1496
	public sealed class AssemblyCompanyAttribute : Attribute
	{
		// Token: 0x060045F3 RID: 17907 RVA: 0x0017810C File Offset: 0x0017630C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyCompanyAttribute(string company)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyCompanyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(company);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyCompanyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x00178170 File Offset: 0x00176370
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyCompanyAttribute()
		{
			Il2CppClassPointerStore<AssemblyCompanyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyCompanyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyCompanyAttribute>.NativeClassPtr);
			AssemblyCompanyAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyCompanyAttribute>.NativeClassPtr, "<Company>k__BackingField");
			AssemblyCompanyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyCompanyAttribute>.NativeClassPtr, 100672513);
		}

		// Token: 0x060045F5 RID: 17909 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyCompanyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x060045F6 RID: 17910 RVA: 0x001781C8 File Offset: 0x001763C8
		// (set) Token: 0x060045F7 RID: 17911 RVA: 0x001781F1 File Offset: 0x001763F1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyCompanyAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyCompanyAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A09 RID: 14857
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A0A RID: 14858
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
