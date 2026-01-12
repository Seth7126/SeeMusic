using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E6 RID: 1510
	public sealed class AssemblyTitleAttribute : Attribute
	{
		// Token: 0x06004632 RID: 17970 RVA: 0x00178E70 File Offset: 0x00177070
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyTitleAttribute(string title)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyTitleAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyTitleAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004633 RID: 17971 RVA: 0x00178ED4 File Offset: 0x001770D4
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyTitleAttribute()
		{
			Il2CppClassPointerStore<AssemblyTitleAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyTitleAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyTitleAttribute>.NativeClassPtr);
			AssemblyTitleAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyTitleAttribute>.NativeClassPtr, "<Title>k__BackingField");
			AssemblyTitleAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyTitleAttribute>.NativeClassPtr, 100672526);
		}

		// Token: 0x06004634 RID: 17972 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyTitleAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06004635 RID: 17973 RVA: 0x00178F2C File Offset: 0x0017712C
		// (set) Token: 0x06004636 RID: 17974 RVA: 0x00178F55 File Offset: 0x00177155
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyTitleAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyTitleAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A2C RID: 14892
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A2D RID: 14893
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
