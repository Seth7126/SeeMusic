using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering.Universal;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class PixelPerfectCameraInternal : Object
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x000160C0 File Offset: 0x000142C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724794, RefRangeEnd = 724795, XrefRangeStart = 724791, XrefRangeEnd = 724794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PixelPerfectCameraInternal(IPixelPerfectCamera component)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCameraInternal.NativeMethodInfoPtr__ctor_Internal_Void_IPixelPerfectCamera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00016124 File Offset: 0x00014324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724795, XrefRangeEnd = 724802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCameraInternal.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00016168 File Offset: 0x00014368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724802, XrefRangeEnd = 724807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCameraInternal.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000161AC File Offset: 0x000143AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724850, RefRangeEnd = 724851, XrefRangeStart = 724807, XrefRangeEnd = 724850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalculateCameraProperties(int screenWidth, int screenHeight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCameraInternal.NativeMethodInfoPtr_CalculateCameraProperties_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00016214 File Offset: 0x00014414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724851, XrefRangeEnd = 724878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect CalculateFinalBlitPixelRect(int screenWidth, int screenHeight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCameraInternal.NativeMethodInfoPtr_CalculateFinalBlitPixelRect_Internal_Rect_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001628C File Offset: 0x0001448C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724897, RefRangeEnd = 724898, XrefRangeStart = 724878, XrefRangeEnd = 724897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float CorrectCinemachineOrthoSize(float targetOrthoSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetOrthoSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectCameraInternal.NativeMethodInfoPtr_CorrectCinemachineOrthoSize_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000162F0 File Offset: 0x000144F0
		// Note: this type is marked as 'beforefieldinit'.
		static PixelPerfectCameraInternal()
		{
			Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PixelPerfectCameraInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr);
			PixelPerfectCameraInternal.NativeFieldInfoPtr_m_Component = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "m_Component");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_m_SerializableComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "m_SerializableComponent");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_originalOrthoSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "originalOrthoSize");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_hasPostProcessLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "hasPostProcessLayer");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_cropFrameXAndY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "cropFrameXAndY");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_cropFrameXOrY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "cropFrameXOrY");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_useStretchFill = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "useStretchFill");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_zoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "zoom");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_useOffscreenRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "useOffscreenRT");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_offscreenRTWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "offscreenRTWidth");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_offscreenRTHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "offscreenRTHeight");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_pixelRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "pixelRect");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_orthoSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "orthoSize");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_unitsPerPixel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "unitsPerPixel");
			PixelPerfectCameraInternal.NativeFieldInfoPtr_cinemachineVCamZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, "cinemachineVCamZoom");
			PixelPerfectCameraInternal.NativeMethodInfoPtr__ctor_Internal_Void_IPixelPerfectCamera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, 100663766);
			PixelPerfectCameraInternal.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, 100663767);
			PixelPerfectCameraInternal.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, 100663768);
			PixelPerfectCameraInternal.NativeMethodInfoPtr_CalculateCameraProperties_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, 100663769);
			PixelPerfectCameraInternal.NativeMethodInfoPtr_CalculateFinalBlitPixelRect_Internal_Rect_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, 100663770);
			PixelPerfectCameraInternal.NativeMethodInfoPtr_CorrectCinemachineOrthoSize_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCameraInternal>.NativeClassPtr, 100663771);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public PixelPerfectCameraInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x000164C4 File Offset: 0x000146C4
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x000164F8 File Offset: 0x000146F8
		public unsafe IPixelPerfectCamera m_Component
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_m_Component);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPixelPerfectCamera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_m_Component), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00016520 File Offset: 0x00014720
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00016554 File Offset: 0x00014754
		public unsafe PixelPerfectCamera m_SerializableComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_m_SerializableComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PixelPerfectCamera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_m_SerializableComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0001657C File Offset: 0x0001477C
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x000165A4 File Offset: 0x000147A4
		public unsafe float originalOrthoSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_originalOrthoSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_originalOrthoSize)) = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x000165C8 File Offset: 0x000147C8
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x000165F0 File Offset: 0x000147F0
		public unsafe bool hasPostProcessLayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_hasPostProcessLayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_hasPostProcessLayer)) = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00016614 File Offset: 0x00014814
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001663C File Offset: 0x0001483C
		public unsafe bool cropFrameXAndY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_cropFrameXAndY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_cropFrameXAndY)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00016660 File Offset: 0x00014860
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00016688 File Offset: 0x00014888
		public unsafe bool cropFrameXOrY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_cropFrameXOrY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_cropFrameXOrY)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x000166AC File Offset: 0x000148AC
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x000166D4 File Offset: 0x000148D4
		public unsafe bool useStretchFill
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_useStretchFill);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_useStretchFill)) = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x000166F8 File Offset: 0x000148F8
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00016720 File Offset: 0x00014920
		public unsafe int zoom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_zoom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_zoom)) = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00016744 File Offset: 0x00014944
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0001676C File Offset: 0x0001496C
		public unsafe bool useOffscreenRT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_useOffscreenRT);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_useOffscreenRT)) = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00016790 File Offset: 0x00014990
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x000167B8 File Offset: 0x000149B8
		public unsafe int offscreenRTWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_offscreenRTWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_offscreenRTWidth)) = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000167DC File Offset: 0x000149DC
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x00016804 File Offset: 0x00014A04
		public unsafe int offscreenRTHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_offscreenRTHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_offscreenRTHeight)) = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00016828 File Offset: 0x00014A28
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00016850 File Offset: 0x00014A50
		public unsafe Rect pixelRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_pixelRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_pixelRect)) = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00016874 File Offset: 0x00014A74
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0001689C File Offset: 0x00014A9C
		public unsafe float orthoSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_orthoSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_orthoSize)) = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000168C0 File Offset: 0x00014AC0
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x000168E8 File Offset: 0x00014AE8
		public unsafe float unitsPerPixel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_unitsPerPixel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_unitsPerPixel)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0001690C File Offset: 0x00014B0C
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00016934 File Offset: 0x00014B34
		public unsafe int cinemachineVCamZoom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_cinemachineVCamZoom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelPerfectCameraInternal.NativeFieldInfoPtr_cinemachineVCamZoom)) = value;
			}
		}

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr_m_Component;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_m_SerializableComponent;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr_originalOrthoSize;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr_hasPostProcessLayer;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr_cropFrameXAndY;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr_cropFrameXOrY;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr_useStretchFill;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr_zoom;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr_useOffscreenRT;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr_offscreenRTWidth;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeFieldInfoPtr_offscreenRTHeight;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeFieldInfoPtr_pixelRect;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeFieldInfoPtr_orthoSize;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeFieldInfoPtr_unitsPerPixel;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr_cinemachineVCamZoom;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IPixelPerfectCamera_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_CalculateCameraProperties_Internal_Void_Int32_Int32_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_CalculateFinalBlitPixelRect_Internal_Rect_Int32_Int32_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_CorrectCinemachineOrthoSize_Internal_Single_Single_0;
	}
}
