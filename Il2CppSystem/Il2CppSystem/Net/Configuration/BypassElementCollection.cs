using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000379 RID: 889
	[DefaultMember("Item")]
	public sealed class BypassElementCollection : ConfigurationElementCollection
	{
		// Token: 0x060032DB RID: 13019 RVA: 0x00102948 File Offset: 0x00100B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619810, XrefRangeEnd = 619813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BypassElementCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BypassElementCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BypassElementCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x00102993 File Offset: 0x00100B93
		// Note: this type is marked as 'beforefieldinit'.
		static BypassElementCollection()
		{
			Il2CppClassPointerStore<BypassElementCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "BypassElementCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BypassElementCollection>.NativeClassPtr);
			BypassElementCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BypassElementCollection>.NativeClassPtr, 100669563);
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x001029CC File Offset: 0x00100BCC
		public BypassElementCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400277D RID: 10109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
