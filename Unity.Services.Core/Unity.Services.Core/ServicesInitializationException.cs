using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core
{
	// Token: 0x02000004 RID: 4
	public class ServicesInitializationException : Exception
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000024EC File Offset: 0x000006EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185330, RefRangeEnd = 1185331, XrefRangeStart = 1185326, XrefRangeEnd = 1185330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicesInitializationException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicesInitializationException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002538 File Offset: 0x00000738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185331, XrefRangeEnd = 1185335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicesInitializationException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicesInitializationException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000259C File Offset: 0x0000079C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185339, RefRangeEnd = 1185340, XrefRangeStart = 1185335, XrefRangeEnd = 1185339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicesInitializationException(string message, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicesInitializationException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002618 File Offset: 0x00000818
		// Note: this type is marked as 'beforefieldinit'.
		static ServicesInitializationException()
		{
			Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.dll", "Unity.Services.Core", "ServicesInitializationException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr);
			ServicesInitializationException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr, 100663304);
			ServicesInitializationException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr, 100663305);
			ServicesInitializationException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicesInitializationException>.NativeClassPtr, 100663306);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002684 File Offset: 0x00000884
		public ServicesInitializationException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;
	}
}
