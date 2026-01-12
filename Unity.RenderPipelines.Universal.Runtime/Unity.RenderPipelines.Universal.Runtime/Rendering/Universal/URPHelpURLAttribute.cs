using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000E4 RID: 228
	public class URPHelpURLAttribute : CoreRPHelpURLAttribute
	{
		// Token: 0x06000E31 RID: 3633 RVA: 0x00041E20 File Offset: 0x00040020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732987, XrefRangeEnd = 732990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe URPHelpURLAttribute(string pageName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<URPHelpURLAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(URPHelpURLAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00041E82 File Offset: 0x00040082
		// Note: this type is marked as 'beforefieldinit'.
		static URPHelpURLAttribute()
		{
			Il2CppClassPointerStore<URPHelpURLAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "URPHelpURLAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<URPHelpURLAttribute>.NativeClassPtr);
			URPHelpURLAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<URPHelpURLAttribute>.NativeClassPtr, 100664727);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00041EBB File Offset: 0x000400BB
		public URPHelpURLAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
