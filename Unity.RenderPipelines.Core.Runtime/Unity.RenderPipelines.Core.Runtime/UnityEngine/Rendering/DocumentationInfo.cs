using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000FB RID: 251
	public class DocumentationInfo : Object
	{
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0003867C File Offset: 0x0003687C
		public unsafe static string version
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931263, XrefRangeEnd = 931265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DocumentationInfo.NativeMethodInfoPtr_get_version_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x000386B8 File Offset: 0x000368B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931270, RefRangeEnd = 931271, XrefRangeStart = 931265, XrefRangeEnd = 931270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPageLink(string packageName, string pageName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pageName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DocumentationInfo.NativeMethodInfoPtr_GetPageLink_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00038724 File Offset: 0x00036924
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DocumentationInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DocumentationInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00038770 File Offset: 0x00036970
		// Note: this type is marked as 'beforefieldinit'.
		static DocumentationInfo()
		{
			Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DocumentationInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr);
			DocumentationInfo.NativeFieldInfoPtr_fallbackVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr, "fallbackVersion");
			DocumentationInfo.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr, "url");
			DocumentationInfo.NativeMethodInfoPtr_get_version_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr, 100664512);
			DocumentationInfo.NativeMethodInfoPtr_GetPageLink_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr, 100664513);
			DocumentationInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DocumentationInfo>.NativeClassPtr, 100664514);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DocumentationInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00038804 File Offset: 0x00036A04
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00038824 File Offset: 0x00036A24
		public unsafe static string fallbackVersion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DocumentationInfo.NativeFieldInfoPtr_fallbackVersion, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DocumentationInfo.NativeFieldInfoPtr_fallbackVersion, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0003883C File Offset: 0x00036A3C
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x0003885C File Offset: 0x00036A5C
		public unsafe static string url
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DocumentationInfo.NativeFieldInfoPtr_url, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DocumentationInfo.NativeFieldInfoPtr_url, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeFieldInfoPtr_fallbackVersion;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Public_Static_get_String_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_GetPageLink_Public_Static_String_String_String_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
