using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.Win32.SafeHandles
{
	// Token: 0x02000086 RID: 134
	public sealed class SafeLibraryHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06000534 RID: 1332 RVA: 0x0001DD94 File Offset: 0x0001BF94
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1192702, RefRangeEnd = 1192707, XrefRangeStart = 1192699, XrefRangeEnd = 1192702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeLibraryHandle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeLibraryHandle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeLibraryHandle.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001DDE0 File Offset: 0x0001BFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192707, XrefRangeEnd = 1192708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeLibraryHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001DE30 File Offset: 0x0001C030
		// Note: this type is marked as 'beforefieldinit'.
		static SafeLibraryHandle()
		{
			Il2CppClassPointerStore<SafeLibraryHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32.SafeHandles", "SafeLibraryHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeLibraryHandle>.NativeClassPtr);
			SafeLibraryHandle.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeLibraryHandle>.NativeClassPtr, 100663908);
			SafeLibraryHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeLibraryHandle>.NativeClassPtr, 100663909);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001DE88 File Offset: 0x0001C088
		public SafeLibraryHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
	}
}
