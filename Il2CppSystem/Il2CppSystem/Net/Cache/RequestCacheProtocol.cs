using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000248 RID: 584
	public class RequestCacheProtocol : Object
	{
		// Token: 0x06002307 RID: 8967 RVA: 0x000ADDA8 File Offset: 0x000ABFA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 602341, RefRangeEnd = 602343, XrefRangeStart = 602334, XrefRangeEnd = 602341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RequestCacheProtocol(Object arg1, Object arg2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RequestCacheProtocol>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheProtocol.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000ADE22 File Offset: 0x000AC022
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCacheProtocol()
		{
			Il2CppClassPointerStore<RequestCacheProtocol>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCacheProtocol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCacheProtocol>.NativeClassPtr);
			RequestCacheProtocol.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheProtocol>.NativeClassPtr, 100667429);
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCacheProtocol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B46 RID: 6982
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0;
	}
}
