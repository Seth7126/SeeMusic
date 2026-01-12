using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMicrosoft.Win32.SafeHandles
{
	// Token: 0x02000089 RID: 137
	public class SafeThreadPoolIOHandle : SafeHandle
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x0001E324 File Offset: 0x0001C524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192769, RefRangeEnd = 1192770, XrefRangeStart = 1192766, XrefRangeEnd = 1192769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeThreadPoolIOHandle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeThreadPoolIOHandle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeThreadPoolIOHandle.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001E370 File Offset: 0x0001C570
		public unsafe override bool IsInvalid
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192770, XrefRangeEnd = 1192773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeThreadPoolIOHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001E3CC File Offset: 0x0001C5CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192773, XrefRangeEnd = 1192774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeThreadPoolIOHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001E428 File Offset: 0x0001C628
		// Note: this type is marked as 'beforefieldinit'.
		static SafeThreadPoolIOHandle()
		{
			Il2CppClassPointerStore<SafeThreadPoolIOHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32.SafeHandles", "SafeThreadPoolIOHandle");
			SafeThreadPoolIOHandle.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeThreadPoolIOHandle>.NativeClassPtr, 100663921);
			SafeThreadPoolIOHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeThreadPoolIOHandle>.NativeClassPtr, 100663922);
			SafeThreadPoolIOHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeThreadPoolIOHandle>.NativeClassPtr, 100663923);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001E318 File Offset: 0x0001C518
		public SafeThreadPoolIOHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
	}
}
