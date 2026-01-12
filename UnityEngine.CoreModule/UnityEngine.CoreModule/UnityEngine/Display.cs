using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020001C5 RID: 453
	public class Display : Object
	{
		// Token: 0x060008E7 RID: 2279 RVA: 0x0001CC7C File Offset: 0x0001AE7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761339, XrefRangeEnd = 761341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Display()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Display>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0001CCC8 File Offset: 0x0001AEC8
		public unsafe int renderingWidth
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 761346, RefRangeEnd = 761350, XrefRangeStart = 761341, XrefRangeEnd = 761346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_get_renderingWidth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0001CD18 File Offset: 0x0001AF18
		public unsafe int renderingHeight
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 761355, RefRangeEnd = 761360, XrefRangeStart = 761350, XrefRangeEnd = 761355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_get_renderingHeight_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x0001CD68 File Offset: 0x0001AF68
		public unsafe int systemWidth
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 761365, RefRangeEnd = 761368, XrefRangeStart = 761360, XrefRangeEnd = 761365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_get_systemWidth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0001CDB8 File Offset: 0x0001AFB8
		public unsafe int systemHeight
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 761373, RefRangeEnd = 761380, XrefRangeStart = 761368, XrefRangeEnd = 761373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_get_systemHeight_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x0001CE08 File Offset: 0x0001B008
		public unsafe bool requiresSrgbBlitToBackbuffer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 761385, RefRangeEnd = 761386, XrefRangeStart = 761380, XrefRangeEnd = 761385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_get_requiresSrgbBlitToBackbuffer_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0001CE58 File Offset: 0x0001B058
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 761391, RefRangeEnd = 761397, XrefRangeStart = 761386, XrefRangeEnd = 761391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputMouseCoordinates;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_RelativeMouseAt_Public_Static_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x0001CEAC File Offset: 0x0001B0AC
		public unsafe static Display main
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 761401, RefRangeEnd = 761406, XrefRangeStart = 761397, XrefRangeEnd = 761401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_get_main_Public_Static_get_Display_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Display>(intPtr3) : null;
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0001CEF4 File Offset: 0x0001B0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761406, XrefRangeEnd = 761428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RecreateDisplayList(Il2CppStructArray<IntPtr> nativeDisplay)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nativeDisplay);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_RecreateDisplayList_Private_Static_Void_Il2CppStructArray_1_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0001CF40 File Offset: 0x0001B140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761428, XrefRangeEnd = 761434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FireDisplaysUpdated()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_FireDisplaysUpdated_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0001CF74 File Offset: 0x0001B174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761434, XrefRangeEnd = 761436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nativeDisplay;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &w;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_GetSystemExtImpl_Private_Static_Void_IntPtr_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0001CFE4 File Offset: 0x0001B1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761436, XrefRangeEnd = 761438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetRenderingExtImpl(IntPtr nativeDisplay, out int w, out int h)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nativeDisplay;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &w;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_GetRenderingExtImpl_Private_Static_Void_IntPtr_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0001D054 File Offset: 0x0001B254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761438, XrefRangeEnd = 761440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rx;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ry;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_RelativeMouseAtImpl_Private_Static_Int32_Int32_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0001D0E4 File Offset: 0x0001B2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 761440, XrefRangeEnd = 761466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RequiresSrgbBlitToBackbufferImpl(IntPtr nativeDisplay)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nativeDisplay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.NativeMethodInfoPtr_RequiresSrgbBlitToBackbufferImpl_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0001D138 File Offset: 0x0001B338
		// Note: this type is marked as 'beforefieldinit'.
		static Display()
		{
			Il2CppClassPointerStore<Display>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Display");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Display>.NativeClassPtr);
			Display.NativeFieldInfoPtr_nativeDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Display>.NativeClassPtr, "nativeDisplay");
			Display.NativeFieldInfoPtr_displays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Display>.NativeClassPtr, "displays");
			Display.NativeFieldInfoPtr__mainDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Display>.NativeClassPtr, "_mainDisplay");
			Display.NativeFieldInfoPtr_m_ActiveEditorGameViewTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Display>.NativeClassPtr, "m_ActiveEditorGameViewTarget");
			Display.NativeFieldInfoPtr_onDisplaysUpdated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Display>.NativeClassPtr, "onDisplaysUpdated");
			Display.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663934);
			Display.NativeMethodInfoPtr_get_renderingWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663936);
			Display.NativeMethodInfoPtr_get_renderingHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663937);
			Display.NativeMethodInfoPtr_get_systemWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663938);
			Display.NativeMethodInfoPtr_get_systemHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663939);
			Display.NativeMethodInfoPtr_get_requiresSrgbBlitToBackbuffer_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663940);
			Display.NativeMethodInfoPtr_RelativeMouseAt_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663941);
			Display.NativeMethodInfoPtr_get_main_Public_Static_get_Display_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663942);
			Display.NativeMethodInfoPtr_RecreateDisplayList_Private_Static_Void_Il2CppStructArray_1_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663943);
			Display.NativeMethodInfoPtr_FireDisplaysUpdated_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663944);
			Display.NativeMethodInfoPtr_GetSystemExtImpl_Private_Static_Void_IntPtr_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663945);
			Display.NativeMethodInfoPtr_GetRenderingExtImpl_Private_Static_Void_IntPtr_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663946);
			Display.NativeMethodInfoPtr_RelativeMouseAtImpl_Private_Static_Int32_Int32_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663947);
			Display.NativeMethodInfoPtr_RequiresSrgbBlitToBackbufferImpl_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display>.NativeClassPtr, 100663948);
			Display.GetRenderingBuffersImplDelegateField = IL2CPP.ResolveICall<Display.GetRenderingBuffersImplDelegate>("UnityEngine.Display::GetRenderingBuffersImpl");
			Display.SetRenderingResolutionImplDelegateField = IL2CPP.ResolveICall<Display.SetRenderingResolutionImplDelegate>("UnityEngine.Display::SetRenderingResolutionImpl");
			Display.ActivateDisplayImplDelegateField = IL2CPP.ResolveICall<Display.ActivateDisplayImplDelegate>("UnityEngine.Display::ActivateDisplayImpl");
			Display.SetParamsImplDelegateField = IL2CPP.ResolveICall<Display.SetParamsImplDelegate>("UnityEngine.Display::SetParamsImpl");
			Display.GetActiveImplDelegateField = IL2CPP.ResolveICall<Display.GetActiveImplDelegate>("UnityEngine.Display::GetActiveImpl");
			Display.RequiresBlitToBackbufferImplDelegateField = IL2CPP.ResolveICall<Display.RequiresBlitToBackbufferImplDelegate>("UnityEngine.Display::RequiresBlitToBackbufferImpl");
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Display(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x0001D340 File Offset: 0x0001B540
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x0001D368 File Offset: 0x0001B568
		public unsafe IntPtr nativeDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Display.NativeFieldInfoPtr_nativeDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Display.NativeFieldInfoPtr_nativeDisplay)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x0001D38C File Offset: 0x0001B58C
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x0001D3B7 File Offset: 0x0001B5B7
		public unsafe static Il2CppReferenceArray<Display> displays
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Display.NativeFieldInfoPtr_displays, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Display>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Display.NativeFieldInfoPtr_displays, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x0001D3CC File Offset: 0x0001B5CC
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x0001D3F7 File Offset: 0x0001B5F7
		public unsafe static Display _mainDisplay
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Display.NativeFieldInfoPtr__mainDisplay, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Display>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Display.NativeFieldInfoPtr__mainDisplay, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x0001D40C File Offset: 0x0001B60C
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x0001D42A File Offset: 0x0001B62A
		public unsafe static int m_ActiveEditorGameViewTarget
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Display.NativeFieldInfoPtr_m_ActiveEditorGameViewTarget, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Display.NativeFieldInfoPtr_m_ActiveEditorGameViewTarget, (void*)(&value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0001D43C File Offset: 0x0001B63C
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x0001D467 File Offset: 0x0001B667
		public unsafe static Display.DisplaysUpdatedDelegate onDisplaysUpdated
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Display.NativeFieldInfoPtr_onDisplaysUpdated, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Display.DisplaysUpdatedDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Display.NativeFieldInfoPtr_onDisplaysUpdated, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0001D47C File Offset: 0x0001B67C
		public RenderBuffer colorBuffer
		{
			get
			{
				RenderBuffer renderBuffer;
				RenderBuffer renderBuffer2;
				Display.GetRenderingBuffersImpl(this.nativeDisplay, out renderBuffer, out renderBuffer2);
				return renderBuffer;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0001D4A0 File Offset: 0x0001B6A0
		public RenderBuffer depthBuffer
		{
			get
			{
				RenderBuffer renderBuffer;
				RenderBuffer renderBuffer2;
				Display.GetRenderingBuffersImpl(this.nativeDisplay, out renderBuffer, out renderBuffer2);
				return renderBuffer2;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0001D4C4 File Offset: 0x0001B6C4
		public bool active
		{
			get
			{
				return Display.GetActiveImpl(this.nativeDisplay);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool requiresBlitToBackbuffer
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0001D4E1 File Offset: 0x0001B6E1
		public void Activate()
		{
			Display.ActivateDisplayImpl(this.nativeDisplay, 0, 0, 60);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001D4F4 File Offset: 0x0001B6F4
		public void Activate(int width, int height, int refreshRate)
		{
			Display.ActivateDisplayImpl(this.nativeDisplay, width, height, refreshRate);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0001D506 File Offset: 0x0001B706
		public void SetParams(int width, int height, int x, int y)
		{
			Display.SetParamsImpl(this.nativeDisplay, width, height, x, y);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0001D51A File Offset: 0x0001B71A
		public void SetRenderingResolution(int w, int h)
		{
			Display.SetRenderingResolutionImpl(this.nativeDisplay, w, h);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0001D52C File Offset: 0x0001B72C
		public static bool MultiDisplayLicense()
		{
			return true;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x0001D540 File Offset: 0x0001B740
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x0001D557 File Offset: 0x0001B757
		public static int activeEditorGameViewTarget
		{
			get
			{
				return Display.m_ActiveEditorGameViewTarget;
			}
			set
			{
				Display.m_ActiveEditorGameViewTarget = value;
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_onDisplaysUpdated(Display.DisplaysUpdatedDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_onDisplaysUpdated(Display.DisplaysUpdatedDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0001D560 File Offset: 0x0001B760
		public static void GetRenderingBuffersImpl(IntPtr nativeDisplay, out RenderBuffer color, out RenderBuffer depth)
		{
			Display.GetRenderingBuffersImplDelegateField(nativeDisplay, out color, out depth);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0001D578 File Offset: 0x0001B778
		public static void SetRenderingResolutionImpl(IntPtr nativeDisplay, int w, int h)
		{
			Display.SetRenderingResolutionImplDelegateField(nativeDisplay, w, h);
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0001D590 File Offset: 0x0001B790
		public static void ActivateDisplayImpl(IntPtr nativeDisplay, int width, int height, int refreshRate)
		{
			Display.ActivateDisplayImplDelegateField(nativeDisplay, width, height, refreshRate);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0001D5AC File Offset: 0x0001B7AC
		public static void SetParamsImpl(IntPtr nativeDisplay, int width, int height, int x, int y)
		{
			Display.SetParamsImplDelegateField(nativeDisplay, width, height, x, y);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0001D5CC File Offset: 0x0001B7CC
		public static bool GetActiveImpl(IntPtr nativeDisplay)
		{
			return Display.GetActiveImplDelegateField(nativeDisplay);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0001D5DC File Offset: 0x0001B7DC
		public static bool RequiresBlitToBackbufferImpl(IntPtr nativeDisplay)
		{
			return Display.RequiresBlitToBackbufferImplDelegateField(nativeDisplay);
		}

		// Token: 0x040005A2 RID: 1442
		private static readonly IntPtr NativeFieldInfoPtr_nativeDisplay;

		// Token: 0x040005A3 RID: 1443
		private static readonly IntPtr NativeFieldInfoPtr_displays;

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeFieldInfoPtr__mainDisplay;

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveEditorGameViewTarget;

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeFieldInfoPtr_onDisplaysUpdated;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingWidth_Public_get_Int32_0;

		// Token: 0x040005A9 RID: 1449
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingHeight_Public_get_Int32_0;

		// Token: 0x040005AA RID: 1450
		private static readonly IntPtr NativeMethodInfoPtr_get_systemWidth_Public_get_Int32_0;

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeMethodInfoPtr_get_systemHeight_Public_get_Int32_0;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeMethodInfoPtr_get_requiresSrgbBlitToBackbuffer_Public_get_Boolean_0;

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeMethodInfoPtr_RelativeMouseAt_Public_Static_Vector3_Vector3_0;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeMethodInfoPtr_get_main_Public_Static_get_Display_0;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeMethodInfoPtr_RecreateDisplayList_Private_Static_Void_Il2CppStructArray_1_IntPtr_0;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeMethodInfoPtr_FireDisplaysUpdated_Private_Static_Void_0;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeMethodInfoPtr_GetSystemExtImpl_Private_Static_Void_IntPtr_byref_Int32_byref_Int32_0;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderingExtImpl_Private_Static_Void_IntPtr_byref_Int32_byref_Int32_0;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeMethodInfoPtr_RelativeMouseAtImpl_Private_Static_Int32_Int32_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeMethodInfoPtr_RequiresSrgbBlitToBackbufferImpl_Private_Static_Boolean_IntPtr_0;

		// Token: 0x040005B5 RID: 1461
		private static readonly Display.GetRenderingBuffersImplDelegate GetRenderingBuffersImplDelegateField;

		// Token: 0x040005B6 RID: 1462
		private static readonly Display.SetRenderingResolutionImplDelegate SetRenderingResolutionImplDelegateField;

		// Token: 0x040005B7 RID: 1463
		private static readonly Display.ActivateDisplayImplDelegate ActivateDisplayImplDelegateField;

		// Token: 0x040005B8 RID: 1464
		private static readonly Display.SetParamsImplDelegate SetParamsImplDelegateField;

		// Token: 0x040005B9 RID: 1465
		private static readonly Display.GetActiveImplDelegate GetActiveImplDelegateField;

		// Token: 0x040005BA RID: 1466
		private static readonly Display.RequiresBlitToBackbufferImplDelegate RequiresBlitToBackbufferImplDelegateField;

		// Token: 0x020001C6 RID: 454
		public sealed class DisplaysUpdatedDelegate : MulticastDelegate
		{
			// Token: 0x06000914 RID: 2324 RVA: 0x0001D5EC File Offset: 0x0001B7EC
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DisplaysUpdatedDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Display.DisplaysUpdatedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.DisplaysUpdatedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000915 RID: 2325 RVA: 0x0001D664 File Offset: 0x0001B864
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Display.DisplaysUpdatedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000916 RID: 2326 RVA: 0x0001D6A6 File Offset: 0x0001B8A6
			// Note: this type is marked as 'beforefieldinit'.
			static DisplaysUpdatedDelegate()
			{
				Il2CppClassPointerStore<Display.DisplaysUpdatedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Display>.NativeClassPtr, "DisplaysUpdatedDelegate");
				Display.DisplaysUpdatedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display.DisplaysUpdatedDelegate>.NativeClassPtr, 100663950);
				Display.DisplaysUpdatedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Display.DisplaysUpdatedDelegate>.NativeClassPtr, 100663951);
			}

			// Token: 0x06000917 RID: 2327 RVA: 0x00004D24 File Offset: 0x00002F24
			public DisplaysUpdatedDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000918 RID: 2328 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
			public static implicit operator Display.DisplaysUpdatedDelegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<Display.DisplaysUpdatedDelegate>(A_0);
			}

			// Token: 0x06000919 RID: 2329 RVA: 0x0001D6EC File Offset: 0x0001B8EC
			public static Display.DisplaysUpdatedDelegate operator +(Display.DisplaysUpdatedDelegate A_0, Display.DisplaysUpdatedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Display.DisplaysUpdatedDelegate>();
			}

			// Token: 0x0600091A RID: 2330 RVA: 0x0001D6FA File Offset: 0x0001B8FA
			public static Display.DisplaysUpdatedDelegate operator -(Display.DisplaysUpdatedDelegate A_0, Display.DisplaysUpdatedDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Display.DisplaysUpdatedDelegate>();
				}
				return delegate2;
			}

			// Token: 0x040005BB RID: 1467
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040005BC RID: 1468
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x020001C7 RID: 455
		// (Invoke) Token: 0x0600091C RID: 2332
		private delegate void GetRenderingBuffersImplDelegate(IntPtr nativeDisplay, [Out] IntPtr color, [Out] IntPtr depth);

		// Token: 0x020001C8 RID: 456
		// (Invoke) Token: 0x0600091E RID: 2334
		private delegate void SetRenderingResolutionImplDelegate(IntPtr nativeDisplay, int w, int h);

		// Token: 0x020001C9 RID: 457
		// (Invoke) Token: 0x06000920 RID: 2336
		private delegate void ActivateDisplayImplDelegate(IntPtr nativeDisplay, int width, int height, int refreshRate);

		// Token: 0x020001CA RID: 458
		// (Invoke) Token: 0x06000922 RID: 2338
		private delegate void SetParamsImplDelegate(IntPtr nativeDisplay, int width, int height, int x, int y);

		// Token: 0x020001CB RID: 459
		// (Invoke) Token: 0x06000924 RID: 2340
		private delegate bool GetActiveImplDelegate(IntPtr nativeDisplay);

		// Token: 0x020001CC RID: 460
		// (Invoke) Token: 0x06000926 RID: 2342
		private delegate bool RequiresBlitToBackbufferImplDelegate(IntPtr nativeDisplay);
	}
}
