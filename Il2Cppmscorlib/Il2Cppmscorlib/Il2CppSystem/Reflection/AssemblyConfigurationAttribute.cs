using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005D9 RID: 1497
	public sealed class AssemblyConfigurationAttribute : Attribute
	{
		// Token: 0x060045F8 RID: 17912 RVA: 0x00178218 File Offset: 0x00176418
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyConfigurationAttribute(string configuration)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyConfigurationAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(configuration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyConfigurationAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060045F9 RID: 17913 RVA: 0x0017827C File Offset: 0x0017647C
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyConfigurationAttribute()
		{
			Il2CppClassPointerStore<AssemblyConfigurationAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyConfigurationAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyConfigurationAttribute>.NativeClassPtr);
			AssemblyConfigurationAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyConfigurationAttribute>.NativeClassPtr, "<Configuration>k__BackingField");
			AssemblyConfigurationAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyConfigurationAttribute>.NativeClassPtr, 100672514);
		}

		// Token: 0x060045FA RID: 17914 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyConfigurationAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x060045FB RID: 17915 RVA: 0x001782D4 File Offset: 0x001764D4
		// (set) Token: 0x060045FC RID: 17916 RVA: 0x001782FD File Offset: 0x001764FD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyConfigurationAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyConfigurationAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A0B RID: 14859
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A0C RID: 14860
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
