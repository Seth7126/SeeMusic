using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000383 RID: 899
	public sealed class PerformanceCountersElement : ConfigurationElement
	{
		// Token: 0x060032FF RID: 13055 RVA: 0x00103174 File Offset: 0x00101374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619858, XrefRangeEnd = 619861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCountersElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCountersElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCountersElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06003300 RID: 13056 RVA: 0x001031C0 File Offset: 0x001013C0
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619861, XrefRangeEnd = 619864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCountersElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x00103218 File Offset: 0x00101418
		// Note: this type is marked as 'beforefieldinit'.
		static PerformanceCountersElement()
		{
			Il2CppClassPointerStore<PerformanceCountersElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "PerformanceCountersElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerformanceCountersElement>.NativeClassPtr);
			PerformanceCountersElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCountersElement>.NativeClassPtr, 100669579);
			PerformanceCountersElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCountersElement>.NativeClassPtr, 100669580);
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x0010293D File Offset: 0x00100B3D
		public PerformanceCountersElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400278D RID: 10125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400278E RID: 10126
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
