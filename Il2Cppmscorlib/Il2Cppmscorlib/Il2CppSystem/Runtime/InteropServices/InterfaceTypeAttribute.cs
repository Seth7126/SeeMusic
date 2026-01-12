using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200052E RID: 1326
	public sealed class InterfaceTypeAttribute : Attribute
	{
		// Token: 0x06004179 RID: 16761 RVA: 0x00163938 File Offset: 0x00161B38
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InterfaceTypeAttribute(ComInterfaceType interfaceType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InterfaceTypeAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref interfaceType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterfaceTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_ComInterfaceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600417A RID: 16762 RVA: 0x00163998 File Offset: 0x00161B98
		// Note: this type is marked as 'beforefieldinit'.
		static InterfaceTypeAttribute()
		{
			Il2CppClassPointerStore<InterfaceTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "InterfaceTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InterfaceTypeAttribute>.NativeClassPtr);
			InterfaceTypeAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterfaceTypeAttribute>.NativeClassPtr, "_val");
			InterfaceTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_ComInterfaceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfaceTypeAttribute>.NativeClassPtr, 100672033);
		}

		// Token: 0x0600417B RID: 16763 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public InterfaceTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x0600417C RID: 16764 RVA: 0x001639F0 File Offset: 0x00161BF0
		// (set) Token: 0x0600417D RID: 16765 RVA: 0x00163A18 File Offset: 0x00161C18
		public unsafe ComInterfaceType _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterfaceTypeAttribute.NativeFieldInfoPtr__val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterfaceTypeAttribute.NativeFieldInfoPtr__val)) = value;
			}
		}

		// Token: 0x040036CC RID: 14028
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x040036CD RID: 14029
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ComInterfaceType_0;
	}
}
