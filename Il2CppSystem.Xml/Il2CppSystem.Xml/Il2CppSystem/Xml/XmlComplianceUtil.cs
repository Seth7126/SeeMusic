using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000C5 RID: 197
	public static class XmlComplianceUtil : Object
	{
		// Token: 0x06001281 RID: 4737 RVA: 0x00068A18 File Offset: 0x00066C18
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 510538, RefRangeEnd = 510555, XrefRangeStart = 510510, XrefRangeEnd = 510538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NonCDataNormalize(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlComplianceUtil.NativeMethodInfoPtr_NonCDataNormalize_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00068A6C File Offset: 0x00066C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510555, XrefRangeEnd = 510566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CDataNormalize(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlComplianceUtil.NativeMethodInfoPtr_CDataNormalize_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00068AC0 File Offset: 0x00066CC0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlComplianceUtil()
		{
			Il2CppClassPointerStore<XmlComplianceUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlComplianceUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlComplianceUtil>.NativeClassPtr);
			XmlComplianceUtil.NativeMethodInfoPtr_NonCDataNormalize_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlComplianceUtil>.NativeClassPtr, 100665998);
			XmlComplianceUtil.NativeMethodInfoPtr_CDataNormalize_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlComplianceUtil>.NativeClassPtr, 100665999);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlComplianceUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FDD RID: 4061
		private static readonly IntPtr NativeMethodInfoPtr_NonCDataNormalize_Public_Static_String_String_0;

		// Token: 0x04000FDE RID: 4062
		private static readonly IntPtr NativeMethodInfoPtr_CDataNormalize_Public_Static_String_String_0;
	}
}
