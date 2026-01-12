using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x02000235 RID: 565
	public class IPGlobalProperties : Object
	{
		// Token: 0x06002288 RID: 8840 RVA: 0x000AC2C4 File Offset: 0x000AA4C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 602161, RefRangeEnd = 602164, XrefRangeStart = 602157, XrefRangeEnd = 602161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPGlobalProperties GetIPGlobalProperties()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPGlobalProperties.NativeMethodInfoPtr_GetIPGlobalProperties_Public_Static_IPGlobalProperties_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPGlobalProperties>(intPtr3) : null;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000AC30C File Offset: 0x000AA50C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 602161, RefRangeEnd = 602164, XrefRangeStart = 602161, XrefRangeEnd = 602164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPGlobalProperties InternalGetIPGlobalProperties()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPGlobalProperties.NativeMethodInfoPtr_InternalGetIPGlobalProperties_Internal_Static_IPGlobalProperties_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPGlobalProperties>(intPtr3) : null;
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x000AC354 File Offset: 0x000AA554
		public unsafe virtual string DomainName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPGlobalProperties.NativeMethodInfoPtr_get_DomainName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000AC3AC File Offset: 0x000AA5AC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPGlobalProperties()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPGlobalProperties.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x000AC3F8 File Offset: 0x000AA5F8
		// Note: this type is marked as 'beforefieldinit'.
		static IPGlobalProperties()
		{
			Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "IPGlobalProperties");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr);
			IPGlobalProperties.NativeMethodInfoPtr_GetIPGlobalProperties_Public_Static_IPGlobalProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr, 100667395);
			IPGlobalProperties.NativeMethodInfoPtr_InternalGetIPGlobalProperties_Internal_Static_IPGlobalProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr, 100667396);
			IPGlobalProperties.NativeMethodInfoPtr_get_DomainName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr, 100667397);
			IPGlobalProperties.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPGlobalProperties>.NativeClassPtr, 100667398);
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x0000257C File Offset: 0x0000077C
		public IPGlobalProperties(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001AF7 RID: 6903
		private static readonly IntPtr NativeMethodInfoPtr_GetIPGlobalProperties_Public_Static_IPGlobalProperties_0;

		// Token: 0x04001AF8 RID: 6904
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetIPGlobalProperties_Internal_Static_IPGlobalProperties_0;

		// Token: 0x04001AF9 RID: 6905
		private static readonly IntPtr NativeMethodInfoPtr_get_DomainName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04001AFA RID: 6906
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
