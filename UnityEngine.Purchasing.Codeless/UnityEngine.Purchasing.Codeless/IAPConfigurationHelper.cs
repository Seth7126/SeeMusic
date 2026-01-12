using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000016 RID: 22
	public static class IAPConfigurationHelper : Object
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00005AF8 File Offset: 0x00003CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177553, RefRangeEnd = 1177554, XrefRangeStart = 1177476, XrefRangeEnd = 1177553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateConfigurationBuilder(ref ConfigurationBuilder builder, ProductCatalog catalog)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(catalog);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IAPConfigurationHelper.NativeMethodInfoPtr_PopulateConfigurationBuilder_Public_Static_Void_byref_ConfigurationBuilder_ProductCatalog_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			builder = ((intPtr4 == 0) ? null : new ConfigurationBuilder(intPtr4));
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005B7A File Offset: 0x00003D7A
		// Note: this type is marked as 'beforefieldinit'.
		static IAPConfigurationHelper()
		{
			Il2CppClassPointerStore<IAPConfigurationHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Codeless.dll", "UnityEngine.Purchasing", "IAPConfigurationHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPConfigurationHelper>.NativeClassPtr);
			IAPConfigurationHelper.NativeMethodInfoPtr_PopulateConfigurationBuilder_Public_Static_Void_byref_ConfigurationBuilder_ProductCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPConfigurationHelper>.NativeClassPtr, 100663388);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00003F34 File Offset: 0x00002134
		public IAPConfigurationHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_PopulateConfigurationBuilder_Public_Static_Void_byref_ConfigurationBuilder_ProductCatalog_0;
	}
}
