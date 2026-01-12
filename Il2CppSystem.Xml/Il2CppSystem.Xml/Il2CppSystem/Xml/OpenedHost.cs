using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000CC RID: 204
	public class OpenedHost : Object
	{
		// Token: 0x06001322 RID: 4898 RVA: 0x0006C8A4 File Offset: 0x0006AAA4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OpenedHost()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OpenedHost>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenedHost.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0006C8F0 File Offset: 0x0006AAF0
		// Note: this type is marked as 'beforefieldinit'.
		static OpenedHost()
		{
			Il2CppClassPointerStore<OpenedHost>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "OpenedHost");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OpenedHost>.NativeClassPtr);
			OpenedHost.NativeFieldInfoPtr_nonCachedConnectionsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenedHost>.NativeClassPtr, "nonCachedConnectionsCount");
			OpenedHost.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenedHost>.NativeClassPtr, 100666113);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000021EC File Offset: 0x000003EC
		public OpenedHost(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x0006C948 File Offset: 0x0006AB48
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x0006C970 File Offset: 0x0006AB70
		public unsafe int nonCachedConnectionsCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenedHost.NativeFieldInfoPtr_nonCachedConnectionsCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenedHost.NativeFieldInfoPtr_nonCachedConnectionsCount)) = value;
			}
		}

		// Token: 0x04001069 RID: 4201
		private static readonly IntPtr NativeFieldInfoPtr_nonCachedConnectionsCount;

		// Token: 0x0400106A RID: 4202
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
