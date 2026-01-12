using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E1 RID: 1505
	public sealed class AssemblyKeyFileAttribute : Attribute
	{
		// Token: 0x0600461C RID: 17948 RVA: 0x001789C4 File Offset: 0x00176BC4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyKeyFileAttribute(string keyFile)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyKeyFileAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyKeyFileAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600461D RID: 17949 RVA: 0x00178A28 File Offset: 0x00176C28
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyKeyFileAttribute()
		{
			Il2CppClassPointerStore<AssemblyKeyFileAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyKeyFileAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyKeyFileAttribute>.NativeClassPtr);
			AssemblyKeyFileAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyKeyFileAttribute>.NativeClassPtr, "<KeyFile>k__BackingField");
			AssemblyKeyFileAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyKeyFileAttribute>.NativeClassPtr, 100672522);
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyKeyFileAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x0600461F RID: 17951 RVA: 0x00178A80 File Offset: 0x00176C80
		// (set) Token: 0x06004620 RID: 17952 RVA: 0x00178AA9 File Offset: 0x00176CA9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyKeyFileAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyKeyFileAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A1D RID: 14877
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A1E RID: 14878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
