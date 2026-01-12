using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.Win32.SafeHandles
{
	// Token: 0x0200008B RID: 139
	public class SafeFindHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x0001E5A4 File Offset: 0x0001C7A4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1192702, RefRangeEnd = 1192707, XrefRangeStart = 1192702, XrefRangeEnd = 1192707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeFindHandle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeFindHandle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeFindHandle.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192778, XrefRangeEnd = 1192782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeFindHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001E64C File Offset: 0x0001C84C
		// Note: this type is marked as 'beforefieldinit'.
		static SafeFindHandle()
		{
			Il2CppClassPointerStore<SafeFindHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32.SafeHandles", "SafeFindHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeFindHandle>.NativeClassPtr);
			SafeFindHandle.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeFindHandle>.NativeClassPtr, 100663926);
			SafeFindHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeFindHandle>.NativeClassPtr, 100663927);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001DE88 File Offset: 0x0001C088
		public SafeFindHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
	}
}
