using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.XR;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000183 RID: 387
	public class XRPass : Object
	{
		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x000650F4 File Offset: 0x000632F4
		public unsafe bool enabled
		{
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 739356, RefRangeEnd = 739398, XrefRangeStart = 739355, XrefRangeEnd = 739356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_enabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00065144 File Offset: 0x00063344
		// (set) Token: 0x06001750 RID: 5968 RVA: 0x00065194 File Offset: 0x00063394
		public unsafe bool xrSdkEnabled
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_xrSdkEnabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_xrSdkEnabled_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x000651E8 File Offset: 0x000633E8
		// (set) Token: 0x06001752 RID: 5970 RVA: 0x00065238 File Offset: 0x00063438
		public unsafe bool copyDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_copyDepth_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_copyDepth_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x0006528C File Offset: 0x0006348C
		// (set) Token: 0x06001754 RID: 5972 RVA: 0x000652DC File Offset: 0x000634DC
		public unsafe int multipassId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_multipassId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_multipassId_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x00065330 File Offset: 0x00063530
		// (set) Token: 0x06001756 RID: 5974 RVA: 0x00065380 File Offset: 0x00063580
		public unsafe int cullingPassId
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_cullingPassId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_cullingPassId_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x000653D4 File Offset: 0x000635D4
		// (set) Token: 0x06001758 RID: 5976 RVA: 0x00065424 File Offset: 0x00063624
		public unsafe RenderTargetIdentifier renderTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_renderTarget_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_renderTarget_Private_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x00065478 File Offset: 0x00063678
		// (set) Token: 0x0600175A RID: 5978 RVA: 0x000654C8 File Offset: 0x000636C8
		public unsafe RenderTextureDescriptor renderTargetDesc
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_renderTargetDesc_Internal_get_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_renderTargetDesc_Private_set_Void_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x0006551C File Offset: 0x0006371C
		public unsafe bool renderTargetValid
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739398, XrefRangeEnd = 739403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_renderTargetValid_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x0006556C File Offset: 0x0006376C
		// (set) Token: 0x0600175D RID: 5981 RVA: 0x000655BC File Offset: 0x000637BC
		public unsafe bool renderTargetIsRenderTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_renderTargetIsRenderTexture_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_renderTargetIsRenderTexture_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x00065610 File Offset: 0x00063810
		// (set) Token: 0x0600175F RID: 5983 RVA: 0x00065660 File Offset: 0x00063860
		public unsafe bool isLateLatchEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_isLateLatchEnabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_isLateLatchEnabled_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001760 RID: 5984 RVA: 0x000656B4 File Offset: 0x000638B4
		// (set) Token: 0x06001761 RID: 5985 RVA: 0x00065704 File Offset: 0x00063904
		public unsafe bool canMarkLateLatch
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_canMarkLateLatch_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_canMarkLateLatch_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x00065758 File Offset: 0x00063958
		// (set) Token: 0x06001763 RID: 5987 RVA: 0x000657A8 File Offset: 0x000639A8
		public unsafe bool hasMarkedLateLatch
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_hasMarkedLateLatch_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_hasMarkedLateLatch_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x000657FC File Offset: 0x000639FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739403, XrefRangeEnd = 739406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Matrix4x4 GetProjMatrix(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_GetProjMatrix_Internal_Matrix4x4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x00065860 File Offset: 0x00063A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739406, XrefRangeEnd = 739409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_GetViewMatrix_Internal_Matrix4x4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x000658C4 File Offset: 0x00063AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739412, RefRangeEnd = 739413, XrefRangeStart = 739409, XrefRangeEnd = 739412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTextureArraySlice(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_GetTextureArraySlice_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x00065928 File Offset: 0x00063B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739413, XrefRangeEnd = 739416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetViewport(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_GetViewport_Internal_Rect_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001768 RID: 5992 RVA: 0x0006598C File Offset: 0x00063B8C
		// (set) Token: 0x06001769 RID: 5993 RVA: 0x000659DC File Offset: 0x00063BDC
		public unsafe ScriptableCullingParameters cullingParams
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739416, XrefRangeEnd = 739417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_cullingParams_Internal_get_ScriptableCullingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739417, XrefRangeEnd = 739418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_set_cullingParams_Private_set_Void_ScriptableCullingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x00065A30 File Offset: 0x00063C30
		public unsafe int viewCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 739419, RefRangeEnd = 739420, XrefRangeStart = 739418, XrefRangeEnd = 739419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_viewCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x00065A80 File Offset: 0x00063C80
		public unsafe bool singlePassEnabled
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 739421, RefRangeEnd = 739428, XrefRangeStart = 739420, XrefRangeEnd = 739421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_singlePassEnabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x00065AD0 File Offset: 0x00063CD0
		public unsafe bool isOcclusionMeshSupported
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 739433, RefRangeEnd = 739436, XrefRangeStart = 739428, XrefRangeEnd = 739433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_isOcclusionMeshSupported_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x00065B20 File Offset: 0x00063D20
		public unsafe bool hasValidOcclusionMesh
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739436, XrefRangeEnd = 739439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_get_hasValidOcclusionMesh_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00065B70 File Offset: 0x00063D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739439, XrefRangeEnd = 739440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCustomMirrorView(XRPass.CustomMirrorView callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_SetCustomMirrorView_Internal_Void_CustomMirrorView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00065BCC File Offset: 0x00063DCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739471, RefRangeEnd = 739472, XrefRangeStart = 739440, XrefRangeEnd = 739471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XRPass Create(XRPassCreateInfo createInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(createInfo));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_Create_Internal_Static_XRPass_XRPassCreateInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XRPass>(intPtr3) : null;
			}
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00065C30 File Offset: 0x00063E30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739478, RefRangeEnd = 739479, XrefRangeStart = 739472, XrefRangeEnd = 739478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateView(int viewId, XRDisplaySubsystem.XRRenderPass xrSdkRenderPass, XRDisplaySubsystem.XRRenderParameter xrSdkRenderParameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xrSdkRenderPass;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(xrSdkRenderParameter));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_UpdateView_Internal_Void_Int32_XRRenderPass_XRRenderParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x00065CB4 File Offset: 0x00063EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739479, XrefRangeEnd = 739484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateView(int viewId, Matrix4x4 proj, Matrix4x4 view, Rect vp, int textureArraySlice = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proj;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vp;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureArraySlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_UpdateView_Internal_Void_Int32_Matrix4x4_Matrix4x4_Rect_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x00065D54 File Offset: 0x00063F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739484, XrefRangeEnd = 739485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCullingParams(int cullingPassId, ScriptableCullingParameters cullingParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingPassId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingParams;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_UpdateCullingParams_Internal_Void_Int32_ScriptableCullingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00065DBC File Offset: 0x00063FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739485, XrefRangeEnd = 739487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddView(Matrix4x4 proj, Matrix4x4 view, Rect vp, int textureArraySlice = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref proj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vp;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureArraySlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_AddView_Internal_Void_Matrix4x4_Matrix4x4_Rect_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00065E4C File Offset: 0x0006404C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 739504, RefRangeEnd = 739506, XrefRangeStart = 739487, XrefRangeEnd = 739504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XRPass Create(XRDisplaySubsystem.XRRenderPass xrRenderPass, int multipassId, ScriptableCullingParameters cullingParameters, Material occlusionMeshMaterial)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xrRenderPass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multipassId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingParameters;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(occlusionMeshMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_Create_Internal_Static_XRPass_XRRenderPass_Int32_ScriptableCullingParameters_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XRPass>(intPtr3) : null;
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00065EE4 File Offset: 0x000640E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 739516, RefRangeEnd = 739518, XrefRangeStart = 739506, XrefRangeEnd = 739516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddView(XRDisplaySubsystem.XRRenderPass xrSdkRenderPass, XRDisplaySubsystem.XRRenderParameter xrSdkRenderParameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xrSdkRenderPass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(xrSdkRenderParameter));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_AddView_Internal_Void_XRRenderPass_XRRenderParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x00065F58 File Offset: 0x00064158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739524, RefRangeEnd = 739525, XrefRangeStart = 739518, XrefRangeEnd = 739524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(XRPass xrPass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xrPass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_Release_Internal_Static_Void_XRPass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x00065FA4 File Offset: 0x000641A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 739539, RefRangeEnd = 739542, XrefRangeStart = 739525, XrefRangeEnd = 739539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddViewInternal(XRView xrView)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(xrView));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_AddViewInternal_Internal_Void_XRView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x00066004 File Offset: 0x00064204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739562, RefRangeEnd = 739563, XrefRangeStart = 739542, XrefRangeEnd = 739562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateOcclusionMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_UpdateOcclusionMesh_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00066048 File Offset: 0x00064248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739563, XrefRangeEnd = 739574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetOcclusionMeshCombinedHashCode(out int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &hashCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_TryGetOcclusionMeshCombinedHashCode_Private_Boolean_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x000660AC File Offset: 0x000642AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739606, RefRangeEnd = 739607, XrefRangeStart = 739574, XrefRangeEnd = 739606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateOcclusionMeshCombined()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_CreateOcclusionMeshCombined_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x000660F0 File Offset: 0x000642F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 739624, RefRangeEnd = 739628, XrefRangeStart = 739607, XrefRangeEnd = 739624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartSinglePass(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_StartSinglePass_Internal_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x0006614C File Offset: 0x0006434C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 739636, RefRangeEnd = 739641, XrefRangeStart = 739628, XrefRangeEnd = 739636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopSinglePass(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_StopSinglePass_Internal_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x000661A8 File Offset: 0x000643A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739651, RefRangeEnd = 739652, XrefRangeStart = 739641, XrefRangeEnd = 739651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndCamera(CommandBuffer cmd, CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_EndCamera_Internal_Void_CommandBuffer_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00066220 File Offset: 0x00064420
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739690, RefRangeEnd = 739691, XrefRangeStart = 739652, XrefRangeEnd = 739690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderOcclusionMesh(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_RenderOcclusionMesh_Internal_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x0006627C File Offset: 0x0006447C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739725, RefRangeEnd = 739726, XrefRangeStart = 739691, XrefRangeEnd = 739725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateGPUViewAndProjectionMatrices(CommandBuffer cmd, ref CameraData cameraData, bool isRenderToTexture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRenderToTexture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_UpdateGPUViewAndProjectionMatrices_Internal_Void_CommandBuffer_byref_CameraData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x00066304 File Offset: 0x00064504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739726, XrefRangeEnd = 739738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkLateLatchShaderProperties(CommandBuffer cmd, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_MarkLateLatchShaderProperties_Internal_Void_CommandBuffer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x00066378 File Offset: 0x00064578
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739742, RefRangeEnd = 739743, XrefRangeStart = 739738, XrefRangeEnd = 739742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnmarkLateLatchShaderProperties(CommandBuffer cmd, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr_UnmarkLateLatchShaderProperties_Internal_Void_CommandBuffer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x000663EC File Offset: 0x000645EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739743, XrefRangeEnd = 739762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRPass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRPass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x00066438 File Offset: 0x00064638
		// Note: this type is marked as 'beforefieldinit'.
		static XRPass()
		{
			Il2CppClassPointerStore<XRPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRPass>.NativeClassPtr);
			XRPass.NativeFieldInfoPtr_views = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "views");
			XRPass.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<xrSdkEnabled>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<copyDepth>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<multipassId>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<cullingPassId>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<renderTarget>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<renderTargetDesc>k__BackingField");
			XRPass.NativeFieldInfoPtr_invalidRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "invalidRT");
			XRPass.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<renderTargetIsRenderTexture>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<isLateLatchEnabled>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<canMarkLateLatch>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<hasMarkedLateLatch>k__BackingField");
			XRPass.NativeFieldInfoPtr_field_Private_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "<cullingParams>k__BackingField");
			XRPass.NativeFieldInfoPtr_occlusionMeshMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "occlusionMeshMaterial");
			XRPass.NativeFieldInfoPtr_occlusionMeshCombined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "occlusionMeshCombined");
			XRPass.NativeFieldInfoPtr_occlusionMeshCombinedHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "occlusionMeshCombinedHashCode");
			XRPass.NativeFieldInfoPtr_customMirrorView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "customMirrorView");
			XRPass.NativeFieldInfoPtr_k_XRCustomMirrorTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "k_XRCustomMirrorTag");
			XRPass.NativeFieldInfoPtr__XRCustomMirrorProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "_XRCustomMirrorProfilingSampler");
			XRPass.NativeFieldInfoPtr_k_XROcclusionTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "k_XROcclusionTag");
			XRPass.NativeFieldInfoPtr__XROcclusionProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "_XROcclusionProfilingSampler");
			XRPass.NativeFieldInfoPtr_stereoProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "stereoProjectionMatrix");
			XRPass.NativeFieldInfoPtr_stereoViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "stereoViewMatrix");
			XRPass.NativeFieldInfoPtr_stereoCameraProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "stereoCameraProjectionMatrix");
			XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "UNITY_STEREO_MATRIX_V");
			XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "UNITY_STEREO_MATRIX_IV");
			XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "UNITY_STEREO_MATRIX_VP");
			XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "UNITY_STEREO_MATRIX_IVP");
			XRPass.NativeMethodInfoPtr_get_enabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665313);
			XRPass.NativeMethodInfoPtr_get_xrSdkEnabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665314);
			XRPass.NativeMethodInfoPtr_set_xrSdkEnabled_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665315);
			XRPass.NativeMethodInfoPtr_get_copyDepth_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665316);
			XRPass.NativeMethodInfoPtr_set_copyDepth_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665317);
			XRPass.NativeMethodInfoPtr_get_multipassId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665318);
			XRPass.NativeMethodInfoPtr_set_multipassId_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665319);
			XRPass.NativeMethodInfoPtr_get_cullingPassId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665320);
			XRPass.NativeMethodInfoPtr_set_cullingPassId_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665321);
			XRPass.NativeMethodInfoPtr_get_renderTarget_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665322);
			XRPass.NativeMethodInfoPtr_set_renderTarget_Private_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665323);
			XRPass.NativeMethodInfoPtr_get_renderTargetDesc_Internal_get_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665324);
			XRPass.NativeMethodInfoPtr_set_renderTargetDesc_Private_set_Void_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665325);
			XRPass.NativeMethodInfoPtr_get_renderTargetValid_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665326);
			XRPass.NativeMethodInfoPtr_get_renderTargetIsRenderTexture_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665327);
			XRPass.NativeMethodInfoPtr_set_renderTargetIsRenderTexture_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665328);
			XRPass.NativeMethodInfoPtr_get_isLateLatchEnabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665329);
			XRPass.NativeMethodInfoPtr_set_isLateLatchEnabled_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665330);
			XRPass.NativeMethodInfoPtr_get_canMarkLateLatch_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665331);
			XRPass.NativeMethodInfoPtr_set_canMarkLateLatch_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665332);
			XRPass.NativeMethodInfoPtr_get_hasMarkedLateLatch_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665333);
			XRPass.NativeMethodInfoPtr_set_hasMarkedLateLatch_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665334);
			XRPass.NativeMethodInfoPtr_GetProjMatrix_Internal_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665335);
			XRPass.NativeMethodInfoPtr_GetViewMatrix_Internal_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665336);
			XRPass.NativeMethodInfoPtr_GetTextureArraySlice_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665337);
			XRPass.NativeMethodInfoPtr_GetViewport_Internal_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665338);
			XRPass.NativeMethodInfoPtr_get_cullingParams_Internal_get_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665339);
			XRPass.NativeMethodInfoPtr_set_cullingParams_Private_set_Void_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665340);
			XRPass.NativeMethodInfoPtr_get_viewCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665341);
			XRPass.NativeMethodInfoPtr_get_singlePassEnabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665342);
			XRPass.NativeMethodInfoPtr_get_isOcclusionMeshSupported_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665343);
			XRPass.NativeMethodInfoPtr_get_hasValidOcclusionMesh_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665344);
			XRPass.NativeMethodInfoPtr_SetCustomMirrorView_Internal_Void_CustomMirrorView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665345);
			XRPass.NativeMethodInfoPtr_Create_Internal_Static_XRPass_XRPassCreateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665346);
			XRPass.NativeMethodInfoPtr_UpdateView_Internal_Void_Int32_XRRenderPass_XRRenderParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665347);
			XRPass.NativeMethodInfoPtr_UpdateView_Internal_Void_Int32_Matrix4x4_Matrix4x4_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665348);
			XRPass.NativeMethodInfoPtr_UpdateCullingParams_Internal_Void_Int32_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665349);
			XRPass.NativeMethodInfoPtr_AddView_Internal_Void_Matrix4x4_Matrix4x4_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665350);
			XRPass.NativeMethodInfoPtr_Create_Internal_Static_XRPass_XRRenderPass_Int32_ScriptableCullingParameters_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665351);
			XRPass.NativeMethodInfoPtr_AddView_Internal_Void_XRRenderPass_XRRenderParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665352);
			XRPass.NativeMethodInfoPtr_Release_Internal_Static_Void_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665353);
			XRPass.NativeMethodInfoPtr_AddViewInternal_Internal_Void_XRView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665354);
			XRPass.NativeMethodInfoPtr_UpdateOcclusionMesh_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665355);
			XRPass.NativeMethodInfoPtr_TryGetOcclusionMeshCombinedHashCode_Private_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665356);
			XRPass.NativeMethodInfoPtr_CreateOcclusionMeshCombined_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665357);
			XRPass.NativeMethodInfoPtr_StartSinglePass_Internal_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665358);
			XRPass.NativeMethodInfoPtr_StopSinglePass_Internal_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665359);
			XRPass.NativeMethodInfoPtr_EndCamera_Internal_Void_CommandBuffer_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665360);
			XRPass.NativeMethodInfoPtr_RenderOcclusionMesh_Internal_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665361);
			XRPass.NativeMethodInfoPtr_UpdateGPUViewAndProjectionMatrices_Internal_Void_CommandBuffer_byref_CameraData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665362);
			XRPass.NativeMethodInfoPtr_MarkLateLatchShaderProperties_Internal_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665363);
			XRPass.NativeMethodInfoPtr_UnmarkLateLatchShaderProperties_Internal_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665364);
			XRPass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass>.NativeClassPtr, 100665365);
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public XRPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x00066ABC File Offset: 0x00064CBC
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x00066AF0 File Offset: 0x00064CF0
		public unsafe List<XRView> views
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_views);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XRView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_views), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x00066B18 File Offset: 0x00064D18
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x00066B40 File Offset: 0x00064D40
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x00066B64 File Offset: 0x00064D64
		// (set) Token: 0x0600178A RID: 6026 RVA: 0x00066B8C File Offset: 0x00064D8C
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x00066BB0 File Offset: 0x00064DB0
		// (set) Token: 0x0600178C RID: 6028 RVA: 0x00066BD8 File Offset: 0x00064DD8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x00066BFC File Offset: 0x00064DFC
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x00066C24 File Offset: 0x00064E24
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x00066C48 File Offset: 0x00064E48
		// (set) Token: 0x06001790 RID: 6032 RVA: 0x00066C70 File Offset: 0x00064E70
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0)) = value;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00066C94 File Offset: 0x00064E94
		// (set) Token: 0x06001792 RID: 6034 RVA: 0x00066CBC File Offset: 0x00064EBC
		public unsafe RenderTextureDescriptor field_Private_RenderTextureDescriptor_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0)) = value;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x00066CE0 File Offset: 0x00064EE0
		// (set) Token: 0x06001794 RID: 6036 RVA: 0x00066CFE File Offset: 0x00064EFE
		public unsafe static RenderTargetIdentifier invalidRT
		{
			get
			{
				RenderTargetIdentifier renderTargetIdentifier;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_invalidRT, (void*)(&renderTargetIdentifier));
				return renderTargetIdentifier;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_invalidRT, (void*)(&value));
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x00066D10 File Offset: 0x00064F10
		// (set) Token: 0x06001796 RID: 6038 RVA: 0x00066D38 File Offset: 0x00064F38
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x00066D5C File Offset: 0x00064F5C
		// (set) Token: 0x06001798 RID: 6040 RVA: 0x00066D84 File Offset: 0x00064F84
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x00066DA8 File Offset: 0x00064FA8
		// (set) Token: 0x0600179A RID: 6042 RVA: 0x00066DD0 File Offset: 0x00064FD0
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x00066DF4 File Offset: 0x00064FF4
		// (set) Token: 0x0600179C RID: 6044 RVA: 0x00066E1C File Offset: 0x0006501C
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00066E40 File Offset: 0x00065040
		// (set) Token: 0x0600179E RID: 6046 RVA: 0x00066E68 File Offset: 0x00065068
		public unsafe ScriptableCullingParameters field_Private_ScriptableCullingParameters_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_ScriptableCullingParameters_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_field_Private_ScriptableCullingParameters_0)) = value;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x00066E8C File Offset: 0x0006508C
		// (set) Token: 0x060017A0 RID: 6048 RVA: 0x00066EC0 File Offset: 0x000650C0
		public unsafe Material occlusionMeshMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_occlusionMeshMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_occlusionMeshMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x00066EE8 File Offset: 0x000650E8
		// (set) Token: 0x060017A2 RID: 6050 RVA: 0x00066F1C File Offset: 0x0006511C
		public unsafe Mesh occlusionMeshCombined
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_occlusionMeshCombined);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_occlusionMeshCombined), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x00066F44 File Offset: 0x00065144
		// (set) Token: 0x060017A4 RID: 6052 RVA: 0x00066F6C File Offset: 0x0006516C
		public unsafe int occlusionMeshCombinedHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_occlusionMeshCombinedHashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_occlusionMeshCombinedHashCode)) = value;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x060017A5 RID: 6053 RVA: 0x00066F90 File Offset: 0x00065190
		// (set) Token: 0x060017A6 RID: 6054 RVA: 0x00066FC4 File Offset: 0x000651C4
		public unsafe XRPass.CustomMirrorView customMirrorView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_customMirrorView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRPass.CustomMirrorView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_customMirrorView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x00066FEC File Offset: 0x000651EC
		// (set) Token: 0x060017A8 RID: 6056 RVA: 0x0006700C File Offset: 0x0006520C
		public unsafe static string k_XRCustomMirrorTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_k_XRCustomMirrorTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_k_XRCustomMirrorTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x060017A9 RID: 6057 RVA: 0x00067024 File Offset: 0x00065224
		// (set) Token: 0x060017AA RID: 6058 RVA: 0x0006704F File Offset: 0x0006524F
		public unsafe static ProfilingSampler _XRCustomMirrorProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr__XRCustomMirrorProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr__XRCustomMirrorProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x00067064 File Offset: 0x00065264
		// (set) Token: 0x060017AC RID: 6060 RVA: 0x00067084 File Offset: 0x00065284
		public unsafe static string k_XROcclusionTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_k_XROcclusionTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_k_XROcclusionTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x0006709C File Offset: 0x0006529C
		// (set) Token: 0x060017AE RID: 6062 RVA: 0x000670C7 File Offset: 0x000652C7
		public unsafe static ProfilingSampler _XROcclusionProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr__XROcclusionProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr__XROcclusionProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x000670DC File Offset: 0x000652DC
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x00067110 File Offset: 0x00065310
		public unsafe Il2CppStructArray<Matrix4x4> stereoProjectionMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_stereoProjectionMatrix);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_stereoProjectionMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00067138 File Offset: 0x00065338
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x0006716C File Offset: 0x0006536C
		public unsafe Il2CppStructArray<Matrix4x4> stereoViewMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_stereoViewMatrix);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_stereoViewMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x00067194 File Offset: 0x00065394
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x000671C8 File Offset: 0x000653C8
		public unsafe Il2CppStructArray<Matrix4x4> stereoCameraProjectionMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_stereoCameraProjectionMatrix);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPass.NativeFieldInfoPtr_stereoCameraProjectionMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x000671F0 File Offset: 0x000653F0
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x0006720E File Offset: 0x0006540E
		public unsafe static int UNITY_STEREO_MATRIX_V
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V, (void*)(&value));
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x00067220 File Offset: 0x00065420
		// (set) Token: 0x060017B8 RID: 6072 RVA: 0x0006723E File Offset: 0x0006543E
		public unsafe static int UNITY_STEREO_MATRIX_IV
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV, (void*)(&value));
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x00067250 File Offset: 0x00065450
		// (set) Token: 0x060017BA RID: 6074 RVA: 0x0006726E File Offset: 0x0006546E
		public unsafe static int UNITY_STEREO_MATRIX_VP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP, (void*)(&value));
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x00067280 File Offset: 0x00065480
		// (set) Token: 0x060017BC RID: 6076 RVA: 0x0006729E File Offset: 0x0006549E
		public unsafe static int UNITY_STEREO_MATRIX_IVP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRPass.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP, (void*)(&value));
			}
		}

		// Token: 0x040010A1 RID: 4257
		private static readonly IntPtr NativeFieldInfoPtr_views;

		// Token: 0x040010A2 RID: 4258
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040010A3 RID: 4259
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040010A4 RID: 4260
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040010A5 RID: 4261
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x040010A6 RID: 4262
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0;

		// Token: 0x040010A7 RID: 4263
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0;

		// Token: 0x040010A8 RID: 4264
		private static readonly IntPtr NativeFieldInfoPtr_invalidRT;

		// Token: 0x040010A9 RID: 4265
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x040010AA RID: 4266
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x040010AB RID: 4267
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x040010AC RID: 4268
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x040010AD RID: 4269
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ScriptableCullingParameters_0;

		// Token: 0x040010AE RID: 4270
		private static readonly IntPtr NativeFieldInfoPtr_occlusionMeshMaterial;

		// Token: 0x040010AF RID: 4271
		private static readonly IntPtr NativeFieldInfoPtr_occlusionMeshCombined;

		// Token: 0x040010B0 RID: 4272
		private static readonly IntPtr NativeFieldInfoPtr_occlusionMeshCombinedHashCode;

		// Token: 0x040010B1 RID: 4273
		private static readonly IntPtr NativeFieldInfoPtr_customMirrorView;

		// Token: 0x040010B2 RID: 4274
		private static readonly IntPtr NativeFieldInfoPtr_k_XRCustomMirrorTag;

		// Token: 0x040010B3 RID: 4275
		private static readonly IntPtr NativeFieldInfoPtr__XRCustomMirrorProfilingSampler;

		// Token: 0x040010B4 RID: 4276
		private static readonly IntPtr NativeFieldInfoPtr_k_XROcclusionTag;

		// Token: 0x040010B5 RID: 4277
		private static readonly IntPtr NativeFieldInfoPtr__XROcclusionProfilingSampler;

		// Token: 0x040010B6 RID: 4278
		private static readonly IntPtr NativeFieldInfoPtr_stereoProjectionMatrix;

		// Token: 0x040010B7 RID: 4279
		private static readonly IntPtr NativeFieldInfoPtr_stereoViewMatrix;

		// Token: 0x040010B8 RID: 4280
		private static readonly IntPtr NativeFieldInfoPtr_stereoCameraProjectionMatrix;

		// Token: 0x040010B9 RID: 4281
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V;

		// Token: 0x040010BA RID: 4282
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV;

		// Token: 0x040010BB RID: 4283
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP;

		// Token: 0x040010BC RID: 4284
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP;

		// Token: 0x040010BD RID: 4285
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Internal_get_Boolean_0;

		// Token: 0x040010BE RID: 4286
		private static readonly IntPtr NativeMethodInfoPtr_get_xrSdkEnabled_Internal_get_Boolean_0;

		// Token: 0x040010BF RID: 4287
		private static readonly IntPtr NativeMethodInfoPtr_set_xrSdkEnabled_Private_set_Void_Boolean_0;

		// Token: 0x040010C0 RID: 4288
		private static readonly IntPtr NativeMethodInfoPtr_get_copyDepth_Internal_get_Boolean_0;

		// Token: 0x040010C1 RID: 4289
		private static readonly IntPtr NativeMethodInfoPtr_set_copyDepth_Private_set_Void_Boolean_0;

		// Token: 0x040010C2 RID: 4290
		private static readonly IntPtr NativeMethodInfoPtr_get_multipassId_Internal_get_Int32_0;

		// Token: 0x040010C3 RID: 4291
		private static readonly IntPtr NativeMethodInfoPtr_set_multipassId_Private_set_Void_Int32_0;

		// Token: 0x040010C4 RID: 4292
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingPassId_Internal_get_Int32_0;

		// Token: 0x040010C5 RID: 4293
		private static readonly IntPtr NativeMethodInfoPtr_set_cullingPassId_Private_set_Void_Int32_0;

		// Token: 0x040010C6 RID: 4294
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTarget_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040010C7 RID: 4295
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTarget_Private_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040010C8 RID: 4296
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetDesc_Internal_get_RenderTextureDescriptor_0;

		// Token: 0x040010C9 RID: 4297
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTargetDesc_Private_set_Void_RenderTextureDescriptor_0;

		// Token: 0x040010CA RID: 4298
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetValid_Internal_get_Boolean_0;

		// Token: 0x040010CB RID: 4299
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetIsRenderTexture_Internal_get_Boolean_0;

		// Token: 0x040010CC RID: 4300
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTargetIsRenderTexture_Private_set_Void_Boolean_0;

		// Token: 0x040010CD RID: 4301
		private static readonly IntPtr NativeMethodInfoPtr_get_isLateLatchEnabled_Internal_get_Boolean_0;

		// Token: 0x040010CE RID: 4302
		private static readonly IntPtr NativeMethodInfoPtr_set_isLateLatchEnabled_Internal_set_Void_Boolean_0;

		// Token: 0x040010CF RID: 4303
		private static readonly IntPtr NativeMethodInfoPtr_get_canMarkLateLatch_Internal_get_Boolean_0;

		// Token: 0x040010D0 RID: 4304
		private static readonly IntPtr NativeMethodInfoPtr_set_canMarkLateLatch_Internal_set_Void_Boolean_0;

		// Token: 0x040010D1 RID: 4305
		private static readonly IntPtr NativeMethodInfoPtr_get_hasMarkedLateLatch_Internal_get_Boolean_0;

		// Token: 0x040010D2 RID: 4306
		private static readonly IntPtr NativeMethodInfoPtr_set_hasMarkedLateLatch_Internal_set_Void_Boolean_0;

		// Token: 0x040010D3 RID: 4307
		private static readonly IntPtr NativeMethodInfoPtr_GetProjMatrix_Internal_Matrix4x4_Int32_0;

		// Token: 0x040010D4 RID: 4308
		private static readonly IntPtr NativeMethodInfoPtr_GetViewMatrix_Internal_Matrix4x4_Int32_0;

		// Token: 0x040010D5 RID: 4309
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureArraySlice_Internal_Int32_Int32_0;

		// Token: 0x040010D6 RID: 4310
		private static readonly IntPtr NativeMethodInfoPtr_GetViewport_Internal_Rect_Int32_0;

		// Token: 0x040010D7 RID: 4311
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingParams_Internal_get_ScriptableCullingParameters_0;

		// Token: 0x040010D8 RID: 4312
		private static readonly IntPtr NativeMethodInfoPtr_set_cullingParams_Private_set_Void_ScriptableCullingParameters_0;

		// Token: 0x040010D9 RID: 4313
		private static readonly IntPtr NativeMethodInfoPtr_get_viewCount_Internal_get_Int32_0;

		// Token: 0x040010DA RID: 4314
		private static readonly IntPtr NativeMethodInfoPtr_get_singlePassEnabled_Internal_get_Boolean_0;

		// Token: 0x040010DB RID: 4315
		private static readonly IntPtr NativeMethodInfoPtr_get_isOcclusionMeshSupported_Internal_get_Boolean_0;

		// Token: 0x040010DC RID: 4316
		private static readonly IntPtr NativeMethodInfoPtr_get_hasValidOcclusionMesh_Internal_get_Boolean_0;

		// Token: 0x040010DD RID: 4317
		private static readonly IntPtr NativeMethodInfoPtr_SetCustomMirrorView_Internal_Void_CustomMirrorView_0;

		// Token: 0x040010DE RID: 4318
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_XRPass_XRPassCreateInfo_0;

		// Token: 0x040010DF RID: 4319
		private static readonly IntPtr NativeMethodInfoPtr_UpdateView_Internal_Void_Int32_XRRenderPass_XRRenderParameter_0;

		// Token: 0x040010E0 RID: 4320
		private static readonly IntPtr NativeMethodInfoPtr_UpdateView_Internal_Void_Int32_Matrix4x4_Matrix4x4_Rect_Int32_0;

		// Token: 0x040010E1 RID: 4321
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCullingParams_Internal_Void_Int32_ScriptableCullingParameters_0;

		// Token: 0x040010E2 RID: 4322
		private static readonly IntPtr NativeMethodInfoPtr_AddView_Internal_Void_Matrix4x4_Matrix4x4_Rect_Int32_0;

		// Token: 0x040010E3 RID: 4323
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_XRPass_XRRenderPass_Int32_ScriptableCullingParameters_Material_0;

		// Token: 0x040010E4 RID: 4324
		private static readonly IntPtr NativeMethodInfoPtr_AddView_Internal_Void_XRRenderPass_XRRenderParameter_0;

		// Token: 0x040010E5 RID: 4325
		private static readonly IntPtr NativeMethodInfoPtr_Release_Internal_Static_Void_XRPass_0;

		// Token: 0x040010E6 RID: 4326
		private static readonly IntPtr NativeMethodInfoPtr_AddViewInternal_Internal_Void_XRView_0;

		// Token: 0x040010E7 RID: 4327
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOcclusionMesh_Internal_Void_0;

		// Token: 0x040010E8 RID: 4328
		private static readonly IntPtr NativeMethodInfoPtr_TryGetOcclusionMeshCombinedHashCode_Private_Boolean_byref_Int32_0;

		// Token: 0x040010E9 RID: 4329
		private static readonly IntPtr NativeMethodInfoPtr_CreateOcclusionMeshCombined_Private_Void_0;

		// Token: 0x040010EA RID: 4330
		private static readonly IntPtr NativeMethodInfoPtr_StartSinglePass_Internal_Void_CommandBuffer_0;

		// Token: 0x040010EB RID: 4331
		private static readonly IntPtr NativeMethodInfoPtr_StopSinglePass_Internal_Void_CommandBuffer_0;

		// Token: 0x040010EC RID: 4332
		private static readonly IntPtr NativeMethodInfoPtr_EndCamera_Internal_Void_CommandBuffer_CameraData_0;

		// Token: 0x040010ED RID: 4333
		private static readonly IntPtr NativeMethodInfoPtr_RenderOcclusionMesh_Internal_Void_CommandBuffer_0;

		// Token: 0x040010EE RID: 4334
		private static readonly IntPtr NativeMethodInfoPtr_UpdateGPUViewAndProjectionMatrices_Internal_Void_CommandBuffer_byref_CameraData_Boolean_0;

		// Token: 0x040010EF RID: 4335
		private static readonly IntPtr NativeMethodInfoPtr_MarkLateLatchShaderProperties_Internal_Void_CommandBuffer_byref_CameraData_0;

		// Token: 0x040010F0 RID: 4336
		private static readonly IntPtr NativeMethodInfoPtr_UnmarkLateLatchShaderProperties_Internal_Void_CommandBuffer_byref_CameraData_0;

		// Token: 0x040010F1 RID: 4337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000184 RID: 388
		public sealed class CustomMirrorView : MulticastDelegate
		{
			// Token: 0x060017BD RID: 6077 RVA: 0x000672B0 File Offset: 0x000654B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739339, XrefRangeEnd = 739351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CustomMirrorView(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRPass.CustomMirrorView>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.CustomMirrorView.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060017BE RID: 6078 RVA: 0x00067328 File Offset: 0x00065528
			[CallerCount(0)]
			public unsafe void Invoke(XRPass pass, CommandBuffer cmd, RenderTexture rt, Rect viewport)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rt);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewport;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.CustomMirrorView.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XRPass_CommandBuffer_RenderTexture_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060017BF RID: 6079 RVA: 0x000673C4 File Offset: 0x000655C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739351, XrefRangeEnd = 739355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(XRPass pass, CommandBuffer cmd, RenderTexture rt, Rect viewport, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rt);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewport;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.CustomMirrorView.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_XRPass_CommandBuffer_RenderTexture_Rect_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060017C0 RID: 6080 RVA: 0x000674A4 File Offset: 0x000656A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRPass.CustomMirrorView.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060017C1 RID: 6081 RVA: 0x00067500 File Offset: 0x00065700
			// Note: this type is marked as 'beforefieldinit'.
			static CustomMirrorView()
			{
				Il2CppClassPointerStore<XRPass.CustomMirrorView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRPass>.NativeClassPtr, "CustomMirrorView");
				XRPass.CustomMirrorView.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass.CustomMirrorView>.NativeClassPtr, 100665367);
				XRPass.CustomMirrorView.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XRPass_CommandBuffer_RenderTexture_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass.CustomMirrorView>.NativeClassPtr, 100665368);
				XRPass.CustomMirrorView.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_XRPass_CommandBuffer_RenderTexture_Rect_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass.CustomMirrorView>.NativeClassPtr, 100665369);
				XRPass.CustomMirrorView.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRPass.CustomMirrorView>.NativeClassPtr, 100665370);
			}

			// Token: 0x060017C2 RID: 6082 RVA: 0x0002EF9D File Offset: 0x0002D19D
			public CustomMirrorView(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060017C3 RID: 6083 RVA: 0x00067571 File Offset: 0x00065771
			public static implicit operator XRPass.CustomMirrorView(Action<XRPass, CommandBuffer, RenderTexture, Rect> A_0)
			{
				return DelegateSupport.ConvertDelegate<XRPass.CustomMirrorView>(A_0);
			}

			// Token: 0x060017C4 RID: 6084 RVA: 0x00067579 File Offset: 0x00065779
			public static XRPass.CustomMirrorView operator +(XRPass.CustomMirrorView A_0, XRPass.CustomMirrorView A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XRPass.CustomMirrorView>();
			}

			// Token: 0x060017C5 RID: 6085 RVA: 0x00067587 File Offset: 0x00065787
			public static XRPass.CustomMirrorView operator -(XRPass.CustomMirrorView A_0, XRPass.CustomMirrorView A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XRPass.CustomMirrorView>();
				}
				return delegate2;
			}

			// Token: 0x040010F2 RID: 4338
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010F3 RID: 4339
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XRPass_CommandBuffer_RenderTexture_Rect_0;

			// Token: 0x040010F4 RID: 4340
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_XRPass_CommandBuffer_RenderTexture_Rect_AsyncCallback_Object_0;

			// Token: 0x040010F5 RID: 4341
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
