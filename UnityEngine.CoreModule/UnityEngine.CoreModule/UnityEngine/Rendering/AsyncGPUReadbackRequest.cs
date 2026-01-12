using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	// Token: 0x02000805 RID: 2053
	[StructLayout(2)]
	public struct AsyncGPUReadbackRequest
	{
		// Token: 0x060029EA RID: 10730 RVA: 0x00085414 File Offset: 0x00083614
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 840862, RefRangeEnd = 840866, XrefRangeStart = 840856, XrefRangeEnd = 840862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Unity.Collections.NativeArray<T> GetData<T>(int layer = 0) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.MethodInfoStoreGeneric_GetData_Public_NativeArray_1_T_Int32_0<T>.Pointer, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Unity.Collections.NativeArray<T>(intPtr);
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x00085464 File Offset: 0x00083664
		public unsafe bool done
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 840868, RefRangeEnd = 840869, XrefRangeStart = 840866, XrefRangeEnd = 840868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_done_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x000854A8 File Offset: 0x000836A8
		public unsafe bool hasError
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 840871, RefRangeEnd = 840875, XrefRangeStart = 840869, XrefRangeEnd = 840871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_hasError_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060029ED RID: 10733 RVA: 0x000854EC File Offset: 0x000836EC
		public unsafe int layerCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 840877, RefRangeEnd = 840878, XrefRangeStart = 840875, XrefRangeEnd = 840877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_layerCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x00085530 File Offset: 0x00083730
		public unsafe int layerDataSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 840880, RefRangeEnd = 840881, XrefRangeStart = 840878, XrefRangeEnd = 840880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_layerDataSize_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060029EF RID: 10735 RVA: 0x00085574 File Offset: 0x00083774
		public unsafe int width
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 840883, RefRangeEnd = 840886, XrefRangeStart = 840881, XrefRangeEnd = 840883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_width_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x000855B8 File Offset: 0x000837B8
		public unsafe int height
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 840888, RefRangeEnd = 840891, XrefRangeStart = 840886, XrefRangeEnd = 840888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_height_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000855FC File Offset: 0x000837FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840868, RefRangeEnd = 840869, XrefRangeStart = 840868, XrefRangeEnd = 840869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDone()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_IsDone_Private_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x00085640 File Offset: 0x00083840
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 840871, RefRangeEnd = 840875, XrefRangeStart = 840871, XrefRangeEnd = 840875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasError()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_HasError_Private_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x00085684 File Offset: 0x00083884
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840877, RefRangeEnd = 840878, XrefRangeStart = 840877, XrefRangeEnd = 840878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLayerCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerCount_Private_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000856C8 File Offset: 0x000838C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840880, RefRangeEnd = 840881, XrefRangeStart = 840880, XrefRangeEnd = 840881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLayerDataSize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerDataSize_Private_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x0008570C File Offset: 0x0008390C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840883, RefRangeEnd = 840886, XrefRangeStart = 840883, XrefRangeEnd = 840886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetWidth()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetWidth_Private_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x00085750 File Offset: 0x00083950
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840888, RefRangeEnd = 840891, XrefRangeStart = 840888, XrefRangeEnd = 840891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetHeight()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetHeight_Private_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x00085794 File Offset: 0x00083994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840891, XrefRangeEnd = 840893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScriptingCallback(Action<AsyncGPUReadbackRequest> callback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_SetScriptingCallback_Internal_Void_Action_1_AsyncGPUReadbackRequest_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000857E0 File Offset: 0x000839E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840895, RefRangeEnd = 840896, XrefRangeStart = 840893, XrefRangeEnd = 840895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetDataRaw(int layer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetDataRaw_Private_IntPtr_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x00085834 File Offset: 0x00083A34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840868, RefRangeEnd = 840869, XrefRangeStart = 840868, XrefRangeEnd = 840869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDone_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_IsDone_Injected_Private_Static_Boolean_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x00085888 File Offset: 0x00083A88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 840871, RefRangeEnd = 840875, XrefRangeStart = 840871, XrefRangeEnd = 840875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasError_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_HasError_Injected_Private_Static_Boolean_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000858DC File Offset: 0x00083ADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840877, RefRangeEnd = 840878, XrefRangeStart = 840877, XrefRangeEnd = 840878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLayerCount_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerCount_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x00085930 File Offset: 0x00083B30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840880, RefRangeEnd = 840881, XrefRangeStart = 840880, XrefRangeEnd = 840881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLayerDataSize_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerDataSize_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x00085984 File Offset: 0x00083B84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840883, RefRangeEnd = 840886, XrefRangeStart = 840883, XrefRangeEnd = 840886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetWidth_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetWidth_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000859D8 File Offset: 0x00083BD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840888, RefRangeEnd = 840891, XrefRangeStart = 840888, XrefRangeEnd = 840891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetHeight_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetHeight_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x00085A2C File Offset: 0x00083C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetScriptingCallback_Injected(ref AsyncGPUReadbackRequest _unity_self, Action<AsyncGPUReadbackRequest> callback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_SetScriptingCallback_Injected_Private_Static_Void_byref_AsyncGPUReadbackRequest_Action_1_AsyncGPUReadbackRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x00085A8C File Offset: 0x00083C8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840895, RefRangeEnd = 840896, XrefRangeStart = 840895, XrefRangeEnd = 840896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetDataRaw_Injected(ref AsyncGPUReadbackRequest _unity_self, int layer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetDataRaw_Injected_Private_Static_IntPtr_byref_AsyncGPUReadbackRequest_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x00085AF4 File Offset: 0x00083CF4
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncGPUReadbackRequest()
		{
			Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "AsyncGPUReadbackRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr);
			AsyncGPUReadbackRequest.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, "m_Ptr");
			AsyncGPUReadbackRequest.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, "m_Version");
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetData_Public_NativeArray_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666338);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_done_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666339);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_hasError_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666340);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_layerCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666341);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_layerDataSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666342);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_width_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666343);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_get_height_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666344);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_IsDone_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666345);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_HasError_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666346);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666347);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerDataSize_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666348);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetWidth_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666349);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetHeight_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666350);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_SetScriptingCallback_Internal_Void_Action_1_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666351);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetDataRaw_Private_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666352);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_IsDone_Injected_Private_Static_Boolean_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666353);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_HasError_Injected_Private_Static_Boolean_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666354);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerCount_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666355);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetLayerDataSize_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666356);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetWidth_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666357);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetHeight_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666358);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_SetScriptingCallback_Injected_Private_Static_Void_byref_AsyncGPUReadbackRequest_Action_1_AsyncGPUReadbackRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666359);
			AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetDataRaw_Injected_Private_Static_IntPtr_byref_AsyncGPUReadbackRequest_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, 100666360);
			AsyncGPUReadbackRequest.Update_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadbackRequest.Update_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadbackRequest::Update_Injected");
			AsyncGPUReadbackRequest.WaitForCompletion_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadbackRequest.WaitForCompletion_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadbackRequest::WaitForCompletion_Injected");
			AsyncGPUReadbackRequest.GetDepth_InjectedDelegateField = IL2CPP.ResolveICall<AsyncGPUReadbackRequest.GetDepth_InjectedDelegate>("UnityEngine.Rendering.AsyncGPUReadbackRequest::GetDepth_Injected");
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x00085D45 File Offset: 0x00083F45
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr, ref this));
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x00085D57 File Offset: 0x00083F57
		public void Update()
		{
			AsyncGPUReadbackRequest.Update_Injected(ref this);
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x00085D5F File Offset: 0x00083F5F
		public void WaitForCompletion()
		{
			AsyncGPUReadbackRequest.WaitForCompletion_Injected(ref this);
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06002A05 RID: 10757 RVA: 0x00085D68 File Offset: 0x00083F68
		public int depth
		{
			get
			{
				return this.GetDepth();
			}
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x00085D80 File Offset: 0x00083F80
		public int GetDepth()
		{
			return AsyncGPUReadbackRequest.GetDepth_Injected(ref this);
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x00085D88 File Offset: 0x00083F88
		public static void Update_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			AsyncGPUReadbackRequest.Update_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x00085D98 File Offset: 0x00083F98
		public static void WaitForCompletion_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			AsyncGPUReadbackRequest.WaitForCompletion_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x00085DA8 File Offset: 0x00083FA8
		public static int GetDepth_Injected(ref AsyncGPUReadbackRequest _unity_self)
		{
			return AsyncGPUReadbackRequest.GetDepth_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x0400188E RID: 6286
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x0400188F RID: 6287
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04001890 RID: 6288
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_NativeArray_1_T_Int32_0;

		// Token: 0x04001891 RID: 6289
		private static readonly IntPtr NativeMethodInfoPtr_get_done_Public_get_Boolean_0;

		// Token: 0x04001892 RID: 6290
		private static readonly IntPtr NativeMethodInfoPtr_get_hasError_Public_get_Boolean_0;

		// Token: 0x04001893 RID: 6291
		private static readonly IntPtr NativeMethodInfoPtr_get_layerCount_Public_get_Int32_0;

		// Token: 0x04001894 RID: 6292
		private static readonly IntPtr NativeMethodInfoPtr_get_layerDataSize_Public_get_Int32_0;

		// Token: 0x04001895 RID: 6293
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Int32_0;

		// Token: 0x04001896 RID: 6294
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Int32_0;

		// Token: 0x04001897 RID: 6295
		private static readonly IntPtr NativeMethodInfoPtr_IsDone_Private_Boolean_0;

		// Token: 0x04001898 RID: 6296
		private static readonly IntPtr NativeMethodInfoPtr_HasError_Private_Boolean_0;

		// Token: 0x04001899 RID: 6297
		private static readonly IntPtr NativeMethodInfoPtr_GetLayerCount_Private_Int32_0;

		// Token: 0x0400189A RID: 6298
		private static readonly IntPtr NativeMethodInfoPtr_GetLayerDataSize_Private_Int32_0;

		// Token: 0x0400189B RID: 6299
		private static readonly IntPtr NativeMethodInfoPtr_GetWidth_Private_Int32_0;

		// Token: 0x0400189C RID: 6300
		private static readonly IntPtr NativeMethodInfoPtr_GetHeight_Private_Int32_0;

		// Token: 0x0400189D RID: 6301
		private static readonly IntPtr NativeMethodInfoPtr_SetScriptingCallback_Internal_Void_Action_1_AsyncGPUReadbackRequest_0;

		// Token: 0x0400189E RID: 6302
		private static readonly IntPtr NativeMethodInfoPtr_GetDataRaw_Private_IntPtr_Int32_0;

		// Token: 0x0400189F RID: 6303
		private static readonly IntPtr NativeMethodInfoPtr_IsDone_Injected_Private_Static_Boolean_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A0 RID: 6304
		private static readonly IntPtr NativeMethodInfoPtr_HasError_Injected_Private_Static_Boolean_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A1 RID: 6305
		private static readonly IntPtr NativeMethodInfoPtr_GetLayerCount_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A2 RID: 6306
		private static readonly IntPtr NativeMethodInfoPtr_GetLayerDataSize_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A3 RID: 6307
		private static readonly IntPtr NativeMethodInfoPtr_GetWidth_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A4 RID: 6308
		private static readonly IntPtr NativeMethodInfoPtr_GetHeight_Injected_Private_Static_Int32_byref_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A5 RID: 6309
		private static readonly IntPtr NativeMethodInfoPtr_SetScriptingCallback_Injected_Private_Static_Void_byref_AsyncGPUReadbackRequest_Action_1_AsyncGPUReadbackRequest_0;

		// Token: 0x040018A6 RID: 6310
		private static readonly IntPtr NativeMethodInfoPtr_GetDataRaw_Injected_Private_Static_IntPtr_byref_AsyncGPUReadbackRequest_Int32_0;

		// Token: 0x040018A7 RID: 6311
		[FieldOffset(0)]
		public IntPtr m_Ptr;

		// Token: 0x040018A8 RID: 6312
		[FieldOffset(8)]
		public int m_Version;

		// Token: 0x040018A9 RID: 6313
		private static readonly AsyncGPUReadbackRequest.Update_InjectedDelegate Update_InjectedDelegateField;

		// Token: 0x040018AA RID: 6314
		private static readonly AsyncGPUReadbackRequest.WaitForCompletion_InjectedDelegate WaitForCompletion_InjectedDelegateField;

		// Token: 0x040018AB RID: 6315
		private static readonly AsyncGPUReadbackRequest.GetDepth_InjectedDelegate GetDepth_InjectedDelegateField;

		// Token: 0x02000806 RID: 2054
		private sealed class MethodInfoStoreGeneric_GetData_Public_NativeArray_1_T_Int32_0<T>
		{
			// Token: 0x040018AC RID: 6316
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AsyncGPUReadbackRequest.NativeMethodInfoPtr_GetData_Public_NativeArray_1_T_Int32_0, Il2CppClassPointerStore<AsyncGPUReadbackRequest>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000807 RID: 2055
		// (Invoke) Token: 0x06002A0C RID: 10764
		private delegate void Update_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000808 RID: 2056
		// (Invoke) Token: 0x06002A0E RID: 10766
		private delegate void WaitForCompletion_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000809 RID: 2057
		// (Invoke) Token: 0x06002A10 RID: 10768
		private delegate int GetDepth_InjectedDelegate(IntPtr _unity_self);
	}
}
