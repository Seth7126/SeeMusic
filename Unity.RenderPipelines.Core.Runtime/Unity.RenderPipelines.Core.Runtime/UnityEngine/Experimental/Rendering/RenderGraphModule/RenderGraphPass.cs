using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x0200005C RID: 92
	public class RenderGraphPass : Object
	{
		// Token: 0x06000531 RID: 1329 RVA: 0x000181B8 File Offset: 0x000163B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926331, XrefRangeEnd = 926333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderFunc<PassData> GetExecuteDelegate<PassData>() where PassData : class, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.MethodInfoStoreGeneric_GetExecuteDelegate_Public_RenderFunc_1_PassData_0<PassData>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderFunc<PassData>>(intPtr3) : null;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00018210 File Offset: 0x00016410
		[CallerCount(0)]
		public unsafe virtual void Execute(RenderGraphContext renderGraphContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderGraphContext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphPass.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_RenderGraphContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00018274 File Offset: 0x00016474
		[CallerCount(0)]
		public unsafe virtual void Release(RenderGraphObjectPool pool)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphPass.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_RenderGraphObjectPool_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000182D8 File Offset: 0x000164D8
		[CallerCount(0)]
		public unsafe virtual bool HasRenderFunc()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphPass.NativeMethodInfoPtr_HasRenderFunc_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00018334 File Offset: 0x00016534
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x00018380 File Offset: 0x00016580
		public unsafe string name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_name_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x000183DC File Offset: 0x000165DC
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001842C File Offset: 0x0001662C
		public unsafe int index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_index_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_index_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00018480 File Offset: 0x00016680
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000184D8 File Offset: 0x000166D8
		public unsafe ProfilingSampler customSampler
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_customSampler_Public_get_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_customSampler_Protected_set_Void_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00018534 File Offset: 0x00016734
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00018584 File Offset: 0x00016784
		public unsafe bool enableAsyncCompute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_enableAsyncCompute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_enableAsyncCompute_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000185D8 File Offset: 0x000167D8
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00018628 File Offset: 0x00016828
		public unsafe bool allowPassCulling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_allowPassCulling_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_allowPassCulling_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001867C File Offset: 0x0001687C
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x000186CC File Offset: 0x000168CC
		public unsafe TextureHandle depthBuffer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_depthBuffer_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_depthBuffer_Protected_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00018720 File Offset: 0x00016920
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00018778 File Offset: 0x00016978
		public unsafe Il2CppStructArray<TextureHandle> colorBuffers
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_colorBuffers_Public_get_Il2CppStructArray_1_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TextureHandle>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_colorBuffers_Protected_set_Void_Il2CppStructArray_1_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000187D4 File Offset: 0x000169D4
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00018824 File Offset: 0x00016A24
		public unsafe int colorBufferMaxIndex
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_colorBufferMaxIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_colorBufferMaxIndex_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00018878 File Offset: 0x00016A78
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x000188C8 File Offset: 0x00016AC8
		public unsafe int refCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_refCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_refCount_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001891C File Offset: 0x00016B1C
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001896C File Offset: 0x00016B6C
		public unsafe bool generateDebugData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_generateDebugData_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_generateDebugData_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x000189C0 File Offset: 0x00016BC0
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00018A10 File Offset: 0x00016C10
		public unsafe bool allowRendererListCulling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_get_allowRendererListCulling_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_set_allowRendererListCulling_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00018A64 File Offset: 0x00016C64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926384, RefRangeEnd = 926385, XrefRangeStart = 926333, XrefRangeEnd = 926384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphPass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00018AB0 File Offset: 0x00016CB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926409, RefRangeEnd = 926411, XrefRangeStart = 926385, XrefRangeEnd = 926409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00018AF4 File Offset: 0x00016CF4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 926419, RefRangeEnd = 926428, XrefRangeStart = 926411, XrefRangeEnd = 926419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddResourceWrite([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_AddResourceWrite_Public_Void_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00018B4C File Offset: 0x00016D4C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 926436, RefRangeEnd = 926441, XrefRangeStart = 926428, XrefRangeEnd = 926436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddResourceRead([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_AddResourceRead_Public_Void_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00018BA4 File Offset: 0x00016DA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 926449, RefRangeEnd = 926453, XrefRangeStart = 926441, XrefRangeEnd = 926449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTransientResource([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_AddTransientResource_Public_Void_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00018BFC File Offset: 0x00016DFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926455, RefRangeEnd = 926457, XrefRangeStart = 926453, XrefRangeEnd = 926455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UseRendererList(RendererListHandle rendererList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_UseRendererList_Public_Void_RendererListHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00018C50 File Offset: 0x00016E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926457, XrefRangeEnd = 926459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DependsOnRendererList(RendererListHandle rendererList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_DependsOnRendererList_Public_Void_RendererListHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00018CA4 File Offset: 0x00016EA4
		[CallerCount(0)]
		public unsafe void EnableAsyncCompute(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_EnableAsyncCompute_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00018CF8 File Offset: 0x00016EF8
		[CallerCount(0)]
		public unsafe void AllowPassCulling(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_AllowPassCulling_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00018D4C File Offset: 0x00016F4C
		[CallerCount(0)]
		public unsafe void AllowRendererListCulling(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_AllowRendererListCulling_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00018DA0 File Offset: 0x00016FA0
		[CallerCount(0)]
		public unsafe void GenerateDebugData(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_GenerateDebugData_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00018DF4 File Offset: 0x00016FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926459, XrefRangeEnd = 926464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColorBuffer(TextureHandle resource, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_SetColorBuffer_Public_Void_TextureHandle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00018E5C File Offset: 0x0001705C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926464, XrefRangeEnd = 926466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDepthBuffer(TextureHandle resource, DepthAccess flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resource;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphPass.NativeMethodInfoPtr_SetDepthBuffer_Public_Void_TextureHandle_DepthAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00018EC4 File Offset: 0x000170C4
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphPass()
		{
			Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr);
			RenderGraphPass.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<name>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<index>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_ProfilingSampler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<customSampler>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<enableAsyncCompute>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<allowPassCulling>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_TextureHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<depthBuffer>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_TextureHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<colorBuffers>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<colorBufferMaxIndex>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<refCount>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<generateDebugData>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "<allowRendererListCulling>k__BackingField");
			RenderGraphPass.NativeFieldInfoPtr_resourceReadLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "resourceReadLists");
			RenderGraphPass.NativeFieldInfoPtr_resourceWriteLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "resourceWriteLists");
			RenderGraphPass.NativeFieldInfoPtr_transientResourceList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "transientResourceList");
			RenderGraphPass.NativeFieldInfoPtr_usedRendererListList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "usedRendererListList");
			RenderGraphPass.NativeFieldInfoPtr_dependsOnRendererListList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, "dependsOnRendererListList");
			RenderGraphPass.NativeMethodInfoPtr_GetExecuteDelegate_Public_RenderFunc_1_PassData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663744);
			RenderGraphPass.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663745);
			RenderGraphPass.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_RenderGraphObjectPool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663746);
			RenderGraphPass.NativeMethodInfoPtr_HasRenderFunc_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663747);
			RenderGraphPass.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663748);
			RenderGraphPass.NativeMethodInfoPtr_set_name_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663749);
			RenderGraphPass.NativeMethodInfoPtr_get_index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663750);
			RenderGraphPass.NativeMethodInfoPtr_set_index_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663751);
			RenderGraphPass.NativeMethodInfoPtr_get_customSampler_Public_get_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663752);
			RenderGraphPass.NativeMethodInfoPtr_set_customSampler_Protected_set_Void_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663753);
			RenderGraphPass.NativeMethodInfoPtr_get_enableAsyncCompute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663754);
			RenderGraphPass.NativeMethodInfoPtr_set_enableAsyncCompute_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663755);
			RenderGraphPass.NativeMethodInfoPtr_get_allowPassCulling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663756);
			RenderGraphPass.NativeMethodInfoPtr_set_allowPassCulling_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663757);
			RenderGraphPass.NativeMethodInfoPtr_get_depthBuffer_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663758);
			RenderGraphPass.NativeMethodInfoPtr_set_depthBuffer_Protected_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663759);
			RenderGraphPass.NativeMethodInfoPtr_get_colorBuffers_Public_get_Il2CppStructArray_1_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663760);
			RenderGraphPass.NativeMethodInfoPtr_set_colorBuffers_Protected_set_Void_Il2CppStructArray_1_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663761);
			RenderGraphPass.NativeMethodInfoPtr_get_colorBufferMaxIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663762);
			RenderGraphPass.NativeMethodInfoPtr_set_colorBufferMaxIndex_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663763);
			RenderGraphPass.NativeMethodInfoPtr_get_refCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663764);
			RenderGraphPass.NativeMethodInfoPtr_set_refCount_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663765);
			RenderGraphPass.NativeMethodInfoPtr_get_generateDebugData_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663766);
			RenderGraphPass.NativeMethodInfoPtr_set_generateDebugData_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663767);
			RenderGraphPass.NativeMethodInfoPtr_get_allowRendererListCulling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663768);
			RenderGraphPass.NativeMethodInfoPtr_set_allowRendererListCulling_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663769);
			RenderGraphPass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663770);
			RenderGraphPass.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663771);
			RenderGraphPass.NativeMethodInfoPtr_AddResourceWrite_Public_Void_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663772);
			RenderGraphPass.NativeMethodInfoPtr_AddResourceRead_Public_Void_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663773);
			RenderGraphPass.NativeMethodInfoPtr_AddTransientResource_Public_Void_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663774);
			RenderGraphPass.NativeMethodInfoPtr_UseRendererList_Public_Void_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663775);
			RenderGraphPass.NativeMethodInfoPtr_DependsOnRendererList_Public_Void_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663776);
			RenderGraphPass.NativeMethodInfoPtr_EnableAsyncCompute_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663777);
			RenderGraphPass.NativeMethodInfoPtr_AllowPassCulling_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663778);
			RenderGraphPass.NativeMethodInfoPtr_AllowRendererListCulling_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663779);
			RenderGraphPass.NativeMethodInfoPtr_GenerateDebugData_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663780);
			RenderGraphPass.NativeMethodInfoPtr_SetColorBuffer_Public_Void_TextureHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663781);
			RenderGraphPass.NativeMethodInfoPtr_SetDepthBuffer_Public_Void_TextureHandle_DepthAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr, 100663782);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00019340 File Offset: 0x00017540
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00019369 File Offset: 0x00017569
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00019390 File Offset: 0x00017590
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x000193B8 File Offset: 0x000175B8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x000193DC File Offset: 0x000175DC
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x00019410 File Offset: 0x00017610
		public unsafe ProfilingSampler field_Private_ProfilingSampler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_ProfilingSampler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_ProfilingSampler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00019438 File Offset: 0x00017638
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00019460 File Offset: 0x00017660
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00019484 File Offset: 0x00017684
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x000194AC File Offset: 0x000176AC
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x000194D0 File Offset: 0x000176D0
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x000194F8 File Offset: 0x000176F8
		public unsafe TextureHandle field_Private_TextureHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_TextureHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_TextureHandle_0)) = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001951C File Offset: 0x0001771C
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00019550 File Offset: 0x00017750
		public unsafe Il2CppStructArray<TextureHandle> field_Private_Il2CppStructArray_1_TextureHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_TextureHandle_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TextureHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_TextureHandle_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00019578 File Offset: 0x00017778
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x000195A0 File Offset: 0x000177A0
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x000195C4 File Offset: 0x000177C4
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x000195EC File Offset: 0x000177EC
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00019610 File Offset: 0x00017810
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00019638 File Offset: 0x00017838
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001965C File Offset: 0x0001785C
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00019684 File Offset: 0x00017884
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x000196A8 File Offset: 0x000178A8
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x000196DC File Offset: 0x000178DC
		public unsafe Il2CppReferenceArray<List<ResourceHandle>> resourceReadLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_resourceReadLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<ResourceHandle>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_resourceReadLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x00019704 File Offset: 0x00017904
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x00019738 File Offset: 0x00017938
		public unsafe Il2CppReferenceArray<List<ResourceHandle>> resourceWriteLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_resourceWriteLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<ResourceHandle>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_resourceWriteLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00019760 File Offset: 0x00017960
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x00019794 File Offset: 0x00017994
		public unsafe Il2CppReferenceArray<List<ResourceHandle>> transientResourceList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_transientResourceList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<ResourceHandle>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_transientResourceList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x000197BC File Offset: 0x000179BC
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x000197F0 File Offset: 0x000179F0
		public unsafe List<RendererListHandle> usedRendererListList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_usedRendererListList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RendererListHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_usedRendererListList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00019818 File Offset: 0x00017A18
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x0001984C File Offset: 0x00017A4C
		public unsafe List<RendererListHandle> dependsOnRendererListList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_dependsOnRendererListList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RendererListHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphPass.NativeFieldInfoPtr_dependsOnRendererListList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProfilingSampler_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_TextureHandle_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeFieldInfoPtr_resourceReadLists;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeFieldInfoPtr_resourceWriteLists;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeFieldInfoPtr_transientResourceList;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeFieldInfoPtr_usedRendererListList;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeFieldInfoPtr_dependsOnRendererListList;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_GetExecuteDelegate_Public_RenderFunc_1_PassData_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_RenderGraphContext_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_RenderGraphObjectPool_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_HasRenderFunc_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Protected_set_Void_String_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_get_index_Public_get_Int32_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_set_index_Protected_set_Void_Int32_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_get_customSampler_Public_get_ProfilingSampler_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_set_customSampler_Protected_set_Void_ProfilingSampler_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_get_enableAsyncCompute_Public_get_Boolean_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_set_enableAsyncCompute_Protected_set_Void_Boolean_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_get_allowPassCulling_Public_get_Boolean_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_set_allowPassCulling_Protected_set_Void_Boolean_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_get_depthBuffer_Public_get_TextureHandle_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_set_depthBuffer_Protected_set_Void_TextureHandle_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_get_colorBuffers_Public_get_Il2CppStructArray_1_TextureHandle_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_set_colorBuffers_Protected_set_Void_Il2CppStructArray_1_TextureHandle_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_get_colorBufferMaxIndex_Public_get_Int32_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_set_colorBufferMaxIndex_Protected_set_Void_Int32_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_get_refCount_Public_get_Int32_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_set_refCount_Protected_set_Void_Int32_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_get_generateDebugData_Public_get_Boolean_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_set_generateDebugData_Protected_set_Void_Boolean_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_get_allowRendererListCulling_Public_get_Boolean_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_set_allowRendererListCulling_Protected_set_Void_Boolean_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_AddResourceWrite_Public_Void_byref_ResourceHandle_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_AddResourceRead_Public_Void_byref_ResourceHandle_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_AddTransientResource_Public_Void_byref_ResourceHandle_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_UseRendererList_Public_Void_RendererListHandle_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_DependsOnRendererList_Public_Void_RendererListHandle_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_EnableAsyncCompute_Public_Void_Boolean_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_AllowPassCulling_Public_Void_Boolean_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_AllowRendererListCulling_Public_Void_Boolean_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_GenerateDebugData_Public_Void_Boolean_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_SetColorBuffer_Public_Void_TextureHandle_Int32_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_SetDepthBuffer_Public_Void_TextureHandle_DepthAccess_0;

		// Token: 0x0200005D RID: 93
		private sealed class MethodInfoStoreGeneric_GetExecuteDelegate_Public_RenderFunc_1_PassData_0<PassData>
		{
			// Token: 0x040003D2 RID: 978
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraphPass.NativeMethodInfoPtr_GetExecuteDelegate_Public_RenderFunc_1_PassData_0, Il2CppClassPointerStore<RenderGraphPass>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<PassData>.NativeClassPtr)) }))));
		}
	}
}
