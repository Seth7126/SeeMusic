using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E2 RID: 1506
	public sealed class AssemblyKeyNameAttribute : Attribute
	{
		// Token: 0x06004621 RID: 17953 RVA: 0x00178AD0 File Offset: 0x00176CD0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyKeyNameAttribute(string keyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyKeyNameAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyKeyNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x00178B34 File Offset: 0x00176D34
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyKeyNameAttribute()
		{
			Il2CppClassPointerStore<AssemblyKeyNameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyKeyNameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyKeyNameAttribute>.NativeClassPtr);
			AssemblyKeyNameAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyKeyNameAttribute>.NativeClassPtr, "<KeyName>k__BackingField");
			AssemblyKeyNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyKeyNameAttribute>.NativeClassPtr, 100672523);
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyKeyNameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06004624 RID: 17956 RVA: 0x00178B8C File Offset: 0x00176D8C
		// (set) Token: 0x06004625 RID: 17957 RVA: 0x00178BB5 File Offset: 0x00176DB5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyKeyNameAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyKeyNameAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A1F RID: 14879
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A20 RID: 14880
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
