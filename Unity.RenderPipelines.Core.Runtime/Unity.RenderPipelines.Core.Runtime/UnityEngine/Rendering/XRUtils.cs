using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200015F RID: 351
	public static class XRUtils : Object
	{
		// Token: 0x0600113E RID: 4414 RVA: 0x000549C8 File Offset: 0x00052BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937397, XrefRangeEnd = 937403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawOcclusionMesh(CommandBuffer cmd, Camera camera, bool stereoEnabled = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRUtils.NativeMethodInfoPtr_DrawOcclusionMesh_Public_Static_Void_CommandBuffer_Camera_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00054A3D File Offset: 0x00052C3D
		// Note: this type is marked as 'beforefieldinit'.
		static XRUtils()
		{
			Il2CppClassPointerStore<XRUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "XRUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRUtils>.NativeClassPtr);
			XRUtils.NativeMethodInfoPtr_DrawOcclusionMesh_Public_Static_Void_CommandBuffer_Camera_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRUtils>.NativeClassPtr, 100665151);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public XRUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CC6 RID: 3270
		private static readonly IntPtr NativeMethodInfoPtr_DrawOcclusionMesh_Public_Static_Void_CommandBuffer_Camera_Boolean_0;
	}
}
