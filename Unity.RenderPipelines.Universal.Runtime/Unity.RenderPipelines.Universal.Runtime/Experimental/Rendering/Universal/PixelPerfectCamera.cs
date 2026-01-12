using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal
{
	// Token: 0x02000002 RID: 2
	public class PixelPerfectCamera : MonoBehaviour
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		public unsafe PixelPerfectCamera.CropFrame cropFrame
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_cropFrame_Public_get_CropFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_cropFrame_Public_set_Void_CropFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020F4 File Offset: 0x000002F4
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002144 File Offset: 0x00000344
		public unsafe PixelPerfectCamera.GridSnapping gridSnapping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_gridSnapping_Public_get_GridSnapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_gridSnapping_Public_set_Void_GridSnapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002198 File Offset: 0x00000398
		public unsafe float orthographicSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_orthographicSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021E8 File Offset: 0x000003E8
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002238 File Offset: 0x00000438
		public unsafe virtual int assetsPPU
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_assetsPPU_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_assetsPPU_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000228C File Offset: 0x0000048C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000022DC File Offset: 0x000004DC
		public unsafe virtual int refResolutionX
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_refResolutionX_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_refResolutionX_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002330 File Offset: 0x00000530
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002380 File Offset: 0x00000580
		public unsafe virtual int refResolutionY
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_refResolutionY_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_refResolutionY_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000023D4 File Offset: 0x000005D4
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002424 File Offset: 0x00000624
		public unsafe virtual bool upscaleRT
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_upscaleRT_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_upscaleRT_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000024C8 File Offset: 0x000006C8
		public unsafe virtual bool pixelSnapping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_pixelSnapping_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_pixelSnapping_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000251C File Offset: 0x0000071C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000256C File Offset: 0x0000076C
		public unsafe virtual bool cropFrameX
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_cropFrameX_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_cropFrameX_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000025C0 File Offset: 0x000007C0
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002610 File Offset: 0x00000810
		public unsafe virtual bool cropFrameY
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_cropFrameY_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_cropFrameY_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002664 File Offset: 0x00000864
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000026B4 File Offset: 0x000008B4
		public unsafe virtual bool stretchFill
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_stretchFill_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_set_stretchFill_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002708 File Offset: 0x00000908
		public unsafe int pixelRatio
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_pixelRatio_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002758 File Offset: 0x00000958
		[CallerCount(0)]
		public unsafe Vector3 RoundToPixel(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_RoundToPixel_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000027BC File Offset: 0x000009BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 719964, XrefRangeEnd = 719965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float CorrectCinemachineOrthoSize(float targetOrthoSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetOrthoSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_CorrectCinemachineOrthoSize_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002820 File Offset: 0x00000A20
		public unsafe FilterMode finalBlitFilterMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 719965, RefRangeEnd = 719966, XrefRangeStart = 719965, XrefRangeEnd = 719965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_finalBlitFilterMode_Internal_get_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002870 File Offset: 0x00000A70
		public unsafe Vector2Int offscreenRTSize
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 719966, RefRangeEnd = 719969, XrefRangeStart = 719966, XrefRangeEnd = 719966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_offscreenRTSize_Internal_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000028C0 File Offset: 0x00000AC0
		public unsafe Vector2Int cameraRTSize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 719969, XrefRangeEnd = 719976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_get_cameraRTSize_Private_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002910 File Offset: 0x00000B10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 719989, RefRangeEnd = 719990, XrefRangeStart = 719976, XrefRangeEnd = 719989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PixelSnap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_PixelSnap_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002954 File Offset: 0x00000B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 719990, XrefRangeEnd = 720001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002998 File Offset: 0x00000B98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 720012, RefRangeEnd = 720014, XrefRangeStart = 720001, XrefRangeEnd = 720012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameraProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_UpdateCameraProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029DC File Offset: 0x00000BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720014, XrefRangeEnd = 720022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_OnBeginCameraRendering_Private_Void_ScriptableRenderContext_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A48 File Offset: 0x00000C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720022, XrefRangeEnd = 720027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_OnEndCameraRendering_Private_Void_ScriptableRenderContext_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002AB4 File Offset: 0x00000CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720027, XrefRangeEnd = 720044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002AF8 File Offset: 0x00000CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720044, XrefRangeEnd = 720063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_OnDisable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B3C File Offset: 0x00000D3C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B80 File Offset: 0x00000D80
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002BC4 File Offset: 0x00000DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720063, XrefRangeEnd = 720064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PixelPerfectCamera()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCamera.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002C10 File Offset: 0x00000E10
		// Note: this type is marked as 'beforefieldinit'.
		static PixelPerfectCamera()
		{
			Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Experimental.Rendering.Universal", "PixelPerfectCamera");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr);
			PixelPerfectCamera.NativeFieldInfoPtr_m_AssetsPPU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_AssetsPPU");
			PixelPerfectCamera.NativeFieldInfoPtr_m_RefResolutionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_RefResolutionX");
			PixelPerfectCamera.NativeFieldInfoPtr_m_RefResolutionY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_RefResolutionY");
			PixelPerfectCamera.NativeFieldInfoPtr_m_CropFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_CropFrame");
			PixelPerfectCamera.NativeFieldInfoPtr_m_GridSnapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_GridSnapping");
			PixelPerfectCamera.NativeFieldInfoPtr_m_Camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_Camera");
			PixelPerfectCamera.NativeFieldInfoPtr_m_Internal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_Internal");
			PixelPerfectCamera.NativeFieldInfoPtr_m_CinemachineCompatibilityMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "m_CinemachineCompatibilityMode");
			PixelPerfectCamera.NativeMethodInfoPtr_get_cropFrame_Public_get_CropFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663297);
			PixelPerfectCamera.NativeMethodInfoPtr_set_cropFrame_Public_set_Void_CropFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663298);
			PixelPerfectCamera.NativeMethodInfoPtr_get_gridSnapping_Public_get_GridSnapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663299);
			PixelPerfectCamera.NativeMethodInfoPtr_set_gridSnapping_Public_set_Void_GridSnapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663300);
			PixelPerfectCamera.NativeMethodInfoPtr_get_orthographicSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663301);
			PixelPerfectCamera.NativeMethodInfoPtr_get_assetsPPU_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663302);
			PixelPerfectCamera.NativeMethodInfoPtr_set_assetsPPU_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663303);
			PixelPerfectCamera.NativeMethodInfoPtr_get_refResolutionX_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663304);
			PixelPerfectCamera.NativeMethodInfoPtr_set_refResolutionX_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663305);
			PixelPerfectCamera.NativeMethodInfoPtr_get_refResolutionY_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663306);
			PixelPerfectCamera.NativeMethodInfoPtr_set_refResolutionY_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663307);
			PixelPerfectCamera.NativeMethodInfoPtr_get_upscaleRT_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663308);
			PixelPerfectCamera.NativeMethodInfoPtr_set_upscaleRT_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663309);
			PixelPerfectCamera.NativeMethodInfoPtr_get_pixelSnapping_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663310);
			PixelPerfectCamera.NativeMethodInfoPtr_set_pixelSnapping_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663311);
			PixelPerfectCamera.NativeMethodInfoPtr_get_cropFrameX_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663312);
			PixelPerfectCamera.NativeMethodInfoPtr_set_cropFrameX_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663313);
			PixelPerfectCamera.NativeMethodInfoPtr_get_cropFrameY_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663314);
			PixelPerfectCamera.NativeMethodInfoPtr_set_cropFrameY_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663315);
			PixelPerfectCamera.NativeMethodInfoPtr_get_stretchFill_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663316);
			PixelPerfectCamera.NativeMethodInfoPtr_set_stretchFill_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663317);
			PixelPerfectCamera.NativeMethodInfoPtr_get_pixelRatio_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663318);
			PixelPerfectCamera.NativeMethodInfoPtr_RoundToPixel_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663319);
			PixelPerfectCamera.NativeMethodInfoPtr_CorrectCinemachineOrthoSize_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663320);
			PixelPerfectCamera.NativeMethodInfoPtr_get_finalBlitFilterMode_Internal_get_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663321);
			PixelPerfectCamera.NativeMethodInfoPtr_get_offscreenRTSize_Internal_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663322);
			PixelPerfectCamera.NativeMethodInfoPtr_get_cameraRTSize_Private_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663323);
			PixelPerfectCamera.NativeMethodInfoPtr_PixelSnap_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663324);
			PixelPerfectCamera.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663325);
			PixelPerfectCamera.NativeMethodInfoPtr_UpdateCameraProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663326);
			PixelPerfectCamera.NativeMethodInfoPtr_OnBeginCameraRendering_Private_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663327);
			PixelPerfectCamera.NativeMethodInfoPtr_OnEndCameraRendering_Private_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663328);
			PixelPerfectCamera.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663329);
			PixelPerfectCamera.NativeMethodInfoPtr_OnDisable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663330);
			PixelPerfectCamera.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663331);
			PixelPerfectCamera.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663332);
			PixelPerfectCamera.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663333);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002FC4 File Offset: 0x000011C4
		public PixelPerfectCamera(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002FF8 File Offset: 0x000011F8
		public unsafe int m_AssetsPPU
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_AssetsPPU);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_AssetsPPU)) = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000301C File Offset: 0x0000121C
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00003044 File Offset: 0x00001244
		public unsafe int m_RefResolutionX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_RefResolutionX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_RefResolutionX)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00003068 File Offset: 0x00001268
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00003090 File Offset: 0x00001290
		public unsafe int m_RefResolutionY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_RefResolutionY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_RefResolutionY)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000030B4 File Offset: 0x000012B4
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000030DC File Offset: 0x000012DC
		public unsafe PixelPerfectCamera.CropFrame m_CropFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_CropFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_CropFrame)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003100 File Offset: 0x00001300
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00003128 File Offset: 0x00001328
		public unsafe PixelPerfectCamera.GridSnapping m_GridSnapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_GridSnapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_GridSnapping)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000032 RID: 50 RVA: 0x0000314C File Offset: 0x0000134C
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00003180 File Offset: 0x00001380
		public unsafe Camera m_Camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_Camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_Camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000031A8 File Offset: 0x000013A8
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000031DC File Offset: 0x000013DC
		public unsafe PixelPerfectCameraInternal m_Internal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_Internal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PixelPerfectCameraInternal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_Internal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00003204 File Offset: 0x00001404
		// (set) Token: 0x06000037 RID: 55 RVA: 0x0000322C File Offset: 0x0000142C
		public unsafe bool m_CinemachineCompatibilityMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_CinemachineCompatibilityMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCamera.NativeFieldInfoPtr_m_CinemachineCompatibilityMode)) = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_m_AssetsPPU;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_m_RefResolutionX;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_m_RefResolutionY;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_m_CropFrame;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_m_GridSnapping;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_m_Camera;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_m_Internal;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_m_CinemachineCompatibilityMode;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_get_cropFrame_Public_get_CropFrame_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_set_cropFrame_Public_set_Void_CropFrame_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_get_gridSnapping_Public_get_GridSnapping_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_set_gridSnapping_Public_set_Void_GridSnapping_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_get_orthographicSize_Public_get_Single_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_get_assetsPPU_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_set_assetsPPU_Public_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_get_refResolutionX_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_set_refResolutionX_Public_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_refResolutionY_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_set_refResolutionY_Public_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_upscaleRT_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_set_upscaleRT_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelSnapping_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_set_pixelSnapping_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_get_cropFrameX_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_set_cropFrameX_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_get_cropFrameY_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_set_cropFrameY_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_get_stretchFill_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_set_stretchFill_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelRatio_Public_get_Int32_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_RoundToPixel_Public_Vector3_Vector3_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_CorrectCinemachineOrthoSize_Public_Single_Single_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_get_finalBlitFilterMode_Internal_get_FilterMode_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_get_offscreenRTSize_Internal_get_Vector2Int_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraRTSize_Private_get_Vector2Int_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_PixelSnap_Private_Void_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraProperties_Private_Void_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_OnBeginCameraRendering_Private_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_OnEndCameraRendering_Private_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Internal_Void_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000003 RID: 3
		public enum CropFrame
		{
			// Token: 0x0400002F RID: 47
			None,
			// Token: 0x04000030 RID: 48
			Pillarbox,
			// Token: 0x04000031 RID: 49
			Letterbox,
			// Token: 0x04000032 RID: 50
			Windowbox,
			// Token: 0x04000033 RID: 51
			StretchFill
		}

		// Token: 0x02000004 RID: 4
		public enum GridSnapping
		{
			// Token: 0x04000035 RID: 53
			None,
			// Token: 0x04000036 RID: 54
			PixelSnapping,
			// Token: 0x04000037 RID: 55
			UpscaleRenderTexture
		}

		// Token: 0x02000005 RID: 5
		public enum ComponentVersions
		{
			// Token: 0x04000039 RID: 57
			Version_Unserialized,
			// Token: 0x0400003A RID: 58
			Version_1
		}
	}
}
