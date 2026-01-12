using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B8 RID: 184
	public static class ValidationUtils : Object
	{
		// Token: 0x06000826 RID: 2086 RVA: 0x0002D9DC File Offset: 0x0002BBDC
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 887609, RefRangeEnd = 887679, XrefRangeStart = 887609, XrefRangeEnd = 887609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ArgumentNotNull(Object value, string parameterName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parameterName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationUtils.NativeMethodInfoPtr_ArgumentNotNull_Public_Static_Void_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0002DA3E File Offset: 0x0002BC3E
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationUtils()
		{
			Il2CppClassPointerStore<ValidationUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ValidationUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidationUtils>.NativeClassPtr);
			ValidationUtils.NativeMethodInfoPtr_ArgumentNotNull_Public_Static_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationUtils>.NativeClassPtr, 100664333);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ValidationUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_ArgumentNotNull_Public_Static_Void_Object_String_0;
	}
}
