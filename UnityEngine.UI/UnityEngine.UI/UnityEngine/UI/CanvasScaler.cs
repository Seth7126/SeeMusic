using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200003B RID: 59
	public class CanvasScaler : UIBehaviour
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001705C File Offset: 0x0001525C
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x000170AC File Offset: 0x000152AC
		public unsafe CanvasScaler.ScaleMode uiScaleMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_uiScaleMode_Public_get_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_uiScaleMode_Public_set_Void_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00017100 File Offset: 0x00015300
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x00017150 File Offset: 0x00015350
		public unsafe float referencePixelsPerUnit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_referencePixelsPerUnit_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 936963, RefRangeEnd = 936970, XrefRangeStart = 936963, XrefRangeEnd = 936970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_referencePixelsPerUnit_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x000171A4 File Offset: 0x000153A4
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x000171F4 File Offset: 0x000153F4
		public unsafe float scaleFactor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_scaleFactor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_scaleFactor_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00017248 File Offset: 0x00015448
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00017298 File Offset: 0x00015498
		public unsafe Vector2 referenceResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_referenceResolution_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 997057, RefRangeEnd = 997059, XrefRangeStart = 997056, XrefRangeEnd = 997057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_referenceResolution_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x000172EC File Offset: 0x000154EC
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001733C File Offset: 0x0001553C
		public unsafe CanvasScaler.ScreenMatchMode screenMatchMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_screenMatchMode_Public_get_ScreenMatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_screenMatchMode_Public_set_Void_ScreenMatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00017390 File Offset: 0x00015590
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x000173E0 File Offset: 0x000155E0
		public unsafe float matchWidthOrHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_matchWidthOrHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 634537, RefRangeEnd = 634540, XrefRangeStart = 634537, XrefRangeEnd = 634540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_matchWidthOrHeight_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00017434 File Offset: 0x00015634
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00017484 File Offset: 0x00015684
		public unsafe CanvasScaler.Unit physicalUnit
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_physicalUnit_Public_get_Unit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_physicalUnit_Public_set_Void_Unit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x000174D8 File Offset: 0x000156D8
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00017528 File Offset: 0x00015728
		public unsafe float fallbackScreenDPI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_fallbackScreenDPI_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 485537, RefRangeEnd = 485542, XrefRangeStart = 485537, XrefRangeEnd = 485542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_fallbackScreenDPI_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0001757C File Offset: 0x0001577C
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000175CC File Offset: 0x000157CC
		public unsafe float defaultSpriteDPI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_defaultSpriteDPI_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_defaultSpriteDPI_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00017620 File Offset: 0x00015820
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00017670 File Offset: 0x00015870
		public unsafe float dynamicPixelsPerUnit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_get_dynamicPixelsPerUnit_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_set_dynamicPixelsPerUnit_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000176C4 File Offset: 0x000158C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997059, XrefRangeEnd = 997060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CanvasScaler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00017710 File Offset: 0x00015910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997060, XrefRangeEnd = 997073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00017760 File Offset: 0x00015960
		[CallerCount(0)]
		public unsafe void Canvas_preWillRenderCanvases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_Canvas_preWillRenderCanvases_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000177A4 File Offset: 0x000159A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997073, XrefRangeEnd = 997084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000177F4 File Offset: 0x000159F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997084, XrefRangeEnd = 997090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Handle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_Handle_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00017844 File Offset: 0x00015A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997090, XrefRangeEnd = 997092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleWorldCanvas()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_HandleWorldCanvas_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00017894 File Offset: 0x00015A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997092, XrefRangeEnd = 997094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleConstantPixelSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_HandleConstantPixelSize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000178E4 File Offset: 0x00015AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997094, XrefRangeEnd = 997112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleScaleWithScreenSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_HandleScaleWithScreenSize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00017934 File Offset: 0x00015B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997112, XrefRangeEnd = 997118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleConstantPhysicalSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CanvasScaler.NativeMethodInfoPtr_HandleConstantPhysicalSize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00017984 File Offset: 0x00015B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997118, XrefRangeEnd = 997119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScaleFactor(float scaleFactor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scaleFactor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_SetScaleFactor_Protected_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000179D8 File Offset: 0x00015BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997119, XrefRangeEnd = 997120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetReferencePixelsPerUnit(float referencePixelsPerUnit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref referencePixelsPerUnit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasScaler.NativeMethodInfoPtr_SetReferencePixelsPerUnit_Protected_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00017A2C File Offset: 0x00015C2C
		// Note: this type is marked as 'beforefieldinit'.
		static CanvasScaler()
		{
			Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "CanvasScaler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr);
			CanvasScaler.NativeFieldInfoPtr_m_UiScaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_UiScaleMode");
			CanvasScaler.NativeFieldInfoPtr_m_ReferencePixelsPerUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_ReferencePixelsPerUnit");
			CanvasScaler.NativeFieldInfoPtr_m_ScaleFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_ScaleFactor");
			CanvasScaler.NativeFieldInfoPtr_m_ReferenceResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_ReferenceResolution");
			CanvasScaler.NativeFieldInfoPtr_m_ScreenMatchMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_ScreenMatchMode");
			CanvasScaler.NativeFieldInfoPtr_m_MatchWidthOrHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_MatchWidthOrHeight");
			CanvasScaler.NativeFieldInfoPtr_kLogBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "kLogBase");
			CanvasScaler.NativeFieldInfoPtr_m_PhysicalUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_PhysicalUnit");
			CanvasScaler.NativeFieldInfoPtr_m_FallbackScreenDPI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_FallbackScreenDPI");
			CanvasScaler.NativeFieldInfoPtr_m_DefaultSpriteDPI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_DefaultSpriteDPI");
			CanvasScaler.NativeFieldInfoPtr_m_DynamicPixelsPerUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_DynamicPixelsPerUnit");
			CanvasScaler.NativeFieldInfoPtr_m_Canvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_Canvas");
			CanvasScaler.NativeFieldInfoPtr_m_PrevScaleFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_PrevScaleFactor");
			CanvasScaler.NativeFieldInfoPtr_m_PrevReferencePixelsPerUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_PrevReferencePixelsPerUnit");
			CanvasScaler.NativeFieldInfoPtr_m_PresetInfoIsWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, "m_PresetInfoIsWorld");
			CanvasScaler.NativeMethodInfoPtr_get_uiScaleMode_Public_get_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663890);
			CanvasScaler.NativeMethodInfoPtr_set_uiScaleMode_Public_set_Void_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663891);
			CanvasScaler.NativeMethodInfoPtr_get_referencePixelsPerUnit_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663892);
			CanvasScaler.NativeMethodInfoPtr_set_referencePixelsPerUnit_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663893);
			CanvasScaler.NativeMethodInfoPtr_get_scaleFactor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663894);
			CanvasScaler.NativeMethodInfoPtr_set_scaleFactor_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663895);
			CanvasScaler.NativeMethodInfoPtr_get_referenceResolution_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663896);
			CanvasScaler.NativeMethodInfoPtr_set_referenceResolution_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663897);
			CanvasScaler.NativeMethodInfoPtr_get_screenMatchMode_Public_get_ScreenMatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663898);
			CanvasScaler.NativeMethodInfoPtr_set_screenMatchMode_Public_set_Void_ScreenMatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663899);
			CanvasScaler.NativeMethodInfoPtr_get_matchWidthOrHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663900);
			CanvasScaler.NativeMethodInfoPtr_set_matchWidthOrHeight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663901);
			CanvasScaler.NativeMethodInfoPtr_get_physicalUnit_Public_get_Unit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663902);
			CanvasScaler.NativeMethodInfoPtr_set_physicalUnit_Public_set_Void_Unit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663903);
			CanvasScaler.NativeMethodInfoPtr_get_fallbackScreenDPI_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663904);
			CanvasScaler.NativeMethodInfoPtr_set_fallbackScreenDPI_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663905);
			CanvasScaler.NativeMethodInfoPtr_get_defaultSpriteDPI_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663906);
			CanvasScaler.NativeMethodInfoPtr_set_defaultSpriteDPI_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663907);
			CanvasScaler.NativeMethodInfoPtr_get_dynamicPixelsPerUnit_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663908);
			CanvasScaler.NativeMethodInfoPtr_set_dynamicPixelsPerUnit_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663909);
			CanvasScaler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663910);
			CanvasScaler.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663911);
			CanvasScaler.NativeMethodInfoPtr_Canvas_preWillRenderCanvases_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663912);
			CanvasScaler.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663913);
			CanvasScaler.NativeMethodInfoPtr_Handle_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663914);
			CanvasScaler.NativeMethodInfoPtr_HandleWorldCanvas_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663915);
			CanvasScaler.NativeMethodInfoPtr_HandleConstantPixelSize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663916);
			CanvasScaler.NativeMethodInfoPtr_HandleScaleWithScreenSize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663917);
			CanvasScaler.NativeMethodInfoPtr_HandleConstantPhysicalSize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663918);
			CanvasScaler.NativeMethodInfoPtr_SetScaleFactor_Protected_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663919);
			CanvasScaler.NativeMethodInfoPtr_SetReferencePixelsPerUnit_Protected_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasScaler>.NativeClassPtr, 100663920);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000BF88 File Offset: 0x0000A188
		public CanvasScaler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00017DF4 File Offset: 0x00015FF4
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00017E1C File Offset: 0x0001601C
		public unsafe CanvasScaler.ScaleMode m_UiScaleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_UiScaleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_UiScaleMode)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00017E40 File Offset: 0x00016040
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00017E68 File Offset: 0x00016068
		public unsafe float m_ReferencePixelsPerUnit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ReferencePixelsPerUnit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ReferencePixelsPerUnit)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00017E8C File Offset: 0x0001608C
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00017EB4 File Offset: 0x000160B4
		public unsafe float m_ScaleFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ScaleFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ScaleFactor)) = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00017ED8 File Offset: 0x000160D8
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00017F00 File Offset: 0x00016100
		public unsafe Vector2 m_ReferenceResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ReferenceResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ReferenceResolution)) = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00017F24 File Offset: 0x00016124
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00017F4C File Offset: 0x0001614C
		public unsafe CanvasScaler.ScreenMatchMode m_ScreenMatchMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ScreenMatchMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_ScreenMatchMode)) = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00017F70 File Offset: 0x00016170
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00017F98 File Offset: 0x00016198
		public unsafe float m_MatchWidthOrHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_MatchWidthOrHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_MatchWidthOrHeight)) = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00017FBC File Offset: 0x000161BC
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00017FDA File Offset: 0x000161DA
		public unsafe static float kLogBase
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(CanvasScaler.NativeFieldInfoPtr_kLogBase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CanvasScaler.NativeFieldInfoPtr_kLogBase, (void*)(&value));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00017FEC File Offset: 0x000161EC
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00018014 File Offset: 0x00016214
		public unsafe CanvasScaler.Unit m_PhysicalUnit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PhysicalUnit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PhysicalUnit)) = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00018038 File Offset: 0x00016238
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00018060 File Offset: 0x00016260
		public unsafe float m_FallbackScreenDPI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_FallbackScreenDPI);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_FallbackScreenDPI)) = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00018084 File Offset: 0x00016284
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x000180AC File Offset: 0x000162AC
		public unsafe float m_DefaultSpriteDPI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_DefaultSpriteDPI);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_DefaultSpriteDPI)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000180D0 File Offset: 0x000162D0
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x000180F8 File Offset: 0x000162F8
		public unsafe float m_DynamicPixelsPerUnit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_DynamicPixelsPerUnit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_DynamicPixelsPerUnit)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001811C File Offset: 0x0001631C
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00018150 File Offset: 0x00016350
		public unsafe Canvas m_Canvas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_Canvas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_Canvas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00018178 File Offset: 0x00016378
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x000181A0 File Offset: 0x000163A0
		public unsafe float m_PrevScaleFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PrevScaleFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PrevScaleFactor)) = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000181C4 File Offset: 0x000163C4
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x000181EC File Offset: 0x000163EC
		public unsafe float m_PrevReferencePixelsPerUnit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PrevReferencePixelsPerUnit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PrevReferencePixelsPerUnit)) = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00018210 File Offset: 0x00016410
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00018238 File Offset: 0x00016438
		public unsafe bool m_PresetInfoIsWorld
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PresetInfoIsWorld);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CanvasScaler.NativeFieldInfoPtr_m_PresetInfoIsWorld)) = value;
			}
		}

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr_m_UiScaleMode;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr_m_ReferencePixelsPerUnit;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeFieldInfoPtr_m_ScaleFactor;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr_m_ReferenceResolution;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenMatchMode;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr_m_MatchWidthOrHeight;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr_kLogBase;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_m_PhysicalUnit;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_m_FallbackScreenDPI;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultSpriteDPI;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_m_DynamicPixelsPerUnit;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeFieldInfoPtr_m_Canvas;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevScaleFactor;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevReferencePixelsPerUnit;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeFieldInfoPtr_m_PresetInfoIsWorld;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_get_uiScaleMode_Public_get_ScaleMode_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_set_uiScaleMode_Public_set_Void_ScaleMode_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_get_referencePixelsPerUnit_Public_get_Single_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_set_referencePixelsPerUnit_Public_set_Void_Single_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_get_scaleFactor_Public_get_Single_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_set_scaleFactor_Public_set_Void_Single_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_get_referenceResolution_Public_get_Vector2_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_set_referenceResolution_Public_set_Void_Vector2_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_get_screenMatchMode_Public_get_ScreenMatchMode_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_set_screenMatchMode_Public_set_Void_ScreenMatchMode_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_get_matchWidthOrHeight_Public_get_Single_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_set_matchWidthOrHeight_Public_set_Void_Single_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_get_physicalUnit_Public_get_Unit_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_set_physicalUnit_Public_set_Void_Unit_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_get_fallbackScreenDPI_Public_get_Single_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_set_fallbackScreenDPI_Public_set_Void_Single_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultSpriteDPI_Public_get_Single_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultSpriteDPI_Public_set_Void_Single_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_get_dynamicPixelsPerUnit_Public_get_Single_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_set_dynamicPixelsPerUnit_Public_set_Void_Single_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_Canvas_preWillRenderCanvases_Private_Void_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_Handle_Protected_Virtual_New_Void_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_HandleWorldCanvas_Protected_Virtual_New_Void_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_HandleConstantPixelSize_Protected_Virtual_New_Void_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_HandleScaleWithScreenSize_Protected_Virtual_New_Void_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_HandleConstantPhysicalSize_Protected_Virtual_New_Void_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_SetScaleFactor_Protected_Void_Single_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_SetReferencePixelsPerUnit_Protected_Void_Single_0;

		// Token: 0x0200003C RID: 60
		public enum ScaleMode
		{
			// Token: 0x040003A9 RID: 937
			ConstantPixelSize,
			// Token: 0x040003AA RID: 938
			ScaleWithScreenSize,
			// Token: 0x040003AB RID: 939
			ConstantPhysicalSize
		}

		// Token: 0x0200003D RID: 61
		public enum ScreenMatchMode
		{
			// Token: 0x040003AD RID: 941
			MatchWidthOrHeight,
			// Token: 0x040003AE RID: 942
			Expand,
			// Token: 0x040003AF RID: 943
			Shrink
		}

		// Token: 0x0200003E RID: 62
		public enum Unit
		{
			// Token: 0x040003B1 RID: 945
			Centimeters,
			// Token: 0x040003B2 RID: 946
			Millimeters,
			// Token: 0x040003B3 RID: 947
			Inches,
			// Token: 0x040003B4 RID: 948
			Points,
			// Token: 0x040003B5 RID: 949
			Picas
		}
	}
}
