using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000384 RID: 900
	public sealed class ServicePointManagerElement : ConfigurationElement
	{
		// Token: 0x06003303 RID: 13059 RVA: 0x00103270 File Offset: 0x00101470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619864, XrefRangeEnd = 619867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicePointManagerElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointManagerElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManagerElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06003304 RID: 13060 RVA: 0x001032BC File Offset: 0x001014BC
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619867, XrefRangeEnd = 619870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManagerElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x00103314 File Offset: 0x00101514
		// Note: this type is marked as 'beforefieldinit'.
		static ServicePointManagerElement()
		{
			Il2CppClassPointerStore<ServicePointManagerElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "ServicePointManagerElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointManagerElement>.NativeClassPtr);
			ServicePointManagerElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManagerElement>.NativeClassPtr, 100669581);
			ServicePointManagerElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManagerElement>.NativeClassPtr, 100669582);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x0010293D File Offset: 0x00100B3D
		public ServicePointManagerElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400278F RID: 10127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002790 RID: 10128
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
