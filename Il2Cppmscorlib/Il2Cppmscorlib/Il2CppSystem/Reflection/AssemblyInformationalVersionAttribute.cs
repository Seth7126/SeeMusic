using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E0 RID: 1504
	public sealed class AssemblyInformationalVersionAttribute : Attribute
	{
		// Token: 0x06004617 RID: 17943 RVA: 0x001788B8 File Offset: 0x00176AB8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyInformationalVersionAttribute(string informationalVersion)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyInformationalVersionAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(informationalVersion);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyInformationalVersionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x0017891C File Offset: 0x00176B1C
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyInformationalVersionAttribute()
		{
			Il2CppClassPointerStore<AssemblyInformationalVersionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyInformationalVersionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyInformationalVersionAttribute>.NativeClassPtr);
			AssemblyInformationalVersionAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyInformationalVersionAttribute>.NativeClassPtr, "<InformationalVersion>k__BackingField");
			AssemblyInformationalVersionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyInformationalVersionAttribute>.NativeClassPtr, 100672521);
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyInformationalVersionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x0600461A RID: 17946 RVA: 0x00178974 File Offset: 0x00176B74
		// (set) Token: 0x0600461B RID: 17947 RVA: 0x0017899D File Offset: 0x00176B9D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyInformationalVersionAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyInformationalVersionAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A1B RID: 14875
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A1C RID: 14876
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
