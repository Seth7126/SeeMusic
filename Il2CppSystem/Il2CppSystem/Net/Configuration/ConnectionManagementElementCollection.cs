using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x0200037B RID: 891
	[DefaultMember("Item")]
	public sealed class ConnectionManagementElementCollection : ConfigurationElementCollection
	{
		// Token: 0x060032E0 RID: 13024 RVA: 0x001029FC File Offset: 0x00100BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619813, XrefRangeEnd = 619816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConnectionManagementElementCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConnectionManagementElementCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConnectionManagementElementCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x00102A47 File Offset: 0x00100C47
		// Note: this type is marked as 'beforefieldinit'.
		static ConnectionManagementElementCollection()
		{
			Il2CppClassPointerStore<ConnectionManagementElementCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "ConnectionManagementElementCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConnectionManagementElementCollection>.NativeClassPtr);
			ConnectionManagementElementCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConnectionManagementElementCollection>.NativeClassPtr, 100669564);
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x001029CC File Offset: 0x00100BCC
		public ConnectionManagementElementCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400277E RID: 10110
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
