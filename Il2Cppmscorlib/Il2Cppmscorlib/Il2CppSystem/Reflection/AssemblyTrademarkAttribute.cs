using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E7 RID: 1511
	public sealed class AssemblyTrademarkAttribute : Attribute
	{
		// Token: 0x06004637 RID: 17975 RVA: 0x00178F7C File Offset: 0x0017717C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyTrademarkAttribute(string trademark)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyTrademarkAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(trademark);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyTrademarkAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x00178FE0 File Offset: 0x001771E0
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyTrademarkAttribute()
		{
			Il2CppClassPointerStore<AssemblyTrademarkAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyTrademarkAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyTrademarkAttribute>.NativeClassPtr);
			AssemblyTrademarkAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyTrademarkAttribute>.NativeClassPtr, "<Trademark>k__BackingField");
			AssemblyTrademarkAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyTrademarkAttribute>.NativeClassPtr, 100672527);
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyTrademarkAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x0600463A RID: 17978 RVA: 0x00179038 File Offset: 0x00177238
		// (set) Token: 0x0600463B RID: 17979 RVA: 0x00179061 File Offset: 0x00177261
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyTrademarkAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyTrademarkAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A2E RID: 14894
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A2F RID: 14895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
