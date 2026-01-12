using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005DC RID: 1500
	public sealed class AssemblyDefaultAliasAttribute : Attribute
	{
		// Token: 0x06004602 RID: 17922 RVA: 0x00178430 File Offset: 0x00176630
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyDefaultAliasAttribute(string defaultAlias)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyDefaultAliasAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(defaultAlias);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyDefaultAliasAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004603 RID: 17923 RVA: 0x00178494 File Offset: 0x00176694
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyDefaultAliasAttribute()
		{
			Il2CppClassPointerStore<AssemblyDefaultAliasAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyDefaultAliasAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyDefaultAliasAttribute>.NativeClassPtr);
			AssemblyDefaultAliasAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyDefaultAliasAttribute>.NativeClassPtr, "<DefaultAlias>k__BackingField");
			AssemblyDefaultAliasAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyDefaultAliasAttribute>.NativeClassPtr, 100672516);
		}

		// Token: 0x06004604 RID: 17924 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyDefaultAliasAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06004605 RID: 17925 RVA: 0x001784EC File Offset: 0x001766EC
		// (set) Token: 0x06004606 RID: 17926 RVA: 0x00178515 File Offset: 0x00176715
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyDefaultAliasAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyDefaultAliasAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A12 RID: 14866
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A13 RID: 14867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
