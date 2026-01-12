using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace UnityEngine
{
	// Token: 0x020000FB RID: 251
	public sealed class Camera : Behaviour
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x0000FE84 File Offset: 0x0000E084
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Camera()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Camera>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x0000FF20 File Offset: 0x0000E120
		public unsafe float nearClipPlane
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 754162, RefRangeEnd = 754179, XrefRangeStart = 754160, XrefRangeEnd = 754162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_nearClipPlane_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 754181, RefRangeEnd = 754187, XrefRangeStart = 754179, XrefRangeEnd = 754181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_nearClipPlane_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0000FF74 File Offset: 0x0000E174
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		public unsafe float farClipPlane
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 754189, RefRangeEnd = 754205, XrefRangeStart = 754187, XrefRangeEnd = 754189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_farClipPlane_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754207, RefRangeEnd = 754209, XrefRangeStart = 754205, XrefRangeEnd = 754207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_farClipPlane_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00010018 File Offset: 0x0000E218
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00010068 File Offset: 0x0000E268
		public unsafe float fieldOfView
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 754211, RefRangeEnd = 754219, XrefRangeStart = 754209, XrefRangeEnd = 754211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_fieldOfView_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 754221, RefRangeEnd = 754225, XrefRangeStart = 754219, XrefRangeEnd = 754221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_fieldOfView_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x000100BC File Offset: 0x0000E2BC
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x0001010C File Offset: 0x0000E30C
		public unsafe RenderingPath renderingPath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754227, RefRangeEnd = 754229, XrefRangeStart = 754225, XrefRangeEnd = 754227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_renderingPath_Public_get_RenderingPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754231, RefRangeEnd = 754233, XrefRangeStart = 754229, XrefRangeEnd = 754231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_renderingPath_Public_set_Void_RenderingPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00010160 File Offset: 0x0000E360
		public unsafe RenderingPath actualRenderingPath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754235, RefRangeEnd = 754237, XrefRangeStart = 754233, XrefRangeEnd = 754235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_actualRenderingPath_Public_get_RenderingPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x000101B0 File Offset: 0x0000E3B0
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00010200 File Offset: 0x0000E400
		public unsafe bool allowHDR
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 754239, RefRangeEnd = 754243, XrefRangeStart = 754237, XrefRangeEnd = 754239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_allowHDR_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754245, RefRangeEnd = 754247, XrefRangeStart = 754243, XrefRangeEnd = 754245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_allowHDR_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00010254 File Offset: 0x0000E454
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x000102A4 File Offset: 0x0000E4A4
		public unsafe bool allowMSAA
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754249, RefRangeEnd = 754251, XrefRangeStart = 754247, XrefRangeEnd = 754249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_allowMSAA_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 754253, RefRangeEnd = 754256, XrefRangeStart = 754251, XrefRangeEnd = 754253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_allowMSAA_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x000102F8 File Offset: 0x0000E4F8
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x000134AE File Offset: 0x000116AE
		public unsafe bool allowDynamicResolution
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 754258, RefRangeEnd = 754263, XrefRangeStart = 754256, XrefRangeEnd = 754258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_allowDynamicResolution_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Camera.set_allowDynamicResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00010348 File Offset: 0x0000E548
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00010398 File Offset: 0x0000E598
		public unsafe float orthographicSize
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 754265, RefRangeEnd = 754294, XrefRangeStart = 754263, XrefRangeEnd = 754265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_orthographicSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 754296, RefRangeEnd = 754310, XrefRangeStart = 754294, XrefRangeEnd = 754296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_orthographicSize_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x000103EC File Offset: 0x0000E5EC
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x0001043C File Offset: 0x0000E63C
		public unsafe bool orthographic
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 754312, RefRangeEnd = 754329, XrefRangeStart = 754310, XrefRangeEnd = 754312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_orthographic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 754331, RefRangeEnd = 754336, XrefRangeStart = 754329, XrefRangeEnd = 754331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_orthographic_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00010490 File Offset: 0x0000E690
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x000134EC File Offset: 0x000116EC
		public unsafe UnityEngine.Rendering.OpaqueSortMode opaqueSortMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754338, RefRangeEnd = 754340, XrefRangeStart = 754336, XrefRangeEnd = 754338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_opaqueSortMode_Public_get_OpaqueSortMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Camera.set_opaqueSortModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000104E0 File Offset: 0x0000E6E0
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00010530 File Offset: 0x0000E730
		public unsafe float depth
		{
			[CallerCount(26)]
			[CachedScanResults(RefRangeStart = 754342, RefRangeEnd = 754368, XrefRangeStart = 754340, XrefRangeEnd = 754342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_depth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 754370, RefRangeEnd = 754371, XrefRangeStart = 754368, XrefRangeEnd = 754370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_depth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00010584 File Offset: 0x0000E784
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x000105D4 File Offset: 0x0000E7D4
		public unsafe float aspect
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 754373, RefRangeEnd = 754381, XrefRangeStart = 754371, XrefRangeEnd = 754373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_aspect_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 754383, RefRangeEnd = 754384, XrefRangeStart = 754381, XrefRangeEnd = 754383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_aspect_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00010628 File Offset: 0x0000E828
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00010678 File Offset: 0x0000E878
		public unsafe int cullingMask
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 754386, RefRangeEnd = 754403, XrefRangeStart = 754384, XrefRangeEnd = 754386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_cullingMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 754405, RefRangeEnd = 754417, XrefRangeStart = 754403, XrefRangeEnd = 754405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_cullingMask_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000106CC File Offset: 0x0000E8CC
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00013586 File Offset: 0x00011786
		public unsafe int eventMask
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 754419, RefRangeEnd = 754422, XrefRangeStart = 754417, XrefRangeEnd = 754419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_eventMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Camera.set_eventMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001071C File Offset: 0x0000E91C
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001076C File Offset: 0x0000E96C
		public unsafe CameraType cameraType
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 754424, RefRangeEnd = 754437, XrefRangeStart = 754422, XrefRangeEnd = 754424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_cameraType_Public_get_CameraType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 754439, RefRangeEnd = 754440, XrefRangeStart = 754437, XrefRangeEnd = 754439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_cameraType_Public_set_Void_CameraType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x000136E0 File Offset: 0x000118E0
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x000107C0 File Offset: 0x0000E9C0
		public unsafe bool useOcclusionCulling
		{
			get
			{
				return Camera.get_useOcclusionCullingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754442, RefRangeEnd = 754444, XrefRangeStart = 754440, XrefRangeEnd = 754442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_useOcclusionCulling_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00010814 File Offset: 0x0000EA14
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00010864 File Offset: 0x0000EA64
		public unsafe Color backgroundColor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754446, RefRangeEnd = 754448, XrefRangeStart = 754444, XrefRangeEnd = 754446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_backgroundColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 754450, RefRangeEnd = 754463, XrefRangeStart = 754448, XrefRangeEnd = 754450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_backgroundColor_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x000108B8 File Offset: 0x0000EAB8
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00010908 File Offset: 0x0000EB08
		public unsafe CameraClearFlags clearFlags
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 754465, RefRangeEnd = 754475, XrefRangeStart = 754463, XrefRangeEnd = 754465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_clearFlags_Public_get_CameraClearFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 754477, RefRangeEnd = 754485, XrefRangeStart = 754475, XrefRangeEnd = 754477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_clearFlags_Public_set_Void_CameraClearFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001095C File Offset: 0x0000EB5C
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x000109AC File Offset: 0x0000EBAC
		public unsafe DepthTextureMode depthTextureMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754487, RefRangeEnd = 754489, XrefRangeStart = 754485, XrefRangeEnd = 754487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_depthTextureMode_Public_get_DepthTextureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 754491, RefRangeEnd = 754493, XrefRangeStart = 754489, XrefRangeEnd = 754491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_depthTextureMode_Public_set_Void_DepthTextureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00010A00 File Offset: 0x0000EC00
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00013796 File Offset: 0x00011996
		public unsafe bool usePhysicalProperties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754493, XrefRangeEnd = 754495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_usePhysicalProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Camera.set_usePhysicalPropertiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00010A50 File Offset: 0x0000EC50
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		public unsafe Rect rect
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 754497, RefRangeEnd = 754502, XrefRangeStart = 754495, XrefRangeEnd = 754497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_rect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 754504, RefRangeEnd = 754508, XrefRangeStart = 754502, XrefRangeEnd = 754504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_rect_Public_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00010AF4 File Offset: 0x0000ECF4
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x00010B44 File Offset: 0x0000ED44
		public unsafe Rect pixelRect
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 754510, RefRangeEnd = 754516, XrefRangeStart = 754508, XrefRangeEnd = 754510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_pixelRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754516, XrefRangeEnd = 754518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_pixelRect_Public_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00010B98 File Offset: 0x0000ED98
		public unsafe int pixelWidth
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 754520, RefRangeEnd = 754526, XrefRangeStart = 754518, XrefRangeEnd = 754520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_pixelWidth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00010BE8 File Offset: 0x0000EDE8
		public unsafe int pixelHeight
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 754528, RefRangeEnd = 754536, XrefRangeStart = 754526, XrefRangeEnd = 754528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_pixelHeight_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00010C38 File Offset: 0x0000EE38
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00010C90 File Offset: 0x0000EE90
		public unsafe RenderTexture targetTexture
		{
			[CallerCount(82)]
			[CachedScanResults(RefRangeStart = 754538, RefRangeEnd = 754620, XrefRangeStart = 754536, XrefRangeEnd = 754538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 754622, RefRangeEnd = 754677, XrefRangeStart = 754620, XrefRangeEnd = 754622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00010CEC File Offset: 0x0000EEEC
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x000138D9 File Offset: 0x00011AD9
		public unsafe int targetDisplay
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 754679, RefRangeEnd = 754682, XrefRangeStart = 754677, XrefRangeEnd = 754679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Camera.set_targetDisplayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00010D3C File Offset: 0x0000EF3C
		public unsafe Matrix4x4 cameraToWorldMatrix
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 754684, RefRangeEnd = 754685, XrefRangeStart = 754682, XrefRangeEnd = 754684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_cameraToWorldMatrix_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00010D8C File Offset: 0x0000EF8C
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00010DDC File Offset: 0x0000EFDC
		public unsafe Matrix4x4 worldToCameraMatrix
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 754687, RefRangeEnd = 754702, XrefRangeStart = 754685, XrefRangeEnd = 754687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_worldToCameraMatrix_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 754704, RefRangeEnd = 754705, XrefRangeStart = 754702, XrefRangeEnd = 754704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_worldToCameraMatrix_Public_set_Void_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00010E30 File Offset: 0x0000F030
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00010E80 File Offset: 0x0000F080
		public unsafe Matrix4x4 projectionMatrix
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 754707, RefRangeEnd = 754725, XrefRangeStart = 754705, XrefRangeEnd = 754707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_projectionMatrix_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754725, XrefRangeEnd = 754727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_projectionMatrix_Public_set_Void_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00010ED4 File Offset: 0x0000F0D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 754729, RefRangeEnd = 754730, XrefRangeStart = 754727, XrefRangeEnd = 754729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetWorldToCameraMatrix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ResetWorldToCameraMatrix_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00010F18 File Offset: 0x0000F118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754730, XrefRangeEnd = 754732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetProjectionMatrix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ResetProjectionMatrix_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00010F5C File Offset: 0x0000F15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754732, XrefRangeEnd = 754734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 WorldToScreenPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_WorldToScreenPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754734, XrefRangeEnd = 754736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 WorldToViewportPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_WorldToViewportPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001104C File Offset: 0x0000F24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754736, XrefRangeEnd = 754738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ViewportToWorldPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ViewportToWorldPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000110C4 File Offset: 0x0000F2C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754738, XrefRangeEnd = 754740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ScreenToWorldPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenToWorldPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001113C File Offset: 0x0000F33C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 754742, RefRangeEnd = 754765, XrefRangeStart = 754740, XrefRangeEnd = 754742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 WorldToScreenPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_WorldToScreenPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000111A0 File Offset: 0x0000F3A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 754767, RefRangeEnd = 754769, XrefRangeStart = 754765, XrefRangeEnd = 754767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 WorldToViewportPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_WorldToViewportPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00011204 File Offset: 0x0000F404
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 754771, RefRangeEnd = 754774, XrefRangeStart = 754769, XrefRangeEnd = 754771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ViewportToWorldPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ViewportToWorldPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00011268 File Offset: 0x0000F468
		[CallerCount(87)]
		[CachedScanResults(RefRangeStart = 754776, RefRangeEnd = 754863, XrefRangeStart = 754774, XrefRangeEnd = 754776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ScreenToWorldPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenToWorldPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000112CC File Offset: 0x0000F4CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 754865, RefRangeEnd = 754866, XrefRangeStart = 754863, XrefRangeEnd = 754865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ScreenToViewportPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenToViewportPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00011330 File Offset: 0x0000F530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754866, XrefRangeEnd = 754868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Ray ScreenPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenPointToRay_Private_Ray_Vector2_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000113A8 File Offset: 0x0000F5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 754868, XrefRangeEnd = 754870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Ray ScreenPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenPointToRay_Public_Ray_Vector3_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00011420 File Offset: 0x0000F620
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 754872, RefRangeEnd = 754884, XrefRangeStart = 754870, XrefRangeEnd = 754872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Ray ScreenPointToRay(Vector3 pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenPointToRay_Public_Ray_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00011484 File Offset: 0x0000F684
		public unsafe static Camera main
		{
			[CallerCount(120)]
			[CachedScanResults(RefRangeStart = 754886, RefRangeEnd = 755006, XrefRangeStart = 754884, XrefRangeEnd = 754886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_main_Public_Static_get_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x000114CC File Offset: 0x0000F6CC
		public unsafe static Camera current
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 755008, RefRangeEnd = 755013, XrefRangeStart = 755006, XrefRangeEnd = 755008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_current_Public_Static_get_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00011514 File Offset: 0x0000F714
		public unsafe bool stereoEnabled
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 755015, RefRangeEnd = 755016, XrefRangeStart = 755013, XrefRangeEnd = 755015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_stereoEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00013B54 File Offset: 0x00011D54
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00011564 File Offset: 0x0000F764
		public unsafe float stereoSeparation
		{
			get
			{
				return Camera.get_stereoSeparationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 755018, RefRangeEnd = 755020, XrefRangeStart = 755016, XrefRangeEnd = 755018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_stereoSeparation_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000115B8 File Offset: 0x0000F7B8
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00013BA0 File Offset: 0x00011DA0
		public unsafe StereoTargetEyeMask stereoTargetEye
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755020, XrefRangeEnd = 755022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_stereoTargetEye_Public_get_StereoTargetEyeMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Camera.set_stereoTargetEyeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00011608 File Offset: 0x0000F808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 755024, RefRangeEnd = 755025, XrefRangeStart = 755022, XrefRangeEnd = 755024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStereoProjectionMatrix(Camera.StereoscopicEye eye, Matrix4x4 matrix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eye;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_SetStereoProjectionMatrix_Public_Void_StereoscopicEye_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00011670 File Offset: 0x0000F870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755025, XrefRangeEnd = 755027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetStereoProjectionMatrices()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ResetStereoProjectionMatrices_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000116B4 File Offset: 0x0000F8B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 755029, RefRangeEnd = 755030, XrefRangeStart = 755027, XrefRangeEnd = 755029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStereoViewMatrix(Camera.StereoscopicEye eye, Matrix4x4 matrix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eye;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_SetStereoViewMatrix_Public_Void_StereoscopicEye_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001171C File Offset: 0x0000F91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755030, XrefRangeEnd = 755032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetStereoViewMatrices()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ResetStereoViewMatrices_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00011760 File Offset: 0x0000F960
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 755034, RefRangeEnd = 755037, XrefRangeStart = 755032, XrefRangeEnd = 755034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetAllCamerasCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_GetAllCamerasCount_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000117A4 File Offset: 0x0000F9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755037, XrefRangeEnd = 755039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetAllCamerasImpl([Out] Il2CppReferenceArray<Camera> cam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_GetAllCamerasImpl_Private_Static_Int32_Il2CppReferenceArray_1_Camera_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				*cam = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00011814 File Offset: 0x0000FA14
		public unsafe static int allCamerasCount
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 755034, RefRangeEnd = 755037, XrefRangeStart = 755034, XrefRangeEnd = 755037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_allCamerasCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00011858 File Offset: 0x0000FA58
		public unsafe static Il2CppReferenceArray<Camera> allCameras
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 755046, RefRangeEnd = 755050, XrefRangeStart = 755039, XrefRangeEnd = 755046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_allCameras_Public_Static_get_Il2CppReferenceArray_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr3) : null;
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000118A0 File Offset: 0x0000FAA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755067, RefRangeEnd = 755069, XrefRangeStart = 755050, XrefRangeEnd = 755067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetAllCameras(Il2CppReferenceArray<Camera> cameras)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cameras);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_GetAllCameras_Public_Static_Int32_Il2CppReferenceArray_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000118F8 File Offset: 0x0000FAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755069, XrefRangeEnd = 755071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RenderToCubemapImpl(Texture tex, int faceMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref faceMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_RenderToCubemapImpl_Private_Boolean_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00011974 File Offset: 0x0000FB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RenderToCubemap(RenderTexture cubemap, int faceMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cubemap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref faceMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_RenderToCubemap_Public_Boolean_RenderTexture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000119F0 File Offset: 0x0000FBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755071, XrefRangeEnd = 755073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetFilterMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_GetFilterMode_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00011A40 File Offset: 0x0000FC40
		public unsafe Camera.SceneViewFilterMode sceneViewFilterMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_sceneViewFilterMode_Public_get_SceneViewFilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00011A90 File Offset: 0x0000FC90
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 755075, RefRangeEnd = 755078, XrefRangeStart = 755073, XrefRangeEnd = 755075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RenderToCubemapEyeImpl(RenderTexture cubemap, int faceMask, Camera.MonoOrStereoscopicEye stereoEye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cubemap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref faceMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoEye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_RenderToCubemapEyeImpl_Private_Boolean_RenderTexture_Int32_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00011B20 File Offset: 0x0000FD20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 755075, RefRangeEnd = 755078, XrefRangeStart = 755075, XrefRangeEnd = 755078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RenderToCubemap(RenderTexture cubemap, int faceMask, Camera.MonoOrStereoscopicEye stereoEye)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cubemap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref faceMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoEye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_RenderToCubemap_Public_Boolean_RenderTexture_Int32_MonoOrStereoscopicEye_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00011BB0 File Offset: 0x0000FDB0
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 755080, RefRangeEnd = 755119, XrefRangeStart = 755078, XrefRangeEnd = 755080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_Render_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00011BF4 File Offset: 0x0000FDF4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 755121, RefRangeEnd = 755126, XrefRangeStart = 755119, XrefRangeEnd = 755121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupCurrent(Camera cur)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cur);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_SetupCurrent_Public_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00011C40 File Offset: 0x0000FE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755126, XrefRangeEnd = 755128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FireOnPreCull(Camera cam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_FireOnPreCull_Private_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00011C8C File Offset: 0x0000FE8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755128, XrefRangeEnd = 755130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FireOnPreRender(Camera cam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_FireOnPreRender_Private_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00011CD8 File Offset: 0x0000FED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755130, XrefRangeEnd = 755132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FireOnPostRender(Camera cam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_FireOnPostRender_Private_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00011D24 File Offset: 0x0000FF24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 755134, RefRangeEnd = 755135, XrefRangeStart = 755132, XrefRangeEnd = 755134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetCullingParameters(bool stereoAware, out UnityEngine.Rendering.ScriptableCullingParameters cullingParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stereoAware;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullingParameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_TryGetCullingParameters_Public_Boolean_Boolean_byref_ScriptableCullingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00011D9C File Offset: 0x0000FF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755135, XrefRangeEnd = 755137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetCullingParameters_Internal(Camera camera, bool stereoAware, out UnityEngine.Rendering.ScriptableCullingParameters cullingParameters, int managedCullingParametersSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoAware;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullingParameters;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref managedCullingParametersSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_GetCullingParameters_Internal_Private_Static_Boolean_Camera_Boolean_byref_ScriptableCullingParameters_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00011E30 File Offset: 0x00010030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755137, XrefRangeEnd = 755139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_backgroundColor_Injected(out Color ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_backgroundColor_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00011E88 File Offset: 0x00010088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755139, XrefRangeEnd = 755141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_backgroundColor_Injected(ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_backgroundColor_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00011EE0 File Offset: 0x000100E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755141, XrefRangeEnd = 755143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_rect_Injected(out Rect ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_rect_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00011F38 File Offset: 0x00010138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755143, XrefRangeEnd = 755145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_rect_Injected(ref Rect value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_rect_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00011F90 File Offset: 0x00010190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755145, XrefRangeEnd = 755147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_pixelRect_Injected(out Rect ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_pixelRect_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00011FE8 File Offset: 0x000101E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755147, XrefRangeEnd = 755149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_pixelRect_Injected(ref Rect value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_pixelRect_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00012040 File Offset: 0x00010240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755149, XrefRangeEnd = 755151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_cameraToWorldMatrix_Injected(out Matrix4x4 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_cameraToWorldMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00012098 File Offset: 0x00010298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755151, XrefRangeEnd = 755153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_worldToCameraMatrix_Injected(out Matrix4x4 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_worldToCameraMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000120F0 File Offset: 0x000102F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755153, XrefRangeEnd = 755155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_worldToCameraMatrix_Injected(ref Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_worldToCameraMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00012148 File Offset: 0x00010348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755155, XrefRangeEnd = 755157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_projectionMatrix_Injected(out Matrix4x4 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_get_projectionMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x000121A0 File Offset: 0x000103A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755157, XrefRangeEnd = 755159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_projectionMatrix_Injected(ref Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_set_projectionMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000121F8 File Offset: 0x000103F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755159, XrefRangeEnd = 755161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WorldToScreenPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_WorldToScreenPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00012274 File Offset: 0x00010474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755161, XrefRangeEnd = 755163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WorldToViewportPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_WorldToViewportPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000122F0 File Offset: 0x000104F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755163, XrefRangeEnd = 755165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ViewportToWorldPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ViewportToWorldPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001236C File Offset: 0x0001056C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755165, XrefRangeEnd = 755167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScreenToWorldPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenToWorldPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000123E8 File Offset: 0x000105E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755167, XrefRangeEnd = 755169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenToViewportPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00012454 File Offset: 0x00010654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755169, XrefRangeEnd = 755171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScreenPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_ScreenPointToRay_Injected_Private_Void_byref_Vector2_MonoOrStereoscopicEye_byref_Ray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000124D0 File Offset: 0x000106D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755171, XrefRangeEnd = 755173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStereoProjectionMatrix_Injected(Camera.StereoscopicEye eye, ref Matrix4x4 matrix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eye;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_SetStereoProjectionMatrix_Injected_Private_Void_StereoscopicEye_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00012538 File Offset: 0x00010738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755173, XrefRangeEnd = 755175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStereoViewMatrix_Injected(Camera.StereoscopicEye eye, ref Matrix4x4 matrix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eye;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.NativeMethodInfoPtr_SetStereoViewMatrix_Injected_Private_Void_StereoscopicEye_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000125A0 File Offset: 0x000107A0
		// Note: this type is marked as 'beforefieldinit'.
		static Camera()
		{
			Il2CppClassPointerStore<Camera>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Camera");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Camera>.NativeClassPtr);
			Camera.NativeFieldInfoPtr_onPreCull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Camera>.NativeClassPtr, "onPreCull");
			Camera.NativeFieldInfoPtr_onPreRender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Camera>.NativeClassPtr, "onPreRender");
			Camera.NativeFieldInfoPtr_onPostRender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Camera>.NativeClassPtr, "onPostRender");
			Camera.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663599);
			Camera.NativeMethodInfoPtr_get_nearClipPlane_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663600);
			Camera.NativeMethodInfoPtr_set_nearClipPlane_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663601);
			Camera.NativeMethodInfoPtr_get_farClipPlane_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663602);
			Camera.NativeMethodInfoPtr_set_farClipPlane_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663603);
			Camera.NativeMethodInfoPtr_get_fieldOfView_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663604);
			Camera.NativeMethodInfoPtr_set_fieldOfView_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663605);
			Camera.NativeMethodInfoPtr_get_renderingPath_Public_get_RenderingPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663606);
			Camera.NativeMethodInfoPtr_set_renderingPath_Public_set_Void_RenderingPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663607);
			Camera.NativeMethodInfoPtr_get_actualRenderingPath_Public_get_RenderingPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663608);
			Camera.NativeMethodInfoPtr_get_allowHDR_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663609);
			Camera.NativeMethodInfoPtr_set_allowHDR_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663610);
			Camera.NativeMethodInfoPtr_get_allowMSAA_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663611);
			Camera.NativeMethodInfoPtr_set_allowMSAA_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663612);
			Camera.NativeMethodInfoPtr_get_allowDynamicResolution_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663613);
			Camera.NativeMethodInfoPtr_get_orthographicSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663614);
			Camera.NativeMethodInfoPtr_set_orthographicSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663615);
			Camera.NativeMethodInfoPtr_get_orthographic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663616);
			Camera.NativeMethodInfoPtr_set_orthographic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663617);
			Camera.NativeMethodInfoPtr_get_opaqueSortMode_Public_get_OpaqueSortMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663618);
			Camera.NativeMethodInfoPtr_get_depth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663619);
			Camera.NativeMethodInfoPtr_set_depth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663620);
			Camera.NativeMethodInfoPtr_get_aspect_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663621);
			Camera.NativeMethodInfoPtr_set_aspect_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663622);
			Camera.NativeMethodInfoPtr_get_cullingMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663623);
			Camera.NativeMethodInfoPtr_set_cullingMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663624);
			Camera.NativeMethodInfoPtr_get_eventMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663625);
			Camera.NativeMethodInfoPtr_get_cameraType_Public_get_CameraType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663626);
			Camera.NativeMethodInfoPtr_set_cameraType_Public_set_Void_CameraType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663627);
			Camera.NativeMethodInfoPtr_set_useOcclusionCulling_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663628);
			Camera.NativeMethodInfoPtr_get_backgroundColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663629);
			Camera.NativeMethodInfoPtr_set_backgroundColor_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663630);
			Camera.NativeMethodInfoPtr_get_clearFlags_Public_get_CameraClearFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663631);
			Camera.NativeMethodInfoPtr_set_clearFlags_Public_set_Void_CameraClearFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663632);
			Camera.NativeMethodInfoPtr_get_depthTextureMode_Public_get_DepthTextureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663633);
			Camera.NativeMethodInfoPtr_set_depthTextureMode_Public_set_Void_DepthTextureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663634);
			Camera.NativeMethodInfoPtr_get_usePhysicalProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663635);
			Camera.NativeMethodInfoPtr_get_rect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663636);
			Camera.NativeMethodInfoPtr_set_rect_Public_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663637);
			Camera.NativeMethodInfoPtr_get_pixelRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663638);
			Camera.NativeMethodInfoPtr_set_pixelRect_Public_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663639);
			Camera.NativeMethodInfoPtr_get_pixelWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663640);
			Camera.NativeMethodInfoPtr_get_pixelHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663641);
			Camera.NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663642);
			Camera.NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663643);
			Camera.NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663644);
			Camera.NativeMethodInfoPtr_get_cameraToWorldMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663645);
			Camera.NativeMethodInfoPtr_get_worldToCameraMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663646);
			Camera.NativeMethodInfoPtr_set_worldToCameraMatrix_Public_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663647);
			Camera.NativeMethodInfoPtr_get_projectionMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663648);
			Camera.NativeMethodInfoPtr_set_projectionMatrix_Public_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663649);
			Camera.NativeMethodInfoPtr_ResetWorldToCameraMatrix_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663650);
			Camera.NativeMethodInfoPtr_ResetProjectionMatrix_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663651);
			Camera.NativeMethodInfoPtr_WorldToScreenPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663652);
			Camera.NativeMethodInfoPtr_WorldToViewportPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663653);
			Camera.NativeMethodInfoPtr_ViewportToWorldPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663654);
			Camera.NativeMethodInfoPtr_ScreenToWorldPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663655);
			Camera.NativeMethodInfoPtr_WorldToScreenPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663656);
			Camera.NativeMethodInfoPtr_WorldToViewportPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663657);
			Camera.NativeMethodInfoPtr_ViewportToWorldPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663658);
			Camera.NativeMethodInfoPtr_ScreenToWorldPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663659);
			Camera.NativeMethodInfoPtr_ScreenToViewportPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663660);
			Camera.NativeMethodInfoPtr_ScreenPointToRay_Private_Ray_Vector2_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663661);
			Camera.NativeMethodInfoPtr_ScreenPointToRay_Public_Ray_Vector3_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663662);
			Camera.NativeMethodInfoPtr_ScreenPointToRay_Public_Ray_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663663);
			Camera.NativeMethodInfoPtr_get_main_Public_Static_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663664);
			Camera.NativeMethodInfoPtr_get_current_Public_Static_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663665);
			Camera.NativeMethodInfoPtr_get_stereoEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663666);
			Camera.NativeMethodInfoPtr_set_stereoSeparation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663667);
			Camera.NativeMethodInfoPtr_get_stereoTargetEye_Public_get_StereoTargetEyeMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663668);
			Camera.NativeMethodInfoPtr_SetStereoProjectionMatrix_Public_Void_StereoscopicEye_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663669);
			Camera.NativeMethodInfoPtr_ResetStereoProjectionMatrices_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663670);
			Camera.NativeMethodInfoPtr_SetStereoViewMatrix_Public_Void_StereoscopicEye_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663671);
			Camera.NativeMethodInfoPtr_ResetStereoViewMatrices_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663672);
			Camera.NativeMethodInfoPtr_GetAllCamerasCount_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663673);
			Camera.NativeMethodInfoPtr_GetAllCamerasImpl_Private_Static_Int32_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663674);
			Camera.NativeMethodInfoPtr_get_allCamerasCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663675);
			Camera.NativeMethodInfoPtr_get_allCameras_Public_Static_get_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663676);
			Camera.NativeMethodInfoPtr_GetAllCameras_Public_Static_Int32_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663677);
			Camera.NativeMethodInfoPtr_RenderToCubemapImpl_Private_Boolean_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663678);
			Camera.NativeMethodInfoPtr_RenderToCubemap_Public_Boolean_RenderTexture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663679);
			Camera.NativeMethodInfoPtr_GetFilterMode_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663680);
			Camera.NativeMethodInfoPtr_get_sceneViewFilterMode_Public_get_SceneViewFilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663681);
			Camera.NativeMethodInfoPtr_RenderToCubemapEyeImpl_Private_Boolean_RenderTexture_Int32_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663682);
			Camera.NativeMethodInfoPtr_RenderToCubemap_Public_Boolean_RenderTexture_Int32_MonoOrStereoscopicEye_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663683);
			Camera.NativeMethodInfoPtr_Render_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663684);
			Camera.NativeMethodInfoPtr_SetupCurrent_Public_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663685);
			Camera.NativeMethodInfoPtr_FireOnPreCull_Private_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663686);
			Camera.NativeMethodInfoPtr_FireOnPreRender_Private_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663687);
			Camera.NativeMethodInfoPtr_FireOnPostRender_Private_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663688);
			Camera.NativeMethodInfoPtr_TryGetCullingParameters_Public_Boolean_Boolean_byref_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663689);
			Camera.NativeMethodInfoPtr_GetCullingParameters_Internal_Private_Static_Boolean_Camera_Boolean_byref_ScriptableCullingParameters_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663690);
			Camera.NativeMethodInfoPtr_get_backgroundColor_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663691);
			Camera.NativeMethodInfoPtr_set_backgroundColor_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663692);
			Camera.NativeMethodInfoPtr_get_rect_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663693);
			Camera.NativeMethodInfoPtr_set_rect_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663694);
			Camera.NativeMethodInfoPtr_get_pixelRect_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663695);
			Camera.NativeMethodInfoPtr_set_pixelRect_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663696);
			Camera.NativeMethodInfoPtr_get_cameraToWorldMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663697);
			Camera.NativeMethodInfoPtr_get_worldToCameraMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663698);
			Camera.NativeMethodInfoPtr_set_worldToCameraMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663699);
			Camera.NativeMethodInfoPtr_get_projectionMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663700);
			Camera.NativeMethodInfoPtr_set_projectionMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663701);
			Camera.NativeMethodInfoPtr_WorldToScreenPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663702);
			Camera.NativeMethodInfoPtr_WorldToViewportPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663703);
			Camera.NativeMethodInfoPtr_ViewportToWorldPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663704);
			Camera.NativeMethodInfoPtr_ScreenToWorldPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663705);
			Camera.NativeMethodInfoPtr_ScreenToViewportPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663706);
			Camera.NativeMethodInfoPtr_ScreenPointToRay_Injected_Private_Void_byref_Vector2_MonoOrStereoscopicEye_byref_Ray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663707);
			Camera.NativeMethodInfoPtr_SetStereoProjectionMatrix_Injected_Private_Void_StereoscopicEye_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663708);
			Camera.NativeMethodInfoPtr_SetStereoViewMatrix_Injected_Private_Void_StereoscopicEye_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera>.NativeClassPtr, 100663709);
			Camera.ResetDelegateField = IL2CPP.ResolveICall<Camera.ResetDelegate>("UnityEngine.Camera::Reset");
			Camera.set_allowDynamicResolutionDelegateField = IL2CPP.ResolveICall<Camera.set_allowDynamicResolutionDelegate>("UnityEngine.Camera::set_allowDynamicResolution");
			Camera.get_forceIntoRenderTextureDelegateField = IL2CPP.ResolveICall<Camera.get_forceIntoRenderTextureDelegate>("UnityEngine.Camera::get_forceIntoRenderTexture");
			Camera.set_forceIntoRenderTextureDelegateField = IL2CPP.ResolveICall<Camera.set_forceIntoRenderTextureDelegate>("UnityEngine.Camera::set_forceIntoRenderTexture");
			Camera.set_opaqueSortModeDelegateField = IL2CPP.ResolveICall<Camera.set_opaqueSortModeDelegate>("UnityEngine.Camera::set_opaqueSortMode");
			Camera.get_transparencySortModeDelegateField = IL2CPP.ResolveICall<Camera.get_transparencySortModeDelegate>("UnityEngine.Camera::get_transparencySortMode");
			Camera.set_transparencySortModeDelegateField = IL2CPP.ResolveICall<Camera.set_transparencySortModeDelegate>("UnityEngine.Camera::set_transparencySortMode");
			Camera.ResetTransparencySortSettingsDelegateField = IL2CPP.ResolveICall<Camera.ResetTransparencySortSettingsDelegate>("UnityEngine.Camera::ResetTransparencySortSettings");
			Camera.ResetAspectDelegateField = IL2CPP.ResolveICall<Camera.ResetAspectDelegate>("UnityEngine.Camera::ResetAspect");
			Camera.set_eventMaskDelegateField = IL2CPP.ResolveICall<Camera.set_eventMaskDelegate>("UnityEngine.Camera::set_eventMask");
			Camera.get_layerCullSphericalDelegateField = IL2CPP.ResolveICall<Camera.get_layerCullSphericalDelegate>("UnityEngine.Camera::get_layerCullSpherical");
			Camera.set_layerCullSphericalDelegateField = IL2CPP.ResolveICall<Camera.set_layerCullSphericalDelegate>("UnityEngine.Camera::set_layerCullSpherical");
			Camera.get_skyboxMaterialDelegateField = IL2CPP.ResolveICall<Camera.get_skyboxMaterialDelegate>("UnityEngine.Camera::get_skyboxMaterial");
			Camera.get_overrideSceneCullingMaskDelegateField = IL2CPP.ResolveICall<Camera.get_overrideSceneCullingMaskDelegate>("UnityEngine.Camera::get_overrideSceneCullingMask");
			Camera.set_overrideSceneCullingMaskDelegateField = IL2CPP.ResolveICall<Camera.set_overrideSceneCullingMaskDelegate>("UnityEngine.Camera::set_overrideSceneCullingMask");
			Camera.get_sceneCullingMaskDelegateField = IL2CPP.ResolveICall<Camera.get_sceneCullingMaskDelegate>("UnityEngine.Camera::get_sceneCullingMask");
			Camera.GetLayerCullDistancesDelegateField = IL2CPP.ResolveICall<Camera.GetLayerCullDistancesDelegate>("UnityEngine.Camera::GetLayerCullDistances");
			Camera.SetLayerCullDistancesDelegateField = IL2CPP.ResolveICall<Camera.SetLayerCullDistancesDelegate>("UnityEngine.Camera::SetLayerCullDistances");
			Camera.get_useOcclusionCullingDelegateField = IL2CPP.ResolveICall<Camera.get_useOcclusionCullingDelegate>("UnityEngine.Camera::get_useOcclusionCulling");
			Camera.ResetCullingMatrixDelegateField = IL2CPP.ResolveICall<Camera.ResetCullingMatrixDelegate>("UnityEngine.Camera::ResetCullingMatrix");
			Camera.get_clearStencilAfterLightingPassDelegateField = IL2CPP.ResolveICall<Camera.get_clearStencilAfterLightingPassDelegate>("UnityEngine.Camera::get_clearStencilAfterLightingPass");
			Camera.set_clearStencilAfterLightingPassDelegateField = IL2CPP.ResolveICall<Camera.set_clearStencilAfterLightingPassDelegate>("UnityEngine.Camera::set_clearStencilAfterLightingPass");
			Camera.SetReplacementShaderDelegateField = IL2CPP.ResolveICall<Camera.SetReplacementShaderDelegate>("UnityEngine.Camera::SetReplacementShader");
			Camera.ResetReplacementShaderDelegateField = IL2CPP.ResolveICall<Camera.ResetReplacementShaderDelegate>("UnityEngine.Camera::ResetReplacementShader");
			Camera.get_projectionMatrixModeDelegateField = IL2CPP.ResolveICall<Camera.get_projectionMatrixModeDelegate>("UnityEngine.Camera::get_projectionMatrixMode");
			Camera.set_usePhysicalPropertiesDelegateField = IL2CPP.ResolveICall<Camera.set_usePhysicalPropertiesDelegate>("UnityEngine.Camera::set_usePhysicalProperties");
			Camera.get_focalLengthDelegateField = IL2CPP.ResolveICall<Camera.get_focalLengthDelegate>("UnityEngine.Camera::get_focalLength");
			Camera.set_focalLengthDelegateField = IL2CPP.ResolveICall<Camera.set_focalLengthDelegate>("UnityEngine.Camera::set_focalLength");
			Camera.get_gateFitDelegateField = IL2CPP.ResolveICall<Camera.get_gateFitDelegate>("UnityEngine.Camera::get_gateFit");
			Camera.set_gateFitDelegateField = IL2CPP.ResolveICall<Camera.set_gateFitDelegate>("UnityEngine.Camera::set_gateFit");
			Camera.GetGateFittedFieldOfViewDelegateField = IL2CPP.ResolveICall<Camera.GetGateFittedFieldOfViewDelegate>("UnityEngine.Camera::GetGateFittedFieldOfView");
			Camera.get_scaledPixelWidthDelegateField = IL2CPP.ResolveICall<Camera.get_scaledPixelWidthDelegate>("UnityEngine.Camera::get_scaledPixelWidth");
			Camera.get_scaledPixelHeightDelegateField = IL2CPP.ResolveICall<Camera.get_scaledPixelHeightDelegate>("UnityEngine.Camera::get_scaledPixelHeight");
			Camera.get_activeTextureDelegateField = IL2CPP.ResolveICall<Camera.get_activeTextureDelegate>("UnityEngine.Camera::get_activeTexture");
			Camera.set_targetDisplayDelegateField = IL2CPP.ResolveICall<Camera.set_targetDisplayDelegate>("UnityEngine.Camera::set_targetDisplay");
			Camera.GetCameraBufferWarningsDelegateField = IL2CPP.ResolveICall<Camera.GetCameraBufferWarningsDelegate>("UnityEngine.Camera::GetCameraBufferWarnings");
			Camera.get_useJitteredProjectionMatrixForTransparentRenderingDelegateField = IL2CPP.ResolveICall<Camera.get_useJitteredProjectionMatrixForTransparentRenderingDelegate>("UnityEngine.Camera::get_useJitteredProjectionMatrixForTransparentRendering");
			Camera.set_useJitteredProjectionMatrixForTransparentRenderingDelegateField = IL2CPP.ResolveICall<Camera.set_useJitteredProjectionMatrixForTransparentRenderingDelegate>("UnityEngine.Camera::set_useJitteredProjectionMatrixForTransparentRendering");
			Camera.FocalLengthToFieldOfViewDelegateField = IL2CPP.ResolveICall<Camera.FocalLengthToFieldOfViewDelegate>("UnityEngine.Camera::FocalLengthToFieldOfView");
			Camera.FieldOfViewToFocalLengthDelegateField = IL2CPP.ResolveICall<Camera.FieldOfViewToFocalLengthDelegate>("UnityEngine.Camera::FieldOfViewToFocalLength");
			Camera.HorizontalToVerticalFieldOfViewDelegateField = IL2CPP.ResolveICall<Camera.HorizontalToVerticalFieldOfViewDelegate>("UnityEngine.Camera::HorizontalToVerticalFieldOfView");
			Camera.VerticalToHorizontalFieldOfViewDelegateField = IL2CPP.ResolveICall<Camera.VerticalToHorizontalFieldOfViewDelegate>("UnityEngine.Camera::VerticalToHorizontalFieldOfView");
			Camera.get_stereoSeparationDelegateField = IL2CPP.ResolveICall<Camera.get_stereoSeparationDelegate>("UnityEngine.Camera::get_stereoSeparation");
			Camera.get_stereoConvergenceDelegateField = IL2CPP.ResolveICall<Camera.get_stereoConvergenceDelegate>("UnityEngine.Camera::get_stereoConvergence");
			Camera.set_stereoConvergenceDelegateField = IL2CPP.ResolveICall<Camera.set_stereoConvergenceDelegate>("UnityEngine.Camera::set_stereoConvergence");
			Camera.get_areVRStereoViewMatricesWithinSingleCullToleranceDelegateField = IL2CPP.ResolveICall<Camera.get_areVRStereoViewMatricesWithinSingleCullToleranceDelegate>("UnityEngine.Camera::get_areVRStereoViewMatricesWithinSingleCullTolerance");
			Camera.set_stereoTargetEyeDelegateField = IL2CPP.ResolveICall<Camera.set_stereoTargetEyeDelegate>("UnityEngine.Camera::set_stereoTargetEye");
			Camera.get_stereoActiveEyeDelegateField = IL2CPP.ResolveICall<Camera.get_stereoActiveEyeDelegate>("UnityEngine.Camera::get_stereoActiveEye");
			Camera.CopyStereoDeviceProjectionMatrixToNonJitteredDelegateField = IL2CPP.ResolveICall<Camera.CopyStereoDeviceProjectionMatrixToNonJitteredDelegate>("UnityEngine.Camera::CopyStereoDeviceProjectionMatrixToNonJittered");
			Camera.RenderWithShaderDelegateField = IL2CPP.ResolveICall<Camera.RenderWithShaderDelegate>("UnityEngine.Camera::RenderWithShader");
			Camera.RenderDontRestoreDelegateField = IL2CPP.ResolveICall<Camera.RenderDontRestoreDelegate>("UnityEngine.Camera::RenderDontRestore");
			Camera.SubmitRenderRequestsInternalDelegateField = IL2CPP.ResolveICall<Camera.SubmitRenderRequestsInternalDelegate>("UnityEngine.Camera::SubmitRenderRequestsInternal");
			Camera.CopyFromDelegateField = IL2CPP.ResolveICall<Camera.CopyFromDelegate>("UnityEngine.Camera::CopyFrom");
			Camera.get_commandBufferCountDelegateField = IL2CPP.ResolveICall<Camera.get_commandBufferCountDelegate>("UnityEngine.Camera::get_commandBufferCount");
			Camera.RemoveCommandBuffersDelegateField = IL2CPP.ResolveICall<Camera.RemoveCommandBuffersDelegate>("UnityEngine.Camera::RemoveCommandBuffers");
			Camera.RemoveAllCommandBuffersDelegateField = IL2CPP.ResolveICall<Camera.RemoveAllCommandBuffersDelegate>("UnityEngine.Camera::RemoveAllCommandBuffers");
			Camera.AddCommandBufferImplDelegateField = IL2CPP.ResolveICall<Camera.AddCommandBufferImplDelegate>("UnityEngine.Camera::AddCommandBufferImpl");
			Camera.AddCommandBufferAsyncImplDelegateField = IL2CPP.ResolveICall<Camera.AddCommandBufferAsyncImplDelegate>("UnityEngine.Camera::AddCommandBufferAsyncImpl");
			Camera.RemoveCommandBufferImplDelegateField = IL2CPP.ResolveICall<Camera.RemoveCommandBufferImplDelegate>("UnityEngine.Camera::RemoveCommandBufferImpl");
			Camera.GetCommandBuffersDelegateField = IL2CPP.ResolveICall<Camera.GetCommandBuffersDelegate>("UnityEngine.Camera::GetCommandBuffers");
			Camera.get_transparencySortAxis_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_transparencySortAxis_InjectedDelegate>("UnityEngine.Camera::get_transparencySortAxis_Injected");
			Camera.set_transparencySortAxis_InjectedDelegateField = IL2CPP.ResolveICall<Camera.set_transparencySortAxis_InjectedDelegate>("UnityEngine.Camera::set_transparencySortAxis_Injected");
			Camera.get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_velocity_InjectedDelegate>("UnityEngine.Camera::get_velocity_Injected");
			Camera.get_cullingMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_cullingMatrix_InjectedDelegate>("UnityEngine.Camera::get_cullingMatrix_Injected");
			Camera.set_cullingMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.set_cullingMatrix_InjectedDelegate>("UnityEngine.Camera::set_cullingMatrix_Injected");
			Camera.get_sensorSize_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_sensorSize_InjectedDelegate>("UnityEngine.Camera::get_sensorSize_Injected");
			Camera.set_sensorSize_InjectedDelegateField = IL2CPP.ResolveICall<Camera.set_sensorSize_InjectedDelegate>("UnityEngine.Camera::set_sensorSize_Injected");
			Camera.get_lensShift_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_lensShift_InjectedDelegate>("UnityEngine.Camera::get_lensShift_Injected");
			Camera.set_lensShift_InjectedDelegateField = IL2CPP.ResolveICall<Camera.set_lensShift_InjectedDelegate>("UnityEngine.Camera::set_lensShift_Injected");
			Camera.GetGateFittedLensShift_InjectedDelegateField = IL2CPP.ResolveICall<Camera.GetGateFittedLensShift_InjectedDelegate>("UnityEngine.Camera::GetGateFittedLensShift_Injected");
			Camera.GetLocalSpaceAim_InjectedDelegateField = IL2CPP.ResolveICall<Camera.GetLocalSpaceAim_InjectedDelegate>("UnityEngine.Camera::GetLocalSpaceAim_Injected");
			Camera.SetTargetBuffersImpl_InjectedDelegateField = IL2CPP.ResolveICall<Camera.SetTargetBuffersImpl_InjectedDelegate>("UnityEngine.Camera::SetTargetBuffersImpl_Injected");
			Camera.SetTargetBuffersMRTImpl_InjectedDelegateField = IL2CPP.ResolveICall<Camera.SetTargetBuffersMRTImpl_InjectedDelegate>("UnityEngine.Camera::SetTargetBuffersMRTImpl_Injected");
			Camera.get_nonJitteredProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_nonJitteredProjectionMatrix_InjectedDelegate>("UnityEngine.Camera::get_nonJitteredProjectionMatrix_Injected");
			Camera.set_nonJitteredProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.set_nonJitteredProjectionMatrix_InjectedDelegate>("UnityEngine.Camera::set_nonJitteredProjectionMatrix_Injected");
			Camera.get_previousViewProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_previousViewProjectionMatrix_InjectedDelegate>("UnityEngine.Camera::get_previousViewProjectionMatrix_Injected");
			Camera.CalculateObliqueMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.CalculateObliqueMatrix_InjectedDelegate>("UnityEngine.Camera::CalculateObliqueMatrix_Injected");
			Camera.ViewportToScreenPoint_InjectedDelegateField = IL2CPP.ResolveICall<Camera.ViewportToScreenPoint_InjectedDelegate>("UnityEngine.Camera::ViewportToScreenPoint_Injected");
			Camera.GetFrustumPlaneSizeAt_InjectedDelegateField = IL2CPP.ResolveICall<Camera.GetFrustumPlaneSizeAt_InjectedDelegate>("UnityEngine.Camera::GetFrustumPlaneSizeAt_Injected");
			Camera.ViewportPointToRay_InjectedDelegateField = IL2CPP.ResolveICall<Camera.ViewportPointToRay_InjectedDelegate>("UnityEngine.Camera::ViewportPointToRay_Injected");
			Camera.CalculateFrustumCornersInternal_InjectedDelegateField = IL2CPP.ResolveICall<Camera.CalculateFrustumCornersInternal_InjectedDelegate>("UnityEngine.Camera::CalculateFrustumCornersInternal_Injected");
			Camera.CalculateProjectionMatrixFromPhysicalPropertiesInternal_InjectedDelegateField = IL2CPP.ResolveICall<Camera.CalculateProjectionMatrixFromPhysicalPropertiesInternal_InjectedDelegate>("UnityEngine.Camera::CalculateProjectionMatrixFromPhysicalPropertiesInternal_Injected");
			Camera.get_scene_InjectedDelegateField = IL2CPP.ResolveICall<Camera.get_scene_InjectedDelegate>("UnityEngine.Camera::get_scene_Injected");
			Camera.set_scene_InjectedDelegateField = IL2CPP.ResolveICall<Camera.set_scene_InjectedDelegate>("UnityEngine.Camera::set_scene_Injected");
			Camera.GetStereoNonJitteredProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.GetStereoNonJitteredProjectionMatrix_InjectedDelegate>("UnityEngine.Camera::GetStereoNonJitteredProjectionMatrix_Injected");
			Camera.GetStereoViewMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.GetStereoViewMatrix_InjectedDelegate>("UnityEngine.Camera::GetStereoViewMatrix_Injected");
			Camera.GetStereoProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Camera.GetStereoProjectionMatrix_InjectedDelegate>("UnityEngine.Camera::GetStereoProjectionMatrix_Injected");
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000133D1 File Offset: 0x000115D1
		public Camera(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000133DC File Offset: 0x000115DC
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00013407 File Offset: 0x00011607
		public unsafe static Camera.CameraCallback onPreCull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Camera.NativeFieldInfoPtr_onPreCull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera.CameraCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Camera.NativeFieldInfoPtr_onPreCull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001341C File Offset: 0x0001161C
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00013447 File Offset: 0x00011647
		public unsafe static Camera.CameraCallback onPreRender
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Camera.NativeFieldInfoPtr_onPreRender, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera.CameraCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Camera.NativeFieldInfoPtr_onPreRender, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001345C File Offset: 0x0001165C
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x00013487 File Offset: 0x00011687
		public unsafe static Camera.CameraCallback onPostRender
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Camera.NativeFieldInfoPtr_onPostRender, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera.CameraCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Camera.NativeFieldInfoPtr_onPostRender, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001349C File Offset: 0x0001169C
		public void Reset()
		{
			Camera.ResetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x000134C4 File Offset: 0x000116C4
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x000134D6 File Offset: 0x000116D6
		public bool forceIntoRenderTexture
		{
			get
			{
				return Camera.get_forceIntoRenderTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_forceIntoRenderTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00013502 File Offset: 0x00011702
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00013514 File Offset: 0x00011714
		public TransparencySortMode transparencySortMode
		{
			get
			{
				return Camera.get_transparencySortModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_transparencySortModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001352C File Offset: 0x0001172C
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00013542 File Offset: 0x00011742
		public Vector3 transparencySortAxis
		{
			get
			{
				Vector3 vector;
				this.get_transparencySortAxis_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_transparencySortAxis_Injected(ref value);
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001354C File Offset: 0x0001174C
		public void ResetTransparencySortSettings()
		{
			Camera.ResetTransparencySortSettingsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001355E File Offset: 0x0001175E
		public void ResetAspect()
		{
			Camera.ResetAspectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00013570 File Offset: 0x00011770
		public Vector3 velocity
		{
			get
			{
				Vector3 vector;
				this.get_velocity_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001359C File Offset: 0x0001179C
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x000135AE File Offset: 0x000117AE
		public bool layerCullSpherical
		{
			get
			{
				return Camera.get_layerCullSphericalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_layerCullSphericalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x000135C4 File Offset: 0x000117C4
		public Material skyboxMaterial
		{
			get
			{
				IntPtr intPtr = Camera.get_skyboxMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000135F9 File Offset: 0x000117F9
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001360B File Offset: 0x0001180B
		public ulong overrideSceneCullingMask
		{
			get
			{
				return Camera.get_overrideSceneCullingMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_overrideSceneCullingMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00013621 File Offset: 0x00011821
		public ulong sceneCullingMask
		{
			get
			{
				return Camera.get_sceneCullingMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00013634 File Offset: 0x00011834
		public Il2CppStructArray<float> GetLayerCullDistances()
		{
			IntPtr intPtr = Camera.GetLayerCullDistancesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00013669 File Offset: 0x00011869
		public void SetLayerCullDistances(Il2CppStructArray<float> d)
		{
			Camera.SetLayerCullDistancesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(d));
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00013684 File Offset: 0x00011884
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0001369C File Offset: 0x0001189C
		public Il2CppStructArray<float> layerCullDistances
		{
			get
			{
				return this.GetLayerCullDistances();
			}
			set
			{
				bool flag = value.Length != 32;
				if (flag)
				{
					throw new UnityException("Array needs to contain exactly 32 floats for layerCullDistances.");
				}
				this.SetLayerCullDistances(value);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x000136CC File Offset: 0x000118CC
		public static int PreviewCullingLayer
		{
			get
			{
				return 31;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x000136F4 File Offset: 0x000118F4
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0001370A File Offset: 0x0001190A
		public Matrix4x4 cullingMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_cullingMatrix_Injected(out matrix4x);
				return matrix4x;
			}
			set
			{
				this.set_cullingMatrix_Injected(ref value);
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00013714 File Offset: 0x00011914
		public void ResetCullingMatrix()
		{
			Camera.ResetCullingMatrixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00013726 File Offset: 0x00011926
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00013738 File Offset: 0x00011938
		public bool clearStencilAfterLightingPass
		{
			get
			{
				return Camera.get_clearStencilAfterLightingPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_clearStencilAfterLightingPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001374E File Offset: 0x0001194E
		public void SetReplacementShader(Shader shader, string replacementTag)
		{
			Camera.SetReplacementShaderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(shader), IL2CPP.ManagedStringToIl2Cpp(replacementTag));
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00013772 File Offset: 0x00011972
		public void ResetReplacementShader()
		{
			Camera.ResetReplacementShaderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00013784 File Offset: 0x00011984
		public Camera.ProjectionMatrixMode projectionMatrixMode
		{
			get
			{
				return Camera.get_projectionMatrixModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x000137AC File Offset: 0x000119AC
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x000137C2 File Offset: 0x000119C2
		public Vector2 sensorSize
		{
			get
			{
				Vector2 vector;
				this.get_sensorSize_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_sensorSize_Injected(ref value);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x000137CC File Offset: 0x000119CC
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x000137E2 File Offset: 0x000119E2
		public Vector2 lensShift
		{
			get
			{
				Vector2 vector;
				this.get_lensShift_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_lensShift_Injected(ref value);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x000137EC File Offset: 0x000119EC
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x000137FE File Offset: 0x000119FE
		public float focalLength
		{
			get
			{
				return Camera.get_focalLengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_focalLengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00013814 File Offset: 0x00011A14
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x00013826 File Offset: 0x00011A26
		public Camera.GateFitMode gateFit
		{
			get
			{
				return Camera.get_gateFitDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_gateFitDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001383C File Offset: 0x00011A3C
		public float GetGateFittedFieldOfView()
		{
			return Camera.GetGateFittedFieldOfViewDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00013850 File Offset: 0x00011A50
		public Vector2 GetGateFittedLensShift()
		{
			Vector2 vector;
			this.GetGateFittedLensShift_Injected(out vector);
			return vector;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00013868 File Offset: 0x00011A68
		public Vector3 GetLocalSpaceAim()
		{
			Vector3 vector;
			this.GetLocalSpaceAim_Injected(out vector);
			return vector;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001387E File Offset: 0x00011A7E
		public int scaledPixelWidth
		{
			get
			{
				return Camera.get_scaledPixelWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00013890 File Offset: 0x00011A90
		public int scaledPixelHeight
		{
			get
			{
				return Camera.get_scaledPixelHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000138A4 File Offset: 0x00011AA4
		public RenderTexture activeTexture
		{
			get
			{
				IntPtr intPtr = Camera.get_activeTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000138EF File Offset: 0x00011AEF
		public void SetTargetBuffersImpl(RenderBuffer color, RenderBuffer depth)
		{
			this.SetTargetBuffersImpl_Injected(ref color, ref depth);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000138FB File Offset: 0x00011AFB
		public void SetTargetBuffers(RenderBuffer colorBuffer, RenderBuffer depthBuffer)
		{
			this.SetTargetBuffersImpl(colorBuffer, depthBuffer);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00013907 File Offset: 0x00011B07
		public void SetTargetBuffersMRTImpl(Il2CppStructArray<RenderBuffer> color, RenderBuffer depth)
		{
			this.SetTargetBuffersMRTImpl_Injected(color, ref depth);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00013912 File Offset: 0x00011B12
		public void SetTargetBuffers(Il2CppStructArray<RenderBuffer> colorBuffer, RenderBuffer depthBuffer)
		{
			this.SetTargetBuffersMRTImpl(colorBuffer, depthBuffer);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00013920 File Offset: 0x00011B20
		public Il2CppStringArray GetCameraBufferWarnings()
		{
			IntPtr intPtr = Camera.GetCameraBufferWarningsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00013958 File Offset: 0x00011B58
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0001396E File Offset: 0x00011B6E
		public Matrix4x4 nonJitteredProjectionMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_nonJitteredProjectionMatrix_Injected(out matrix4x);
				return matrix4x;
			}
			set
			{
				this.set_nonJitteredProjectionMatrix_Injected(ref value);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00013978 File Offset: 0x00011B78
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001398A File Offset: 0x00011B8A
		public bool useJitteredProjectionMatrixForTransparentRendering
		{
			get
			{
				return Camera.get_useJitteredProjectionMatrixForTransparentRenderingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_useJitteredProjectionMatrixForTransparentRenderingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000139A0 File Offset: 0x00011BA0
		public Matrix4x4 previousViewProjectionMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_previousViewProjectionMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000139B8 File Offset: 0x00011BB8
		public Matrix4x4 CalculateObliqueMatrix(Vector4 clipPlane)
		{
			Matrix4x4 matrix4x;
			this.CalculateObliqueMatrix_Injected(ref clipPlane, out matrix4x);
			return matrix4x;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000139D0 File Offset: 0x00011BD0
		public Vector3 ViewportToScreenPoint(Vector3 position)
		{
			Vector3 vector;
			this.ViewportToScreenPoint_Injected(ref position, out vector);
			return vector;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000139E8 File Offset: 0x00011BE8
		public Vector2 GetFrustumPlaneSizeAt(float distance)
		{
			Vector2 vector;
			this.GetFrustumPlaneSizeAt_Injected(distance, out vector);
			return vector;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00013A00 File Offset: 0x00011C00
		public Ray ViewportPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye)
		{
			Ray ray;
			this.ViewportPointToRay_Injected(ref pos, eye, out ray);
			return ray;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00013A1C File Offset: 0x00011C1C
		public Ray ViewportPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye)
		{
			return this.ViewportPointToRay(pos, eye);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00013A3C File Offset: 0x00011C3C
		public Ray ViewportPointToRay(Vector3 pos)
		{
			return this.ViewportPointToRay(pos, Camera.MonoOrStereoscopicEye.Mono);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00013A56 File Offset: 0x00011C56
		public void CalculateFrustumCornersInternal(Rect viewport, float z, Camera.MonoOrStereoscopicEye eye, [Out] Il2CppStructArray<Vector3> outCorners)
		{
			this.CalculateFrustumCornersInternal_Injected(ref viewport, z, eye, outCorners);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00013A64 File Offset: 0x00011C64
		public void CalculateFrustumCorners(Rect viewport, float z, Camera.MonoOrStereoscopicEye eye, Il2CppStructArray<Vector3> outCorners)
		{
			bool flag = outCorners == null;
			if (flag)
			{
				throw new ArgumentNullException("outCorners");
			}
			bool flag2 = outCorners.Length < 4;
			if (flag2)
			{
				throw new ArgumentException("outCorners minimum size is 4", "outCorners");
			}
			this.CalculateFrustumCornersInternal(viewport, z, eye, outCorners);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00013AAD File Offset: 0x00011CAD
		public static void CalculateProjectionMatrixFromPhysicalPropertiesInternal(out Matrix4x4 output, float focalLength, Vector2 sensorSize, Vector2 lensShift, float nearClip, float farClip, float gateAspect, Camera.GateFitMode gateFitMode)
		{
			Camera.CalculateProjectionMatrixFromPhysicalPropertiesInternal_Injected(out output, focalLength, ref sensorSize, ref lensShift, nearClip, farClip, gateAspect, gateFitMode);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00013AC2 File Offset: 0x00011CC2
		public static void CalculateProjectionMatrixFromPhysicalProperties(out Matrix4x4 output, float focalLength, Vector2 sensorSize, Vector2 lensShift, float nearClip, float farClip, [Optional] Camera.GateFitParameters gateFitParameters)
		{
			Camera.CalculateProjectionMatrixFromPhysicalPropertiesInternal(out output, focalLength, sensorSize, lensShift, nearClip, farClip, gateFitParameters.aspect, gateFitParameters.mode);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00013AE1 File Offset: 0x00011CE1
		public static float FocalLengthToFieldOfView(float focalLength, float sensorSize)
		{
			return Camera.FocalLengthToFieldOfViewDelegateField(focalLength, sensorSize);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00013AF5 File Offset: 0x00011CF5
		public static float FieldOfViewToFocalLength(float fieldOfView, float sensorSize)
		{
			return Camera.FieldOfViewToFocalLengthDelegateField(fieldOfView, sensorSize);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00013B09 File Offset: 0x00011D09
		public static float HorizontalToVerticalFieldOfView(float horizontalFieldOfView, float aspectRatio)
		{
			return Camera.HorizontalToVerticalFieldOfViewDelegateField(horizontalFieldOfView, aspectRatio);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00013B1D File Offset: 0x00011D1D
		public static float VerticalToHorizontalFieldOfView(float verticalFieldOfView, float aspectRatio)
		{
			return Camera.VerticalToHorizontalFieldOfViewDelegateField(verticalFieldOfView, aspectRatio);
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00013B34 File Offset: 0x00011D34
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x00013B4A File Offset: 0x00011D4A
		public UnityEngine.SceneManagement.Scene scene
		{
			get
			{
				UnityEngine.SceneManagement.Scene scene;
				this.get_scene_Injected(out scene);
				return scene;
			}
			set
			{
				this.set_scene_Injected(ref value);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00013B66 File Offset: 0x00011D66
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00013B78 File Offset: 0x00011D78
		public float stereoConvergence
		{
			get
			{
				return Camera.get_stereoConvergenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Camera.set_stereoConvergenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00013B8E File Offset: 0x00011D8E
		public bool areVRStereoViewMatricesWithinSingleCullTolerance
		{
			get
			{
				return Camera.get_areVRStereoViewMatricesWithinSingleCullToleranceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00013BB6 File Offset: 0x00011DB6
		public Camera.MonoOrStereoscopicEye stereoActiveEye
		{
			get
			{
				return Camera.get_stereoActiveEyeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00013BC8 File Offset: 0x00011DC8
		public Matrix4x4 GetStereoNonJitteredProjectionMatrix(Camera.StereoscopicEye eye)
		{
			Matrix4x4 matrix4x;
			this.GetStereoNonJitteredProjectionMatrix_Injected(eye, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00013BE0 File Offset: 0x00011DE0
		public Matrix4x4 GetStereoViewMatrix(Camera.StereoscopicEye eye)
		{
			Matrix4x4 matrix4x;
			this.GetStereoViewMatrix_Injected(eye, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00013BF7 File Offset: 0x00011DF7
		public void CopyStereoDeviceProjectionMatrixToNonJittered(Camera.StereoscopicEye eye)
		{
			Camera.CopyStereoDeviceProjectionMatrixToNonJitteredDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), eye);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00013C10 File Offset: 0x00011E10
		public Matrix4x4 GetStereoProjectionMatrix(Camera.StereoscopicEye eye)
		{
			Matrix4x4 matrix4x;
			this.GetStereoProjectionMatrix_Injected(eye, out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00013C28 File Offset: 0x00011E28
		public bool RenderToCubemap(Cubemap cubemap, int faceMask)
		{
			return this.RenderToCubemapImpl(cubemap, faceMask);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00013C44 File Offset: 0x00011E44
		public bool RenderToCubemap(Cubemap cubemap)
		{
			return this.RenderToCubemapImpl(cubemap, 63);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00013C60 File Offset: 0x00011E60
		public bool RenderToCubemap(RenderTexture cubemap)
		{
			return this.RenderToCubemapImpl(cubemap, 63);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00013C7B File Offset: 0x00011E7B
		public void RenderWithShader(Shader shader, string replacementTag)
		{
			Camera.RenderWithShaderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(shader), IL2CPP.ManagedStringToIl2Cpp(replacementTag));
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00013C9F File Offset: 0x00011E9F
		public void RenderDontRestore()
		{
			Camera.RenderDontRestoreDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00013CB4 File Offset: 0x00011EB4
		public void SubmitRenderRequests(List<Camera.RenderRequest> renderRequests)
		{
			bool flag = renderRequests == null || renderRequests.Count == 0;
			if (flag)
			{
				throw new ArgumentException("SubmitRenderRequests has been invoked with invalid renderRequests");
			}
			bool flag2 = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null;
			if (flag2)
			{
				Debug.LogWarning("Trying to invoke 'SubmitRenderRequests' when no SRP is set. A scriptable render pipeline is needed for this function call");
			}
			else
			{
				this.SubmitRenderRequestsInternal(renderRequests);
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00013D05 File Offset: 0x00011F05
		public void SubmitRenderRequestsInternal(Object requests)
		{
			Camera.SubmitRenderRequestsInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(requests));
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00013D20 File Offset: 0x00011F20
		public void CopyFrom(Camera other)
		{
			Camera.CopyFromDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(other));
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00013D3B File Offset: 0x00011F3B
		public int commandBufferCount
		{
			get
			{
				return Camera.get_commandBufferCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00013D4D File Offset: 0x00011F4D
		public void RemoveCommandBuffers(UnityEngine.Rendering.CameraEvent evt)
		{
			Camera.RemoveCommandBuffersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00013D63 File Offset: 0x00011F63
		public void RemoveAllCommandBuffers()
		{
			Camera.RemoveAllCommandBuffersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00013D75 File Offset: 0x00011F75
		public void AddCommandBufferImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer)
		{
			Camera.AddCommandBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00013D94 File Offset: 0x00011F94
		public void AddCommandBufferAsyncImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType)
		{
			Camera.AddCommandBufferAsyncImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt, IL2CPP.Il2CppObjectBaseToPtr(buffer), queueType);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00013DB7 File Offset: 0x00011FB7
		public void RemoveCommandBufferImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer)
		{
			Camera.RemoveCommandBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00013DD8 File Offset: 0x00011FD8
		public void AddCommandBuffer(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer)
		{
			bool flag = !UnityEngine.Rendering.CameraEventUtils.IsValid(evt);
			if (flag)
			{
				throw new ArgumentException(string.Format("Invalid CameraEvent value \"{0}\".", (int)evt), "evt");
			}
			bool flag2 = buffer == null;
			if (flag2)
			{
				throw new NullReferenceException("buffer is null");
			}
			this.AddCommandBufferImpl(evt, buffer);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00013E2C File Offset: 0x0001202C
		public void AddCommandBufferAsync(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType)
		{
			bool flag = !UnityEngine.Rendering.CameraEventUtils.IsValid(evt);
			if (flag)
			{
				throw new ArgumentException(string.Format("Invalid CameraEvent value \"{0}\".", (int)evt), "evt");
			}
			bool flag2 = buffer == null;
			if (flag2)
			{
				throw new NullReferenceException("buffer is null");
			}
			this.AddCommandBufferAsyncImpl(evt, buffer, queueType);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00013E80 File Offset: 0x00012080
		public void RemoveCommandBuffer(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer)
		{
			bool flag = !UnityEngine.Rendering.CameraEventUtils.IsValid(evt);
			if (flag)
			{
				throw new ArgumentException(string.Format("Invalid CameraEvent value \"{0}\".", (int)evt), "evt");
			}
			bool flag2 = buffer == null;
			if (flag2)
			{
				throw new NullReferenceException("buffer is null");
			}
			this.RemoveCommandBufferImpl(evt, buffer);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00013ED4 File Offset: 0x000120D4
		public Il2CppReferenceArray<UnityEngine.Rendering.CommandBuffer> GetCommandBuffers(UnityEngine.Rendering.CameraEvent evt)
		{
			IntPtr intPtr = Camera.GetCommandBuffersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UnityEngine.Rendering.CommandBuffer>>(intPtr2) : null;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0000854F File Offset: 0x0000674F
		public void OnlyUsedForTesting1()
		{
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0000854F File Offset: 0x0000674F
		public void OnlyUsedForTesting2()
		{
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00013F10 File Offset: 0x00012110
		public unsafe bool TryGetCullingParameters(out UnityEngine.Rendering.ScriptableCullingParameters cullingParameters)
		{
			return Camera.GetCullingParameters_Internal(this, false, out cullingParameters, sizeof(UnityEngine.Rendering.ScriptableCullingParameters));
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00013F30 File Offset: 0x00012130
		public void get_transparencySortAxis_Injected(out Vector3 ret)
		{
			Camera.get_transparencySortAxis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00013F46 File Offset: 0x00012146
		public void set_transparencySortAxis_Injected(ref Vector3 value)
		{
			Camera.set_transparencySortAxis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00013F5C File Offset: 0x0001215C
		public void get_velocity_Injected(out Vector3 ret)
		{
			Camera.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00013F72 File Offset: 0x00012172
		public void get_cullingMatrix_Injected(out Matrix4x4 ret)
		{
			Camera.get_cullingMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00013F88 File Offset: 0x00012188
		public void set_cullingMatrix_Injected(ref Matrix4x4 value)
		{
			Camera.set_cullingMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00013F9E File Offset: 0x0001219E
		public void get_sensorSize_Injected(out Vector2 ret)
		{
			Camera.get_sensorSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00013FB4 File Offset: 0x000121B4
		public void set_sensorSize_Injected(ref Vector2 value)
		{
			Camera.set_sensorSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00013FCA File Offset: 0x000121CA
		public void get_lensShift_Injected(out Vector2 ret)
		{
			Camera.get_lensShift_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00013FE0 File Offset: 0x000121E0
		public void set_lensShift_Injected(ref Vector2 value)
		{
			Camera.set_lensShift_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00013FF6 File Offset: 0x000121F6
		public void GetGateFittedLensShift_Injected(out Vector2 ret)
		{
			Camera.GetGateFittedLensShift_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001400C File Offset: 0x0001220C
		public void GetLocalSpaceAim_Injected(out Vector3 ret)
		{
			Camera.GetLocalSpaceAim_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00014022 File Offset: 0x00012222
		public void SetTargetBuffersImpl_Injected(ref RenderBuffer color, ref RenderBuffer depth)
		{
			Camera.SetTargetBuffersImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref color, ref depth);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001403C File Offset: 0x0001223C
		public void SetTargetBuffersMRTImpl_Injected(Il2CppStructArray<RenderBuffer> color, ref RenderBuffer depth)
		{
			Camera.SetTargetBuffersMRTImpl_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(color), ref depth);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001405B File Offset: 0x0001225B
		public void get_nonJitteredProjectionMatrix_Injected(out Matrix4x4 ret)
		{
			Camera.get_nonJitteredProjectionMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00014071 File Offset: 0x00012271
		public void set_nonJitteredProjectionMatrix_Injected(ref Matrix4x4 value)
		{
			Camera.set_nonJitteredProjectionMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00014087 File Offset: 0x00012287
		public void get_previousViewProjectionMatrix_Injected(out Matrix4x4 ret)
		{
			Camera.get_previousViewProjectionMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001409D File Offset: 0x0001229D
		public void CalculateObliqueMatrix_Injected(ref Vector4 clipPlane, out Matrix4x4 ret)
		{
			Camera.CalculateObliqueMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref clipPlane, out ret);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000140B7 File Offset: 0x000122B7
		public void ViewportToScreenPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
			Camera.ViewportToScreenPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, out ret);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x000140D1 File Offset: 0x000122D1
		public void GetFrustumPlaneSizeAt_Injected(float distance, out Vector2 ret)
		{
			Camera.GetFrustumPlaneSizeAt_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), distance, out ret);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000140EB File Offset: 0x000122EB
		public void ViewportPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret)
		{
			Camera.ViewportPointToRay_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref pos, eye, out ret);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00014109 File Offset: 0x00012309
		public void CalculateFrustumCornersInternal_Injected(ref Rect viewport, float z, Camera.MonoOrStereoscopicEye eye, [Out] Il2CppStructArray<Vector3> outCorners)
		{
			Camera.CalculateFrustumCornersInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref viewport, z, eye, IL2CPP.Il2CppObjectBaseToPtr(outCorners));
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00014130 File Offset: 0x00012330
		public static void CalculateProjectionMatrixFromPhysicalPropertiesInternal_Injected(out Matrix4x4 output, float focalLength, ref Vector2 sensorSize, ref Vector2 lensShift, float nearClip, float farClip, float gateAspect, Camera.GateFitMode gateFitMode)
		{
			Camera.CalculateProjectionMatrixFromPhysicalPropertiesInternal_InjectedDelegateField(out output, focalLength, ref sensorSize, ref lensShift, nearClip, farClip, gateAspect, gateFitMode);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00014167 File Offset: 0x00012367
		public void get_scene_Injected(out UnityEngine.SceneManagement.Scene ret)
		{
			Camera.get_scene_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001417D File Offset: 0x0001237D
		public void set_scene_Injected(ref UnityEngine.SceneManagement.Scene value)
		{
			Camera.set_scene_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00014193 File Offset: 0x00012393
		public void GetStereoNonJitteredProjectionMatrix_Injected(Camera.StereoscopicEye eye, out Matrix4x4 ret)
		{
			Camera.GetStereoNonJitteredProjectionMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), eye, out ret);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000141AD File Offset: 0x000123AD
		public void GetStereoViewMatrix_Injected(Camera.StereoscopicEye eye, out Matrix4x4 ret)
		{
			Camera.GetStereoViewMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), eye, out ret);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000141C7 File Offset: 0x000123C7
		public void GetStereoProjectionMatrix_Injected(Camera.StereoscopicEye eye, out Matrix4x4 ret)
		{
			Camera.GetStereoProjectionMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), eye, out ret);
		}

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr_onPreCull;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr_onPreRender;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_onPostRender;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_get_nearClipPlane_Public_get_Single_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_set_nearClipPlane_Public_set_Void_Single_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_get_farClipPlane_Public_get_Single_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_set_farClipPlane_Public_set_Void_Single_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_get_fieldOfView_Public_get_Single_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_set_fieldOfView_Public_set_Void_Single_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingPath_Public_get_RenderingPath_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_set_renderingPath_Public_set_Void_RenderingPath_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_get_actualRenderingPath_Public_get_RenderingPath_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_get_allowHDR_Public_get_Boolean_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_set_allowHDR_Public_set_Void_Boolean_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_get_allowMSAA_Public_get_Boolean_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_set_allowMSAA_Public_set_Void_Boolean_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_get_allowDynamicResolution_Public_get_Boolean_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_get_orthographicSize_Public_get_Single_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_set_orthographicSize_Public_set_Void_Single_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_get_orthographic_Public_get_Boolean_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_set_orthographic_Public_set_Void_Boolean_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_get_opaqueSortMode_Public_get_OpaqueSortMode_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_get_depth_Public_get_Single_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_set_depth_Public_set_Void_Single_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_get_aspect_Public_get_Single_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_set_aspect_Public_set_Void_Single_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingMask_Public_get_Int32_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_set_cullingMask_Public_set_Void_Int32_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_get_eventMask_Public_get_Int32_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraType_Public_get_CameraType_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_set_cameraType_Public_set_Void_CameraType_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_set_useOcclusionCulling_Public_set_Void_Boolean_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_get_backgroundColor_Public_get_Color_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_set_backgroundColor_Public_set_Void_Color_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_get_clearFlags_Public_get_CameraClearFlags_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_set_clearFlags_Public_set_Void_CameraClearFlags_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_get_depthTextureMode_Public_get_DepthTextureMode_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_set_depthTextureMode_Public_set_Void_DepthTextureMode_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_get_usePhysicalProperties_Public_get_Boolean_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_get_rect_Public_get_Rect_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_set_rect_Public_set_Void_Rect_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelRect_Public_get_Rect_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_set_pixelRect_Public_set_Void_Rect_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelWidth_Public_get_Int32_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelHeight_Public_get_Int32_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraToWorldMatrix_Public_get_Matrix4x4_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_get_worldToCameraMatrix_Public_get_Matrix4x4_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_set_worldToCameraMatrix_Public_set_Void_Matrix4x4_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_get_projectionMatrix_Public_get_Matrix4x4_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_set_projectionMatrix_Public_set_Void_Matrix4x4_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_ResetWorldToCameraMatrix_Public_Void_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_ResetProjectionMatrix_Public_Void_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_WorldToScreenPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_WorldToViewportPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_ViewportToWorldPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToWorldPoint_Public_Vector3_Vector3_MonoOrStereoscopicEye_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_WorldToScreenPoint_Public_Vector3_Vector3_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_WorldToViewportPoint_Public_Vector3_Vector3_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_ViewportToWorldPoint_Public_Vector3_Vector3_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToWorldPoint_Public_Vector3_Vector3_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToViewportPoint_Public_Vector3_Vector3_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToRay_Private_Ray_Vector2_MonoOrStereoscopicEye_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToRay_Public_Ray_Vector3_MonoOrStereoscopicEye_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToRay_Public_Ray_Vector3_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_get_main_Public_Static_get_Camera_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_get_current_Public_Static_get_Camera_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_get_stereoEnabled_Public_get_Boolean_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_set_stereoSeparation_Public_set_Void_Single_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_get_stereoTargetEye_Public_get_StereoTargetEyeMask_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_SetStereoProjectionMatrix_Public_Void_StereoscopicEye_Matrix4x4_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_ResetStereoProjectionMatrices_Public_Void_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_SetStereoViewMatrix_Public_Void_StereoscopicEye_Matrix4x4_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_ResetStereoViewMatrices_Public_Void_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_GetAllCamerasCount_Private_Static_Int32_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_GetAllCamerasImpl_Private_Static_Int32_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_get_allCamerasCount_Public_Static_get_Int32_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_get_allCameras_Public_Static_get_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_GetAllCameras_Public_Static_Int32_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_RenderToCubemapImpl_Private_Boolean_Texture_Int32_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_RenderToCubemap_Public_Boolean_RenderTexture_Int32_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_GetFilterMode_Private_Int32_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_get_sceneViewFilterMode_Public_get_SceneViewFilterMode_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_RenderToCubemapEyeImpl_Private_Boolean_RenderTexture_Int32_MonoOrStereoscopicEye_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_RenderToCubemap_Public_Boolean_RenderTexture_Int32_MonoOrStereoscopicEye_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Void_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_SetupCurrent_Public_Static_Void_Camera_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_FireOnPreCull_Private_Static_Void_Camera_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_FireOnPreRender_Private_Static_Void_Camera_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_FireOnPostRender_Private_Static_Void_Camera_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_TryGetCullingParameters_Public_Boolean_Boolean_byref_ScriptableCullingParameters_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_GetCullingParameters_Internal_Private_Static_Boolean_Camera_Boolean_byref_ScriptableCullingParameters_Int32_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_get_backgroundColor_Injected_Private_Void_byref_Color_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_set_backgroundColor_Injected_Private_Void_byref_Color_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_get_rect_Injected_Private_Void_byref_Rect_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_set_rect_Injected_Private_Void_byref_Rect_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelRect_Injected_Private_Void_byref_Rect_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_set_pixelRect_Injected_Private_Void_byref_Rect_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraToWorldMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_get_worldToCameraMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_set_worldToCameraMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_get_projectionMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_set_projectionMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_WorldToScreenPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_WorldToViewportPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_ViewportToWorldPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToWorldPoint_Injected_Private_Void_byref_Vector3_MonoOrStereoscopicEye_byref_Vector3_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToViewportPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_ScreenPointToRay_Injected_Private_Void_byref_Vector2_MonoOrStereoscopicEye_byref_Ray_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_SetStereoProjectionMatrix_Injected_Private_Void_StereoscopicEye_byref_Matrix4x4_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_SetStereoViewMatrix_Injected_Private_Void_StereoscopicEye_byref_Matrix4x4_0;

		// Token: 0x040003AA RID: 938
		private static readonly Camera.ResetDelegate ResetDelegateField;

		// Token: 0x040003AB RID: 939
		private static readonly Camera.set_allowDynamicResolutionDelegate set_allowDynamicResolutionDelegateField;

		// Token: 0x040003AC RID: 940
		private static readonly Camera.get_forceIntoRenderTextureDelegate get_forceIntoRenderTextureDelegateField;

		// Token: 0x040003AD RID: 941
		private static readonly Camera.set_forceIntoRenderTextureDelegate set_forceIntoRenderTextureDelegateField;

		// Token: 0x040003AE RID: 942
		private static readonly Camera.set_opaqueSortModeDelegate set_opaqueSortModeDelegateField;

		// Token: 0x040003AF RID: 943
		private static readonly Camera.get_transparencySortModeDelegate get_transparencySortModeDelegateField;

		// Token: 0x040003B0 RID: 944
		private static readonly Camera.set_transparencySortModeDelegate set_transparencySortModeDelegateField;

		// Token: 0x040003B1 RID: 945
		private static readonly Camera.ResetTransparencySortSettingsDelegate ResetTransparencySortSettingsDelegateField;

		// Token: 0x040003B2 RID: 946
		private static readonly Camera.ResetAspectDelegate ResetAspectDelegateField;

		// Token: 0x040003B3 RID: 947
		private static readonly Camera.set_eventMaskDelegate set_eventMaskDelegateField;

		// Token: 0x040003B4 RID: 948
		private static readonly Camera.get_layerCullSphericalDelegate get_layerCullSphericalDelegateField;

		// Token: 0x040003B5 RID: 949
		private static readonly Camera.set_layerCullSphericalDelegate set_layerCullSphericalDelegateField;

		// Token: 0x040003B6 RID: 950
		private static readonly Camera.get_skyboxMaterialDelegate get_skyboxMaterialDelegateField;

		// Token: 0x040003B7 RID: 951
		private static readonly Camera.get_overrideSceneCullingMaskDelegate get_overrideSceneCullingMaskDelegateField;

		// Token: 0x040003B8 RID: 952
		private static readonly Camera.set_overrideSceneCullingMaskDelegate set_overrideSceneCullingMaskDelegateField;

		// Token: 0x040003B9 RID: 953
		private static readonly Camera.get_sceneCullingMaskDelegate get_sceneCullingMaskDelegateField;

		// Token: 0x040003BA RID: 954
		private static readonly Camera.GetLayerCullDistancesDelegate GetLayerCullDistancesDelegateField;

		// Token: 0x040003BB RID: 955
		private static readonly Camera.SetLayerCullDistancesDelegate SetLayerCullDistancesDelegateField;

		// Token: 0x040003BC RID: 956
		private static readonly Camera.get_useOcclusionCullingDelegate get_useOcclusionCullingDelegateField;

		// Token: 0x040003BD RID: 957
		private static readonly Camera.ResetCullingMatrixDelegate ResetCullingMatrixDelegateField;

		// Token: 0x040003BE RID: 958
		private static readonly Camera.get_clearStencilAfterLightingPassDelegate get_clearStencilAfterLightingPassDelegateField;

		// Token: 0x040003BF RID: 959
		private static readonly Camera.set_clearStencilAfterLightingPassDelegate set_clearStencilAfterLightingPassDelegateField;

		// Token: 0x040003C0 RID: 960
		private static readonly Camera.SetReplacementShaderDelegate SetReplacementShaderDelegateField;

		// Token: 0x040003C1 RID: 961
		private static readonly Camera.ResetReplacementShaderDelegate ResetReplacementShaderDelegateField;

		// Token: 0x040003C2 RID: 962
		private static readonly Camera.get_projectionMatrixModeDelegate get_projectionMatrixModeDelegateField;

		// Token: 0x040003C3 RID: 963
		private static readonly Camera.set_usePhysicalPropertiesDelegate set_usePhysicalPropertiesDelegateField;

		// Token: 0x040003C4 RID: 964
		private static readonly Camera.get_focalLengthDelegate get_focalLengthDelegateField;

		// Token: 0x040003C5 RID: 965
		private static readonly Camera.set_focalLengthDelegate set_focalLengthDelegateField;

		// Token: 0x040003C6 RID: 966
		private static readonly Camera.get_gateFitDelegate get_gateFitDelegateField;

		// Token: 0x040003C7 RID: 967
		private static readonly Camera.set_gateFitDelegate set_gateFitDelegateField;

		// Token: 0x040003C8 RID: 968
		private static readonly Camera.GetGateFittedFieldOfViewDelegate GetGateFittedFieldOfViewDelegateField;

		// Token: 0x040003C9 RID: 969
		private static readonly Camera.get_scaledPixelWidthDelegate get_scaledPixelWidthDelegateField;

		// Token: 0x040003CA RID: 970
		private static readonly Camera.get_scaledPixelHeightDelegate get_scaledPixelHeightDelegateField;

		// Token: 0x040003CB RID: 971
		private static readonly Camera.get_activeTextureDelegate get_activeTextureDelegateField;

		// Token: 0x040003CC RID: 972
		private static readonly Camera.set_targetDisplayDelegate set_targetDisplayDelegateField;

		// Token: 0x040003CD RID: 973
		private static readonly Camera.GetCameraBufferWarningsDelegate GetCameraBufferWarningsDelegateField;

		// Token: 0x040003CE RID: 974
		private static readonly Camera.get_useJitteredProjectionMatrixForTransparentRenderingDelegate get_useJitteredProjectionMatrixForTransparentRenderingDelegateField;

		// Token: 0x040003CF RID: 975
		private static readonly Camera.set_useJitteredProjectionMatrixForTransparentRenderingDelegate set_useJitteredProjectionMatrixForTransparentRenderingDelegateField;

		// Token: 0x040003D0 RID: 976
		private static readonly Camera.FocalLengthToFieldOfViewDelegate FocalLengthToFieldOfViewDelegateField;

		// Token: 0x040003D1 RID: 977
		private static readonly Camera.FieldOfViewToFocalLengthDelegate FieldOfViewToFocalLengthDelegateField;

		// Token: 0x040003D2 RID: 978
		private static readonly Camera.HorizontalToVerticalFieldOfViewDelegate HorizontalToVerticalFieldOfViewDelegateField;

		// Token: 0x040003D3 RID: 979
		private static readonly Camera.VerticalToHorizontalFieldOfViewDelegate VerticalToHorizontalFieldOfViewDelegateField;

		// Token: 0x040003D4 RID: 980
		private static readonly Camera.get_stereoSeparationDelegate get_stereoSeparationDelegateField;

		// Token: 0x040003D5 RID: 981
		private static readonly Camera.get_stereoConvergenceDelegate get_stereoConvergenceDelegateField;

		// Token: 0x040003D6 RID: 982
		private static readonly Camera.set_stereoConvergenceDelegate set_stereoConvergenceDelegateField;

		// Token: 0x040003D7 RID: 983
		private static readonly Camera.get_areVRStereoViewMatricesWithinSingleCullToleranceDelegate get_areVRStereoViewMatricesWithinSingleCullToleranceDelegateField;

		// Token: 0x040003D8 RID: 984
		private static readonly Camera.set_stereoTargetEyeDelegate set_stereoTargetEyeDelegateField;

		// Token: 0x040003D9 RID: 985
		private static readonly Camera.get_stereoActiveEyeDelegate get_stereoActiveEyeDelegateField;

		// Token: 0x040003DA RID: 986
		private static readonly Camera.CopyStereoDeviceProjectionMatrixToNonJitteredDelegate CopyStereoDeviceProjectionMatrixToNonJitteredDelegateField;

		// Token: 0x040003DB RID: 987
		private static readonly Camera.RenderWithShaderDelegate RenderWithShaderDelegateField;

		// Token: 0x040003DC RID: 988
		private static readonly Camera.RenderDontRestoreDelegate RenderDontRestoreDelegateField;

		// Token: 0x040003DD RID: 989
		private static readonly Camera.SubmitRenderRequestsInternalDelegate SubmitRenderRequestsInternalDelegateField;

		// Token: 0x040003DE RID: 990
		private static readonly Camera.CopyFromDelegate CopyFromDelegateField;

		// Token: 0x040003DF RID: 991
		private static readonly Camera.get_commandBufferCountDelegate get_commandBufferCountDelegateField;

		// Token: 0x040003E0 RID: 992
		private static readonly Camera.RemoveCommandBuffersDelegate RemoveCommandBuffersDelegateField;

		// Token: 0x040003E1 RID: 993
		private static readonly Camera.RemoveAllCommandBuffersDelegate RemoveAllCommandBuffersDelegateField;

		// Token: 0x040003E2 RID: 994
		private static readonly Camera.AddCommandBufferImplDelegate AddCommandBufferImplDelegateField;

		// Token: 0x040003E3 RID: 995
		private static readonly Camera.AddCommandBufferAsyncImplDelegate AddCommandBufferAsyncImplDelegateField;

		// Token: 0x040003E4 RID: 996
		private static readonly Camera.RemoveCommandBufferImplDelegate RemoveCommandBufferImplDelegateField;

		// Token: 0x040003E5 RID: 997
		private static readonly Camera.GetCommandBuffersDelegate GetCommandBuffersDelegateField;

		// Token: 0x040003E6 RID: 998
		private static readonly Camera.get_transparencySortAxis_InjectedDelegate get_transparencySortAxis_InjectedDelegateField;

		// Token: 0x040003E7 RID: 999
		private static readonly Camera.set_transparencySortAxis_InjectedDelegate set_transparencySortAxis_InjectedDelegateField;

		// Token: 0x040003E8 RID: 1000
		private static readonly Camera.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField;

		// Token: 0x040003E9 RID: 1001
		private static readonly Camera.get_cullingMatrix_InjectedDelegate get_cullingMatrix_InjectedDelegateField;

		// Token: 0x040003EA RID: 1002
		private static readonly Camera.set_cullingMatrix_InjectedDelegate set_cullingMatrix_InjectedDelegateField;

		// Token: 0x040003EB RID: 1003
		private static readonly Camera.get_sensorSize_InjectedDelegate get_sensorSize_InjectedDelegateField;

		// Token: 0x040003EC RID: 1004
		private static readonly Camera.set_sensorSize_InjectedDelegate set_sensorSize_InjectedDelegateField;

		// Token: 0x040003ED RID: 1005
		private static readonly Camera.get_lensShift_InjectedDelegate get_lensShift_InjectedDelegateField;

		// Token: 0x040003EE RID: 1006
		private static readonly Camera.set_lensShift_InjectedDelegate set_lensShift_InjectedDelegateField;

		// Token: 0x040003EF RID: 1007
		private static readonly Camera.GetGateFittedLensShift_InjectedDelegate GetGateFittedLensShift_InjectedDelegateField;

		// Token: 0x040003F0 RID: 1008
		private static readonly Camera.GetLocalSpaceAim_InjectedDelegate GetLocalSpaceAim_InjectedDelegateField;

		// Token: 0x040003F1 RID: 1009
		private static readonly Camera.SetTargetBuffersImpl_InjectedDelegate SetTargetBuffersImpl_InjectedDelegateField;

		// Token: 0x040003F2 RID: 1010
		private static readonly Camera.SetTargetBuffersMRTImpl_InjectedDelegate SetTargetBuffersMRTImpl_InjectedDelegateField;

		// Token: 0x040003F3 RID: 1011
		private static readonly Camera.get_nonJitteredProjectionMatrix_InjectedDelegate get_nonJitteredProjectionMatrix_InjectedDelegateField;

		// Token: 0x040003F4 RID: 1012
		private static readonly Camera.set_nonJitteredProjectionMatrix_InjectedDelegate set_nonJitteredProjectionMatrix_InjectedDelegateField;

		// Token: 0x040003F5 RID: 1013
		private static readonly Camera.get_previousViewProjectionMatrix_InjectedDelegate get_previousViewProjectionMatrix_InjectedDelegateField;

		// Token: 0x040003F6 RID: 1014
		private static readonly Camera.CalculateObliqueMatrix_InjectedDelegate CalculateObliqueMatrix_InjectedDelegateField;

		// Token: 0x040003F7 RID: 1015
		private static readonly Camera.ViewportToScreenPoint_InjectedDelegate ViewportToScreenPoint_InjectedDelegateField;

		// Token: 0x040003F8 RID: 1016
		private static readonly Camera.GetFrustumPlaneSizeAt_InjectedDelegate GetFrustumPlaneSizeAt_InjectedDelegateField;

		// Token: 0x040003F9 RID: 1017
		private static readonly Camera.ViewportPointToRay_InjectedDelegate ViewportPointToRay_InjectedDelegateField;

		// Token: 0x040003FA RID: 1018
		private static readonly Camera.CalculateFrustumCornersInternal_InjectedDelegate CalculateFrustumCornersInternal_InjectedDelegateField;

		// Token: 0x040003FB RID: 1019
		private static readonly Camera.CalculateProjectionMatrixFromPhysicalPropertiesInternal_InjectedDelegate CalculateProjectionMatrixFromPhysicalPropertiesInternal_InjectedDelegateField;

		// Token: 0x040003FC RID: 1020
		private static readonly Camera.get_scene_InjectedDelegate get_scene_InjectedDelegateField;

		// Token: 0x040003FD RID: 1021
		private static readonly Camera.set_scene_InjectedDelegate set_scene_InjectedDelegateField;

		// Token: 0x040003FE RID: 1022
		private static readonly Camera.GetStereoNonJitteredProjectionMatrix_InjectedDelegate GetStereoNonJitteredProjectionMatrix_InjectedDelegateField;

		// Token: 0x040003FF RID: 1023
		private static readonly Camera.GetStereoViewMatrix_InjectedDelegate GetStereoViewMatrix_InjectedDelegateField;

		// Token: 0x04000400 RID: 1024
		private static readonly Camera.GetStereoProjectionMatrix_InjectedDelegate GetStereoProjectionMatrix_InjectedDelegateField;

		// Token: 0x020000FC RID: 252
		public enum StereoscopicEye
		{
			// Token: 0x04000402 RID: 1026
			Left,
			// Token: 0x04000403 RID: 1027
			Right
		}

		// Token: 0x020000FD RID: 253
		public enum MonoOrStereoscopicEye
		{
			// Token: 0x04000405 RID: 1029
			Left,
			// Token: 0x04000406 RID: 1030
			Right,
			// Token: 0x04000407 RID: 1031
			Mono
		}

		// Token: 0x020000FE RID: 254
		public enum SceneViewFilterMode
		{
			// Token: 0x04000409 RID: 1033
			Off,
			// Token: 0x0400040A RID: 1034
			ShowFiltered
		}

		// Token: 0x020000FF RID: 255
		public enum RenderRequestMode
		{
			// Token: 0x0400040C RID: 1036
			None,
			// Token: 0x0400040D RID: 1037
			ObjectId,
			// Token: 0x0400040E RID: 1038
			Depth,
			// Token: 0x0400040F RID: 1039
			VertexNormal,
			// Token: 0x04000410 RID: 1040
			WorldPosition,
			// Token: 0x04000411 RID: 1041
			EntityId,
			// Token: 0x04000412 RID: 1042
			BaseColor,
			// Token: 0x04000413 RID: 1043
			SpecularColor,
			// Token: 0x04000414 RID: 1044
			Metallic,
			// Token: 0x04000415 RID: 1045
			Emission,
			// Token: 0x04000416 RID: 1046
			Normal,
			// Token: 0x04000417 RID: 1047
			Smoothness,
			// Token: 0x04000418 RID: 1048
			Occlusion,
			// Token: 0x04000419 RID: 1049
			DiffuseColor
		}

		// Token: 0x02000100 RID: 256
		public enum RenderRequestOutputSpace
		{
			// Token: 0x0400041B RID: 1051
			ScreenSpace = -1,
			// Token: 0x0400041C RID: 1052
			UV0,
			// Token: 0x0400041D RID: 1053
			UV1,
			// Token: 0x0400041E RID: 1054
			UV2,
			// Token: 0x0400041F RID: 1055
			UV3,
			// Token: 0x04000420 RID: 1056
			UV4,
			// Token: 0x04000421 RID: 1057
			UV5,
			// Token: 0x04000422 RID: 1058
			UV6,
			// Token: 0x04000423 RID: 1059
			UV7,
			// Token: 0x04000424 RID: 1060
			UV8
		}

		// Token: 0x02000101 RID: 257
		public sealed class RenderRequest : ValueType
		{
			// Token: 0x06000584 RID: 1412 RVA: 0x000141E4 File Offset: 0x000123E4
			// Note: this type is marked as 'beforefieldinit'.
			static RenderRequest()
			{
				Il2CppClassPointerStore<Camera.RenderRequest>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Camera>.NativeClassPtr, "RenderRequest");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Camera.RenderRequest>.NativeClassPtr);
				Camera.RenderRequest.NativeFieldInfoPtr_m_CameraRenderMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Camera.RenderRequest>.NativeClassPtr, "m_CameraRenderMode");
				Camera.RenderRequest.NativeFieldInfoPtr_m_ResultRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Camera.RenderRequest>.NativeClassPtr, "m_ResultRT");
				Camera.RenderRequest.NativeFieldInfoPtr_m_OutputSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Camera.RenderRequest>.NativeClassPtr, "m_OutputSpace");
			}

			// Token: 0x06000585 RID: 1413 RVA: 0x00004B12 File Offset: 0x00002D12
			public RenderRequest(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000586 RID: 1414 RVA: 0x0001424B File Offset: 0x0001244B
			public RenderRequest()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Camera.RenderRequest>.NativeClassPtr))
			{
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x06000587 RID: 1415 RVA: 0x00014260 File Offset: 0x00012460
			// (set) Token: 0x06000588 RID: 1416 RVA: 0x00014288 File Offset: 0x00012488
			public unsafe Camera.RenderRequestMode m_CameraRenderMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Camera.RenderRequest.NativeFieldInfoPtr_m_CameraRenderMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Camera.RenderRequest.NativeFieldInfoPtr_m_CameraRenderMode)) = value;
				}
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x06000589 RID: 1417 RVA: 0x000142AC File Offset: 0x000124AC
			// (set) Token: 0x0600058A RID: 1418 RVA: 0x000142E0 File Offset: 0x000124E0
			public unsafe RenderTexture m_ResultRT
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Camera.RenderRequest.NativeFieldInfoPtr_m_ResultRT);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Camera.RenderRequest.NativeFieldInfoPtr_m_ResultRT), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x0600058B RID: 1419 RVA: 0x00014308 File Offset: 0x00012508
			// (set) Token: 0x0600058C RID: 1420 RVA: 0x00014330 File Offset: 0x00012530
			public unsafe Camera.RenderRequestOutputSpace m_OutputSpace
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Camera.RenderRequest.NativeFieldInfoPtr_m_OutputSpace);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Camera.RenderRequest.NativeFieldInfoPtr_m_OutputSpace)) = value;
				}
			}

			// Token: 0x04000425 RID: 1061
			private static readonly IntPtr NativeFieldInfoPtr_m_CameraRenderMode;

			// Token: 0x04000426 RID: 1062
			private static readonly IntPtr NativeFieldInfoPtr_m_ResultRT;

			// Token: 0x04000427 RID: 1063
			private static readonly IntPtr NativeFieldInfoPtr_m_OutputSpace;
		}

		// Token: 0x02000102 RID: 258
		public sealed class CameraCallback : MulticastDelegate
		{
			// Token: 0x0600058D RID: 1421 RVA: 0x00014354 File Offset: 0x00012554
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CameraCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Camera.CameraCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.CameraCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600058E RID: 1422 RVA: 0x000143CC File Offset: 0x000125CC
			[CallerCount(0)]
			public unsafe void Invoke(Camera cam)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Camera.CameraCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600058F RID: 1423 RVA: 0x00014425 File Offset: 0x00012625
			// Note: this type is marked as 'beforefieldinit'.
			static CameraCallback()
			{
				Il2CppClassPointerStore<Camera.CameraCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Camera>.NativeClassPtr, "CameraCallback");
				Camera.CameraCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera.CameraCallback>.NativeClassPtr, 100663710);
				Camera.CameraCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Camera.CameraCallback>.NativeClassPtr, 100663711);
			}

			// Token: 0x06000590 RID: 1424 RVA: 0x00004D24 File Offset: 0x00002F24
			public CameraCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000591 RID: 1425 RVA: 0x00014463 File Offset: 0x00012663
			public static implicit operator Camera.CameraCallback(Action<Camera> A_0)
			{
				return DelegateSupport.ConvertDelegate<Camera.CameraCallback>(A_0);
			}

			// Token: 0x06000592 RID: 1426 RVA: 0x0001446B File Offset: 0x0001266B
			public static Camera.CameraCallback operator +(Camera.CameraCallback A_0, Camera.CameraCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Camera.CameraCallback>();
			}

			// Token: 0x06000593 RID: 1427 RVA: 0x00014479 File Offset: 0x00012679
			public static Camera.CameraCallback operator -(Camera.CameraCallback A_0, Camera.CameraCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Camera.CameraCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000428 RID: 1064
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000429 RID: 1065
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Camera_0;
		}

		// Token: 0x02000103 RID: 259
		public enum ProjectionMatrixMode
		{
			// Token: 0x0400042B RID: 1067
			Explicit,
			// Token: 0x0400042C RID: 1068
			Implicit,
			// Token: 0x0400042D RID: 1069
			PhysicalPropertiesBased
		}

		// Token: 0x02000104 RID: 260
		public enum GateFitMode
		{
			// Token: 0x0400042F RID: 1071
			Vertical = 1,
			// Token: 0x04000430 RID: 1072
			Horizontal,
			// Token: 0x04000431 RID: 1073
			Fill,
			// Token: 0x04000432 RID: 1074
			Overscan,
			// Token: 0x04000433 RID: 1075
			None = 0
		}

		// Token: 0x02000105 RID: 261
		public enum FieldOfViewAxis
		{
			// Token: 0x04000435 RID: 1077
			Vertical,
			// Token: 0x04000436 RID: 1078
			Horizontal
		}

		// Token: 0x02000106 RID: 262
		public struct GateFitParameters
		{
		}

		// Token: 0x02000107 RID: 263
		// (Invoke) Token: 0x06000595 RID: 1429
		private delegate void ResetDelegate(IntPtr @this);

		// Token: 0x02000108 RID: 264
		// (Invoke) Token: 0x06000597 RID: 1431
		private delegate void set_allowDynamicResolutionDelegate(IntPtr @this, bool value);

		// Token: 0x02000109 RID: 265
		// (Invoke) Token: 0x06000599 RID: 1433
		private delegate bool get_forceIntoRenderTextureDelegate(IntPtr @this);

		// Token: 0x0200010A RID: 266
		// (Invoke) Token: 0x0600059B RID: 1435
		private delegate void set_forceIntoRenderTextureDelegate(IntPtr @this, bool value);

		// Token: 0x0200010B RID: 267
		// (Invoke) Token: 0x0600059D RID: 1437
		private delegate void set_opaqueSortModeDelegate(IntPtr @this, UnityEngine.Rendering.OpaqueSortMode value);

		// Token: 0x0200010C RID: 268
		// (Invoke) Token: 0x0600059F RID: 1439
		private delegate TransparencySortMode get_transparencySortModeDelegate(IntPtr @this);

		// Token: 0x0200010D RID: 269
		// (Invoke) Token: 0x060005A1 RID: 1441
		private delegate void set_transparencySortModeDelegate(IntPtr @this, TransparencySortMode value);

		// Token: 0x0200010E RID: 270
		// (Invoke) Token: 0x060005A3 RID: 1443
		private delegate void ResetTransparencySortSettingsDelegate(IntPtr @this);

		// Token: 0x0200010F RID: 271
		// (Invoke) Token: 0x060005A5 RID: 1445
		private delegate void ResetAspectDelegate(IntPtr @this);

		// Token: 0x02000110 RID: 272
		// (Invoke) Token: 0x060005A7 RID: 1447
		private delegate void set_eventMaskDelegate(IntPtr @this, int value);

		// Token: 0x02000111 RID: 273
		// (Invoke) Token: 0x060005A9 RID: 1449
		private delegate bool get_layerCullSphericalDelegate(IntPtr @this);

		// Token: 0x02000112 RID: 274
		// (Invoke) Token: 0x060005AB RID: 1451
		private delegate void set_layerCullSphericalDelegate(IntPtr @this, bool value);

		// Token: 0x02000113 RID: 275
		// (Invoke) Token: 0x060005AD RID: 1453
		private delegate IntPtr get_skyboxMaterialDelegate(IntPtr @this);

		// Token: 0x02000114 RID: 276
		// (Invoke) Token: 0x060005AF RID: 1455
		private delegate ulong get_overrideSceneCullingMaskDelegate(IntPtr @this);

		// Token: 0x02000115 RID: 277
		// (Invoke) Token: 0x060005B1 RID: 1457
		private delegate void set_overrideSceneCullingMaskDelegate(IntPtr @this, ulong value);

		// Token: 0x02000116 RID: 278
		// (Invoke) Token: 0x060005B3 RID: 1459
		private delegate ulong get_sceneCullingMaskDelegate(IntPtr @this);

		// Token: 0x02000117 RID: 279
		// (Invoke) Token: 0x060005B5 RID: 1461
		private delegate IntPtr GetLayerCullDistancesDelegate(IntPtr @this);

		// Token: 0x02000118 RID: 280
		// (Invoke) Token: 0x060005B7 RID: 1463
		private delegate void SetLayerCullDistancesDelegate(IntPtr @this, IntPtr d);

		// Token: 0x02000119 RID: 281
		// (Invoke) Token: 0x060005B9 RID: 1465
		private delegate bool get_useOcclusionCullingDelegate(IntPtr @this);

		// Token: 0x0200011A RID: 282
		// (Invoke) Token: 0x060005BB RID: 1467
		private delegate void ResetCullingMatrixDelegate(IntPtr @this);

		// Token: 0x0200011B RID: 283
		// (Invoke) Token: 0x060005BD RID: 1469
		private delegate bool get_clearStencilAfterLightingPassDelegate(IntPtr @this);

		// Token: 0x0200011C RID: 284
		// (Invoke) Token: 0x060005BF RID: 1471
		private delegate void set_clearStencilAfterLightingPassDelegate(IntPtr @this, bool value);

		// Token: 0x0200011D RID: 285
		// (Invoke) Token: 0x060005C1 RID: 1473
		private delegate void SetReplacementShaderDelegate(IntPtr @this, IntPtr shader, IntPtr replacementTag);

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x060005C3 RID: 1475
		private delegate void ResetReplacementShaderDelegate(IntPtr @this);

		// Token: 0x0200011F RID: 287
		// (Invoke) Token: 0x060005C5 RID: 1477
		private delegate Camera.ProjectionMatrixMode get_projectionMatrixModeDelegate(IntPtr @this);

		// Token: 0x02000120 RID: 288
		// (Invoke) Token: 0x060005C7 RID: 1479
		private delegate void set_usePhysicalPropertiesDelegate(IntPtr @this, bool value);

		// Token: 0x02000121 RID: 289
		// (Invoke) Token: 0x060005C9 RID: 1481
		private delegate float get_focalLengthDelegate(IntPtr @this);

		// Token: 0x02000122 RID: 290
		// (Invoke) Token: 0x060005CB RID: 1483
		private delegate void set_focalLengthDelegate(IntPtr @this, float value);

		// Token: 0x02000123 RID: 291
		// (Invoke) Token: 0x060005CD RID: 1485
		private delegate Camera.GateFitMode get_gateFitDelegate(IntPtr @this);

		// Token: 0x02000124 RID: 292
		// (Invoke) Token: 0x060005CF RID: 1487
		private delegate void set_gateFitDelegate(IntPtr @this, Camera.GateFitMode value);

		// Token: 0x02000125 RID: 293
		// (Invoke) Token: 0x060005D1 RID: 1489
		private delegate float GetGateFittedFieldOfViewDelegate(IntPtr @this);

		// Token: 0x02000126 RID: 294
		// (Invoke) Token: 0x060005D3 RID: 1491
		private delegate int get_scaledPixelWidthDelegate(IntPtr @this);

		// Token: 0x02000127 RID: 295
		// (Invoke) Token: 0x060005D5 RID: 1493
		private delegate int get_scaledPixelHeightDelegate(IntPtr @this);

		// Token: 0x02000128 RID: 296
		// (Invoke) Token: 0x060005D7 RID: 1495
		private delegate IntPtr get_activeTextureDelegate(IntPtr @this);

		// Token: 0x02000129 RID: 297
		// (Invoke) Token: 0x060005D9 RID: 1497
		private delegate void set_targetDisplayDelegate(IntPtr @this, int value);

		// Token: 0x0200012A RID: 298
		// (Invoke) Token: 0x060005DB RID: 1499
		private delegate IntPtr GetCameraBufferWarningsDelegate(IntPtr @this);

		// Token: 0x0200012B RID: 299
		// (Invoke) Token: 0x060005DD RID: 1501
		private delegate bool get_useJitteredProjectionMatrixForTransparentRenderingDelegate(IntPtr @this);

		// Token: 0x0200012C RID: 300
		// (Invoke) Token: 0x060005DF RID: 1503
		private delegate void set_useJitteredProjectionMatrixForTransparentRenderingDelegate(IntPtr @this, bool value);

		// Token: 0x0200012D RID: 301
		// (Invoke) Token: 0x060005E1 RID: 1505
		private delegate float FocalLengthToFieldOfViewDelegate(float focalLength, float sensorSize);

		// Token: 0x0200012E RID: 302
		// (Invoke) Token: 0x060005E3 RID: 1507
		private delegate float FieldOfViewToFocalLengthDelegate(float fieldOfView, float sensorSize);

		// Token: 0x0200012F RID: 303
		// (Invoke) Token: 0x060005E5 RID: 1509
		private delegate float HorizontalToVerticalFieldOfViewDelegate(float horizontalFieldOfView, float aspectRatio);

		// Token: 0x02000130 RID: 304
		// (Invoke) Token: 0x060005E7 RID: 1511
		private delegate float VerticalToHorizontalFieldOfViewDelegate(float verticalFieldOfView, float aspectRatio);

		// Token: 0x02000131 RID: 305
		// (Invoke) Token: 0x060005E9 RID: 1513
		private delegate float get_stereoSeparationDelegate(IntPtr @this);

		// Token: 0x02000132 RID: 306
		// (Invoke) Token: 0x060005EB RID: 1515
		private delegate float get_stereoConvergenceDelegate(IntPtr @this);

		// Token: 0x02000133 RID: 307
		// (Invoke) Token: 0x060005ED RID: 1517
		private delegate void set_stereoConvergenceDelegate(IntPtr @this, float value);

		// Token: 0x02000134 RID: 308
		// (Invoke) Token: 0x060005EF RID: 1519
		private delegate bool get_areVRStereoViewMatricesWithinSingleCullToleranceDelegate(IntPtr @this);

		// Token: 0x02000135 RID: 309
		// (Invoke) Token: 0x060005F1 RID: 1521
		private delegate void set_stereoTargetEyeDelegate(IntPtr @this, StereoTargetEyeMask value);

		// Token: 0x02000136 RID: 310
		// (Invoke) Token: 0x060005F3 RID: 1523
		private delegate Camera.MonoOrStereoscopicEye get_stereoActiveEyeDelegate(IntPtr @this);

		// Token: 0x02000137 RID: 311
		// (Invoke) Token: 0x060005F5 RID: 1525
		private delegate void CopyStereoDeviceProjectionMatrixToNonJitteredDelegate(IntPtr @this, Camera.StereoscopicEye eye);

		// Token: 0x02000138 RID: 312
		// (Invoke) Token: 0x060005F7 RID: 1527
		private delegate void RenderWithShaderDelegate(IntPtr @this, IntPtr shader, IntPtr replacementTag);

		// Token: 0x02000139 RID: 313
		// (Invoke) Token: 0x060005F9 RID: 1529
		private delegate void RenderDontRestoreDelegate(IntPtr @this);

		// Token: 0x0200013A RID: 314
		// (Invoke) Token: 0x060005FB RID: 1531
		private delegate void SubmitRenderRequestsInternalDelegate(IntPtr @this, IntPtr requests);

		// Token: 0x0200013B RID: 315
		// (Invoke) Token: 0x060005FD RID: 1533
		private delegate void CopyFromDelegate(IntPtr @this, IntPtr other);

		// Token: 0x0200013C RID: 316
		// (Invoke) Token: 0x060005FF RID: 1535
		private delegate int get_commandBufferCountDelegate(IntPtr @this);

		// Token: 0x0200013D RID: 317
		// (Invoke) Token: 0x06000601 RID: 1537
		private delegate void RemoveCommandBuffersDelegate(IntPtr @this, UnityEngine.Rendering.CameraEvent evt);

		// Token: 0x0200013E RID: 318
		// (Invoke) Token: 0x06000603 RID: 1539
		private delegate void RemoveAllCommandBuffersDelegate(IntPtr @this);

		// Token: 0x0200013F RID: 319
		// (Invoke) Token: 0x06000605 RID: 1541
		private delegate void AddCommandBufferImplDelegate(IntPtr @this, UnityEngine.Rendering.CameraEvent evt, IntPtr buffer);

		// Token: 0x02000140 RID: 320
		// (Invoke) Token: 0x06000607 RID: 1543
		private delegate void AddCommandBufferAsyncImplDelegate(IntPtr @this, UnityEngine.Rendering.CameraEvent evt, IntPtr buffer, UnityEngine.Rendering.ComputeQueueType queueType);

		// Token: 0x02000141 RID: 321
		// (Invoke) Token: 0x06000609 RID: 1545
		private delegate void RemoveCommandBufferImplDelegate(IntPtr @this, UnityEngine.Rendering.CameraEvent evt, IntPtr buffer);

		// Token: 0x02000142 RID: 322
		// (Invoke) Token: 0x0600060B RID: 1547
		private delegate IntPtr GetCommandBuffersDelegate(IntPtr @this, UnityEngine.Rendering.CameraEvent evt);

		// Token: 0x02000143 RID: 323
		// (Invoke) Token: 0x0600060D RID: 1549
		private delegate void get_transparencySortAxis_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000144 RID: 324
		// (Invoke) Token: 0x0600060F RID: 1551
		private delegate void set_transparencySortAxis_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000145 RID: 325
		// (Invoke) Token: 0x06000611 RID: 1553
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000146 RID: 326
		// (Invoke) Token: 0x06000613 RID: 1555
		private delegate void get_cullingMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000147 RID: 327
		// (Invoke) Token: 0x06000615 RID: 1557
		private delegate void set_cullingMatrix_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000148 RID: 328
		// (Invoke) Token: 0x06000617 RID: 1559
		private delegate void get_sensorSize_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000149 RID: 329
		// (Invoke) Token: 0x06000619 RID: 1561
		private delegate void set_sensorSize_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200014A RID: 330
		// (Invoke) Token: 0x0600061B RID: 1563
		private delegate void get_lensShift_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200014B RID: 331
		// (Invoke) Token: 0x0600061D RID: 1565
		private delegate void set_lensShift_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200014C RID: 332
		// (Invoke) Token: 0x0600061F RID: 1567
		private delegate void GetGateFittedLensShift_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200014D RID: 333
		// (Invoke) Token: 0x06000621 RID: 1569
		private delegate void GetLocalSpaceAim_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200014E RID: 334
		// (Invoke) Token: 0x06000623 RID: 1571
		private delegate void SetTargetBuffersImpl_InjectedDelegate(IntPtr @this, IntPtr color, IntPtr depth);

		// Token: 0x0200014F RID: 335
		// (Invoke) Token: 0x06000625 RID: 1573
		private delegate void SetTargetBuffersMRTImpl_InjectedDelegate(IntPtr @this, IntPtr color, IntPtr depth);

		// Token: 0x02000150 RID: 336
		// (Invoke) Token: 0x06000627 RID: 1575
		private delegate void get_nonJitteredProjectionMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000151 RID: 337
		// (Invoke) Token: 0x06000629 RID: 1577
		private delegate void set_nonJitteredProjectionMatrix_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000152 RID: 338
		// (Invoke) Token: 0x0600062B RID: 1579
		private delegate void get_previousViewProjectionMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000153 RID: 339
		// (Invoke) Token: 0x0600062D RID: 1581
		private delegate void CalculateObliqueMatrix_InjectedDelegate(IntPtr @this, IntPtr clipPlane, [Out] IntPtr ret);

		// Token: 0x02000154 RID: 340
		// (Invoke) Token: 0x0600062F RID: 1583
		private delegate void ViewportToScreenPoint_InjectedDelegate(IntPtr @this, IntPtr position, [Out] IntPtr ret);

		// Token: 0x02000155 RID: 341
		// (Invoke) Token: 0x06000631 RID: 1585
		private delegate void GetFrustumPlaneSizeAt_InjectedDelegate(IntPtr @this, float distance, [Out] IntPtr ret);

		// Token: 0x02000156 RID: 342
		// (Invoke) Token: 0x06000633 RID: 1587
		private delegate void ViewportPointToRay_InjectedDelegate(IntPtr @this, IntPtr pos, Camera.MonoOrStereoscopicEye eye, [Out] IntPtr ret);

		// Token: 0x02000157 RID: 343
		// (Invoke) Token: 0x06000635 RID: 1589
		private delegate void CalculateFrustumCornersInternal_InjectedDelegate(IntPtr @this, IntPtr viewport, float z, Camera.MonoOrStereoscopicEye eye, [Out] IntPtr outCorners);

		// Token: 0x02000158 RID: 344
		// (Invoke) Token: 0x06000637 RID: 1591
		private delegate void CalculateProjectionMatrixFromPhysicalPropertiesInternal_InjectedDelegate([Out] IntPtr output, float focalLength, IntPtr sensorSize, IntPtr lensShift, float nearClip, float farClip, float gateAspect, Camera.GateFitMode gateFitMode);

		// Token: 0x02000159 RID: 345
		// (Invoke) Token: 0x06000639 RID: 1593
		private delegate void get_scene_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200015A RID: 346
		// (Invoke) Token: 0x0600063B RID: 1595
		private delegate void set_scene_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200015B RID: 347
		// (Invoke) Token: 0x0600063D RID: 1597
		private delegate void GetStereoNonJitteredProjectionMatrix_InjectedDelegate(IntPtr @this, Camera.StereoscopicEye eye, [Out] IntPtr ret);

		// Token: 0x0200015C RID: 348
		// (Invoke) Token: 0x0600063F RID: 1599
		private delegate void GetStereoViewMatrix_InjectedDelegate(IntPtr @this, Camera.StereoscopicEye eye, [Out] IntPtr ret);

		// Token: 0x0200015D RID: 349
		// (Invoke) Token: 0x06000641 RID: 1601
		private delegate void GetStereoProjectionMatrix_InjectedDelegate(IntPtr @this, Camera.StereoscopicEye eye, [Out] IntPtr ret);
	}
}
