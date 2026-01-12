using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000BA RID: 186
	public class CamelCaseNamingStrategy : NamingStrategy
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x0002DBA4 File Offset: 0x0002BDA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887709, RefRangeEnd = 887710, XrefRangeStart = 887708, XrefRangeEnd = 887709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processDictionaryKeys;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideSpecifiedNames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CamelCaseNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0002DC14 File Offset: 0x0002BE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887710, XrefRangeEnd = 887711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref processDictionaryKeys;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideSpecifiedNames;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref processExtensionDataNames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CamelCaseNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0002DC98 File Offset: 0x0002BE98
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CamelCaseNamingStrategy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CamelCaseNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002DCE4 File Offset: 0x0002BEE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887711, XrefRangeEnd = 887712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ResolvePropertyName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CamelCaseNamingStrategy.NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0002DD54 File Offset: 0x0002BF54
		// Note: this type is marked as 'beforefieldinit'.
		static CamelCaseNamingStrategy()
		{
			Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "CamelCaseNamingStrategy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr);
			CamelCaseNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr, 100664336);
			CamelCaseNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr, 100664337);
			CamelCaseNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr, 100664338);
			CamelCaseNamingStrategy.NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CamelCaseNamingStrategy>.NativeClassPtr, 100664339);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0002DDD4 File Offset: 0x0002BFD4
		public CamelCaseNamingStrategy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Boolean_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_String_String_0;
	}
}
