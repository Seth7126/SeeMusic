using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200017F RID: 383
	public sealed class XRLayout : ValueType
	{
		// Token: 0x06001723 RID: 5923 RVA: 0x000647AC File Offset: 0x000629AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739300, XrefRangeEnd = 739306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRPass CreatePass(XRPassCreateInfo passCreateInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(passCreateInfo));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRLayout.NativeMethodInfoPtr_CreatePass_Internal_XRPass_XRPassCreateInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XRPass>(intPtr3) : null;
			}
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00064824 File Offset: 0x00062A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739306, XrefRangeEnd = 739308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddViewToPass(XRViewCreateInfo viewCreateInfo, XRPass pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewCreateInfo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRLayout.NativeMethodInfoPtr_AddViewToPass_Internal_Void_XRViewCreateInfo_XRPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00064898 File Offset: 0x00062A98
		// Note: this type is marked as 'beforefieldinit'.
		static XRLayout()
		{
			Il2CppClassPointerStore<XRLayout>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRLayout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRLayout>.NativeClassPtr);
			XRLayout.NativeFieldInfoPtr_camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRLayout>.NativeClassPtr, "camera");
			XRLayout.NativeFieldInfoPtr_xrSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRLayout>.NativeClassPtr, "xrSystem");
			XRLayout.NativeMethodInfoPtr_CreatePass_Internal_XRPass_XRPassCreateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRLayout>.NativeClassPtr, 100665309);
			XRLayout.NativeMethodInfoPtr_AddViewToPass_Internal_Void_XRViewCreateInfo_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRLayout>.NativeClassPtr, 100665310);
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x0001105C File Offset: 0x0000F25C
		public XRLayout(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00064918 File Offset: 0x00062B18
		public XRLayout()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRLayout>.NativeClassPtr))
		{
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x0006492C File Offset: 0x00062B2C
		// (set) Token: 0x06001729 RID: 5929 RVA: 0x00064960 File Offset: 0x00062B60
		public unsafe Camera camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRLayout.NativeFieldInfoPtr_camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRLayout.NativeFieldInfoPtr_camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x0600172A RID: 5930 RVA: 0x00064988 File Offset: 0x00062B88
		// (set) Token: 0x0600172B RID: 5931 RVA: 0x000649BC File Offset: 0x00062BBC
		public unsafe XRSystem xrSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRLayout.NativeFieldInfoPtr_xrSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRLayout.NativeFieldInfoPtr_xrSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001087 RID: 4231
		private static readonly IntPtr NativeFieldInfoPtr_camera;

		// Token: 0x04001088 RID: 4232
		private static readonly IntPtr NativeFieldInfoPtr_xrSystem;

		// Token: 0x04001089 RID: 4233
		private static readonly IntPtr NativeMethodInfoPtr_CreatePass_Internal_XRPass_XRPassCreateInfo_0;

		// Token: 0x0400108A RID: 4234
		private static readonly IntPtr NativeMethodInfoPtr_AddViewToPass_Internal_Void_XRViewCreateInfo_XRPass_0;
	}
}
