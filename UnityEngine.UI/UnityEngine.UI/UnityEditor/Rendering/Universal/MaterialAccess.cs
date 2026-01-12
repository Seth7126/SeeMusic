using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace UnityEditor.Rendering.Universal
{
	// Token: 0x020000D5 RID: 213
	public static class MaterialAccess : global::Il2CppSystem.Object
	{
		// Token: 0x06000DA8 RID: 3496 RVA: 0x0004590C File Offset: 0x00043B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadMaterialRawRenderQueue(Material mat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialAccess.NativeMethodInfoPtr_ReadMaterialRawRenderQueue_Internal_Static_Int32_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00045964 File Offset: 0x00043B64
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialAccess()
		{
			Il2CppClassPointerStore<MaterialAccess>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEditor.Rendering.Universal", "MaterialAccess");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialAccess>.NativeClassPtr);
			MaterialAccess.NativeMethodInfoPtr_ReadMaterialRawRenderQueue_Internal_Static_Int32_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialAccess>.NativeClassPtr, 100665177);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x000025B8 File Offset: 0x000007B8
		public MaterialAccess(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeMethodInfoPtr_ReadMaterialRawRenderQueue_Internal_Static_Int32_Material_0;
	}
}
