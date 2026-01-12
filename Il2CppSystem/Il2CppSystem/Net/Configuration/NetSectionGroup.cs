using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000381 RID: 897
	public sealed class NetSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x060032F8 RID: 13048 RVA: 0x00102FE8 File Offset: 0x001011E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619849, XrefRangeEnd = 619852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NetSectionGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NetSectionGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetSectionGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x00103033 File Offset: 0x00101233
		// Note: this type is marked as 'beforefieldinit'.
		static NetSectionGroup()
		{
			Il2CppClassPointerStore<NetSectionGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "NetSectionGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetSectionGroup>.NativeClassPtr);
			NetSectionGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetSectionGroup>.NativeClassPtr, 100669576);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x0010306C File Offset: 0x0010126C
		public NetSectionGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400278A RID: 10122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
