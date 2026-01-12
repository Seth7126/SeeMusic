using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.XR;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000182 RID: 386
	public sealed class XRView : ValueType
	{
		// Token: 0x0600173F RID: 5951 RVA: 0x00064D7C File Offset: 0x00062F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739308, XrefRangeEnd = 739309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRView(Matrix4x4 proj, Matrix4x4 view, Rect vp, int dstSlice)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRView>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref proj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vp;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRView.NativeMethodInfoPtr__ctor_Internal_Void_Matrix4x4_Matrix4x4_Rect_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x00064E18 File Offset: 0x00063018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739338, RefRangeEnd = 739339, XrefRangeStart = 739309, XrefRangeEnd = 739338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRView(XRDisplaySubsystem.XRRenderPass renderPass, XRDisplaySubsystem.XRRenderParameter renderParameter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRView>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderPass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderParameter));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRView.NativeMethodInfoPtr__ctor_Internal_Void_XRRenderPass_XRRenderParameter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x00064E98 File Offset: 0x00063098
		// Note: this type is marked as 'beforefieldinit'.
		static XRView()
		{
			Il2CppClassPointerStore<XRView>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRView>.NativeClassPtr);
			XRView.NativeFieldInfoPtr_projMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRView>.NativeClassPtr, "projMatrix");
			XRView.NativeFieldInfoPtr_viewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRView>.NativeClassPtr, "viewMatrix");
			XRView.NativeFieldInfoPtr_viewport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRView>.NativeClassPtr, "viewport");
			XRView.NativeFieldInfoPtr_occlusionMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRView>.NativeClassPtr, "occlusionMesh");
			XRView.NativeFieldInfoPtr_textureArraySlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRView>.NativeClassPtr, "textureArraySlice");
			XRView.NativeMethodInfoPtr__ctor_Internal_Void_Matrix4x4_Matrix4x4_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRView>.NativeClassPtr, 100665311);
			XRView.NativeMethodInfoPtr__ctor_Internal_Void_XRRenderPass_XRRenderParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRView>.NativeClassPtr, 100665312);
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0001105C File Offset: 0x0000F25C
		public XRView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x00064F54 File Offset: 0x00063154
		public XRView()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRView>.NativeClassPtr))
		{
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00064F68 File Offset: 0x00063168
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x00064F90 File Offset: 0x00063190
		public unsafe Matrix4x4 projMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_projMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_projMatrix)) = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00064FB4 File Offset: 0x000631B4
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x00064FDC File Offset: 0x000631DC
		public unsafe Matrix4x4 viewMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_viewMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_viewMatrix)) = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x00065000 File Offset: 0x00063200
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x00065028 File Offset: 0x00063228
		public unsafe Rect viewport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_viewport);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_viewport)) = value;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x0006504C File Offset: 0x0006324C
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x00065080 File Offset: 0x00063280
		public unsafe Mesh occlusionMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_occlusionMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_occlusionMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x000650A8 File Offset: 0x000632A8
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x000650D0 File Offset: 0x000632D0
		public unsafe int textureArraySlice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_textureArraySlice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRView.NativeFieldInfoPtr_textureArraySlice)) = value;
			}
		}

		// Token: 0x0400109A RID: 4250
		private static readonly IntPtr NativeFieldInfoPtr_projMatrix;

		// Token: 0x0400109B RID: 4251
		private static readonly IntPtr NativeFieldInfoPtr_viewMatrix;

		// Token: 0x0400109C RID: 4252
		private static readonly IntPtr NativeFieldInfoPtr_viewport;

		// Token: 0x0400109D RID: 4253
		private static readonly IntPtr NativeFieldInfoPtr_occlusionMesh;

		// Token: 0x0400109E RID: 4254
		private static readonly IntPtr NativeFieldInfoPtr_textureArraySlice;

		// Token: 0x0400109F RID: 4255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Matrix4x4_Matrix4x4_Rect_Int32_0;

		// Token: 0x040010A0 RID: 4256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XRRenderPass_XRRenderParameter_0;
	}
}
