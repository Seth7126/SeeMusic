using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x0200006D RID: 109
	public sealed class RendererListResource : ValueType
	{
		// Token: 0x06000650 RID: 1616 RVA: 0x0001E1F0 File Offset: 0x0001C3F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927462, RefRangeEnd = 927463, XrefRangeStart = 927461, XrefRangeEnd = 927462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListResource([In] ref RendererListDesc desc)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListResource>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListResource.NativeMethodInfoPtr__ctor_Internal_Void_byref_RendererListDesc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001E258 File Offset: 0x0001C458
		// Note: this type is marked as 'beforefieldinit'.
		static RendererListResource()
		{
			Il2CppClassPointerStore<RendererListResource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RendererListResource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererListResource>.NativeClassPtr);
			RendererListResource.NativeFieldInfoPtr_desc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListResource>.NativeClassPtr, "desc");
			RendererListResource.NativeFieldInfoPtr_rendererList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListResource>.NativeClassPtr, "rendererList");
			RendererListResource.NativeMethodInfoPtr__ctor_Internal_Void_byref_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListResource>.NativeClassPtr, 100663900);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000415B File Offset: 0x0000235B
		public RendererListResource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001E2C4 File Offset: 0x0001C4C4
		public RendererListResource()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListResource>.NativeClassPtr))
		{
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0001E2D8 File Offset: 0x0001C4D8
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x0001E30A File Offset: 0x0001C50A
		public RendererListDesc desc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListResource.NativeFieldInfoPtr_desc);
				return new RendererListDesc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListResource.NativeFieldInfoPtr_desc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001E340 File Offset: 0x0001C540
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0001E368 File Offset: 0x0001C568
		public unsafe RendererList rendererList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListResource.NativeFieldInfoPtr_rendererList);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListResource.NativeFieldInfoPtr_rendererList)) = value;
			}
		}

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeFieldInfoPtr_desc;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeFieldInfoPtr_rendererList;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_byref_RendererListDesc_0;
	}
}
