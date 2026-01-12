using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000E5 RID: 229
	public class Documentation : DocumentationInfo
	{
		// Token: 0x06000E34 RID: 3636 RVA: 0x00041EC4 File Offset: 0x000400C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732990, XrefRangeEnd = 732993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPageLink(string pageName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Documentation.NativeMethodInfoPtr_GetPageLink_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00041F18 File Offset: 0x00040118
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Documentation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Documentation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Documentation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00041F64 File Offset: 0x00040164
		// Note: this type is marked as 'beforefieldinit'.
		static Documentation()
		{
			Il2CppClassPointerStore<Documentation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Documentation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Documentation>.NativeClassPtr);
			Documentation.NativeFieldInfoPtr_packageName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Documentation>.NativeClassPtr, "packageName");
			Documentation.NativeMethodInfoPtr_GetPageLink_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Documentation>.NativeClassPtr, 100664728);
			Documentation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Documentation>.NativeClassPtr, 100664729);
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00041FD0 File Offset: 0x000401D0
		public Documentation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x00041FDC File Offset: 0x000401DC
		// (set) Token: 0x06000E39 RID: 3641 RVA: 0x00041FFC File Offset: 0x000401FC
		public unsafe static string packageName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Documentation.NativeFieldInfoPtr_packageName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Documentation.NativeFieldInfoPtr_packageName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeFieldInfoPtr_packageName;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeMethodInfoPtr_GetPageLink_Public_Static_String_String_0;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
