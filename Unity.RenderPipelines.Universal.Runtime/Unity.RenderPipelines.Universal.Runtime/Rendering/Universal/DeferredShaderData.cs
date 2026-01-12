using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000D3 RID: 211
	public class DeferredShaderData : Object
	{
		// Token: 0x06000C88 RID: 3208 RVA: 0x00039AB0 File Offset: 0x00037CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730919, XrefRangeEnd = 730932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeferredShaderData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00039AFC File Offset: 0x00037CFC
		public unsafe static DeferredShaderData instance
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 730952, RefRangeEnd = 730962, XrefRangeStart = 730932, XrefRangeEnd = 730952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_get_instance_Internal_Static_get_DeferredShaderData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeferredShaderData>(intPtr3) : null;
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00039B44 File Offset: 0x00037D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730968, RefRangeEnd = 730969, XrefRangeStart = 730962, XrefRangeEnd = 730968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00039B88 File Offset: 0x00037D88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622144, RefRangeEnd = 622145, XrefRangeStart = 622144, XrefRangeEnd = 622145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_ResetBuffers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00039BCC File Offset: 0x00037DCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730972, RefRangeEnd = 730973, XrefRangeStart = 730969, XrefRangeEnd = 730972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<PreTile> GetPreTiles(int level, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_GetPreTiles_Internal_NativeArray_1_PreTile_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<PreTile>(intPtr);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00039C3C File Offset: 0x00037E3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 730978, RefRangeEnd = 730980, XrefRangeStart = 730973, XrefRangeEnd = 730978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer ReserveBuffer<T>(int count, bool asCBuffer) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref asCBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.MethodInfoStoreGeneric_ReserveBuffer_Internal_ComputeBuffer_Int32_Boolean_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00039CB8 File Offset: 0x00037EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730982, RefRangeEnd = 730983, XrefRangeStart = 730980, XrefRangeEnd = 730982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<T> GetOrUpdateNativeArray<T>(ref Il2CppReferenceArray<NativeArray<T>> nativeArrays, int level, int count) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(nativeArrays);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.MethodInfoStoreGeneric_GetOrUpdateNativeArray_Private_NativeArray_1_T_byref_Il2CppReferenceArray_1_NativeArray_1_T_Int32_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<T>(intPtr);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00039D44 File Offset: 0x00037F44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730985, RefRangeEnd = 730986, XrefRangeStart = 730983, XrefRangeEnd = 730985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeNativeArrays<T>(ref Il2CppReferenceArray<NativeArray<T>> nativeArrays) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(nativeArrays);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.MethodInfoStoreGeneric_DisposeNativeArrays_Private_Void_byref_Il2CppReferenceArray_1_NativeArray_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00039DA0 File Offset: 0x00037FA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731005, RefRangeEnd = 731006, XrefRangeStart = 730986, XrefRangeEnd = 731005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetOrUpdateBuffer(int count, int stride, bool isConstantBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isConstantBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_GetOrUpdateBuffer_Private_ComputeBuffer_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00039E30 File Offset: 0x00038030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731006, XrefRangeEnd = 731012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeBuffers(Il2CppObjectBase buffers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_DisposeBuffers_Private_Void_Il2CppObjectBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00039E8C File Offset: 0x0003808C
		[CallerCount(0)]
		public unsafe static bool IsLessCircular(uint a, uint b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_IsLessCircular_Private_Static_Boolean_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00039EF4 File Offset: 0x000380F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731012, RefRangeEnd = 731013, XrefRangeStart = 731012, XrefRangeEnd = 731012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Align(int s, int alignment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredShaderData.NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00039F5C File Offset: 0x0003815C
		// Note: this type is marked as 'beforefieldinit'.
		static DeferredShaderData()
		{
			Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DeferredShaderData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr);
			DeferredShaderData.NativeFieldInfoPtr_m_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_Instance");
			DeferredShaderData.NativeFieldInfoPtr_m_PreTiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_PreTiles");
			DeferredShaderData.NativeFieldInfoPtr_m_Buffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_Buffers");
			DeferredShaderData.NativeFieldInfoPtr_m_BufferInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_BufferInfos");
			DeferredShaderData.NativeFieldInfoPtr_m_BufferCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_BufferCount");
			DeferredShaderData.NativeFieldInfoPtr_m_CachedBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_CachedBufferIndex");
			DeferredShaderData.NativeFieldInfoPtr_m_FrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "m_FrameIndex");
			DeferredShaderData.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664536);
			DeferredShaderData.NativeMethodInfoPtr_get_instance_Internal_Static_get_DeferredShaderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664537);
			DeferredShaderData.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664538);
			DeferredShaderData.NativeMethodInfoPtr_ResetBuffers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664539);
			DeferredShaderData.NativeMethodInfoPtr_GetPreTiles_Internal_NativeArray_1_PreTile_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664540);
			DeferredShaderData.NativeMethodInfoPtr_ReserveBuffer_Internal_ComputeBuffer_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664541);
			DeferredShaderData.NativeMethodInfoPtr_GetOrUpdateNativeArray_Private_NativeArray_1_T_byref_Il2CppReferenceArray_1_NativeArray_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664542);
			DeferredShaderData.NativeMethodInfoPtr_DisposeNativeArrays_Private_Void_byref_Il2CppReferenceArray_1_NativeArray_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664543);
			DeferredShaderData.NativeMethodInfoPtr_GetOrUpdateBuffer_Private_ComputeBuffer_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664544);
			DeferredShaderData.NativeMethodInfoPtr_DisposeBuffers_Private_Void_Il2CppObjectBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664545);
			DeferredShaderData.NativeMethodInfoPtr_IsLessCircular_Private_Static_Boolean_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664546);
			DeferredShaderData.NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, 100664547);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DeferredShaderData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0003A108 File Offset: 0x00038308
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0003A133 File Offset: 0x00038333
		public unsafe static DeferredShaderData m_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredShaderData.NativeFieldInfoPtr_m_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeferredShaderData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredShaderData.NativeFieldInfoPtr_m_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0003A148 File Offset: 0x00038348
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0003A17C File Offset: 0x0003837C
		public unsafe Il2CppReferenceArray<NativeArray<PreTile>> m_PreTiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_PreTiles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<NativeArray<PreTile>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_PreTiles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0003A1A4 File Offset: 0x000383A4
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x0003A1D8 File Offset: 0x000383D8
		public unsafe Il2CppReferenceArray<ComputeBuffer> m_Buffers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_Buffers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ComputeBuffer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_Buffers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0003A200 File Offset: 0x00038400
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x0003A234 File Offset: 0x00038434
		public unsafe Il2CppStructArray<DeferredShaderData.ComputeBufferInfo> m_BufferInfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_BufferInfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<DeferredShaderData.ComputeBufferInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_BufferInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0003A25C File Offset: 0x0003845C
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x0003A284 File Offset: 0x00038484
		public unsafe int m_BufferCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_BufferCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_BufferCount)) = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0003A2A8 File Offset: 0x000384A8
		// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x0003A2D0 File Offset: 0x000384D0
		public unsafe int m_CachedBufferIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_CachedBufferIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_CachedBufferIndex)) = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0003A2F4 File Offset: 0x000384F4
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x0003A31C File Offset: 0x0003851C
		public unsafe uint m_FrameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_FrameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredShaderData.NativeFieldInfoPtr_m_FrameIndex)) = value;
			}
		}

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeFieldInfoPtr_m_Instance;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeFieldInfoPtr_m_PreTiles;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeFieldInfoPtr_m_Buffers;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeFieldInfoPtr_m_BufferInfos;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeFieldInfoPtr_m_BufferCount;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedBufferIndex;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameIndex;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Internal_Static_get_DeferredShaderData_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeMethodInfoPtr_ResetBuffers_Internal_Void_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeMethodInfoPtr_GetPreTiles_Internal_NativeArray_1_PreTile_Int32_Int32_0;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeMethodInfoPtr_ReserveBuffer_Internal_ComputeBuffer_Int32_Boolean_0;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeMethodInfoPtr_GetOrUpdateNativeArray_Private_NativeArray_1_T_byref_Il2CppReferenceArray_1_NativeArray_1_T_Int32_Int32_0;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeMethodInfoPtr_DisposeNativeArrays_Private_Void_byref_Il2CppReferenceArray_1_NativeArray_1_T_0;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_GetOrUpdateBuffer_Private_ComputeBuffer_Int32_Int32_Boolean_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_DisposeBuffers_Private_Void_Il2CppObjectBase_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeMethodInfoPtr_IsLessCircular_Private_Static_Boolean_UInt32_UInt32_0;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0;

		// Token: 0x020000D4 RID: 212
		[StructLayout(2)]
		public struct ComputeBufferInfo
		{
			// Token: 0x06000CA4 RID: 3236 RVA: 0x0003A340 File Offset: 0x00038540
			// Note: this type is marked as 'beforefieldinit'.
			static ComputeBufferInfo()
			{
				Il2CppClassPointerStore<DeferredShaderData.ComputeBufferInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr, "ComputeBufferInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredShaderData.ComputeBufferInfo>.NativeClassPtr);
				DeferredShaderData.ComputeBufferInfo.NativeFieldInfoPtr_frameUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData.ComputeBufferInfo>.NativeClassPtr, "frameUsed");
				DeferredShaderData.ComputeBufferInfo.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredShaderData.ComputeBufferInfo>.NativeClassPtr, "type");
			}

			// Token: 0x06000CA5 RID: 3237 RVA: 0x0003A393 File Offset: 0x00038593
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DeferredShaderData.ComputeBufferInfo>.NativeClassPtr, ref this));
			}

			// Token: 0x0400091F RID: 2335
			private static readonly IntPtr NativeFieldInfoPtr_frameUsed;

			// Token: 0x04000920 RID: 2336
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000921 RID: 2337
			[FieldOffset(0)]
			public uint frameUsed;

			// Token: 0x04000922 RID: 2338
			[FieldOffset(4)]
			public ComputeBufferType type;
		}

		// Token: 0x020000D5 RID: 213
		private sealed class MethodInfoStoreGeneric_ReserveBuffer_Internal_ComputeBuffer_Int32_Boolean_0<T>
		{
			// Token: 0x04000923 RID: 2339
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DeferredShaderData.NativeMethodInfoPtr_ReserveBuffer_Internal_ComputeBuffer_Int32_Boolean_0, Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D6 RID: 214
		private sealed class MethodInfoStoreGeneric_GetOrUpdateNativeArray_Private_NativeArray_1_T_byref_Il2CppReferenceArray_1_NativeArray_1_T_Int32_Int32_0<T>
		{
			// Token: 0x04000924 RID: 2340
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DeferredShaderData.NativeMethodInfoPtr_GetOrUpdateNativeArray_Private_NativeArray_1_T_byref_Il2CppReferenceArray_1_NativeArray_1_T_Int32_Int32_0, Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D7 RID: 215
		private sealed class MethodInfoStoreGeneric_DisposeNativeArrays_Private_Void_byref_Il2CppReferenceArray_1_NativeArray_1_T_0<T>
		{
			// Token: 0x04000925 RID: 2341
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DeferredShaderData.NativeMethodInfoPtr_DisposeNativeArrays_Private_Void_byref_Il2CppReferenceArray_1_NativeArray_1_T_0, Il2CppClassPointerStore<DeferredShaderData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
