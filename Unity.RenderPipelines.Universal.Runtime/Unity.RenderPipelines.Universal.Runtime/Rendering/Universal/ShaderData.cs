using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200013F RID: 319
	public class ShaderData : Object
	{
		// Token: 0x0600125A RID: 4698 RVA: 0x00052CB0 File Offset: 0x00050EB0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShaderData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00052CFC File Offset: 0x00050EFC
		public unsafe static ShaderData instance
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 736085, RefRangeEnd = 736093, XrefRangeStart = 736077, XrefRangeEnd = 736085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_get_instance_Internal_Static_get_ShaderData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShaderData>(intPtr3) : null;
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00052D44 File Offset: 0x00050F44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736101, RefRangeEnd = 736102, XrefRangeStart = 736093, XrefRangeEnd = 736101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00052D88 File Offset: 0x00050F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736105, RefRangeEnd = 736106, XrefRangeStart = 736102, XrefRangeEnd = 736105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetLightDataBuffer(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_GetLightDataBuffer_Internal_ComputeBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00052DF0 File Offset: 0x00050FF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 736109, RefRangeEnd = 736112, XrefRangeStart = 736106, XrefRangeEnd = 736109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetLightIndicesBuffer(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_GetLightIndicesBuffer_Internal_ComputeBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00052E58 File Offset: 0x00051058
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736115, RefRangeEnd = 736117, XrefRangeStart = 736112, XrefRangeEnd = 736115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetAdditionalLightShadowParamsStructuredBuffer(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_GetAdditionalLightShadowParamsStructuredBuffer_Internal_ComputeBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00052EC0 File Offset: 0x000510C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736120, RefRangeEnd = 736121, XrefRangeStart = 736117, XrefRangeEnd = 736120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetAdditionalLightShadowSliceMatricesStructuredBuffer(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_GetAdditionalLightShadowSliceMatricesStructuredBuffer_Internal_ComputeBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00052F28 File Offset: 0x00051128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736131, RefRangeEnd = 736132, XrefRangeStart = 736121, XrefRangeEnd = 736131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetOrUpdateBuffer<T>(ref ComputeBuffer buffer, int size) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ShaderData.MethodInfoStoreGeneric_GetOrUpdateBuffer_Private_ComputeBuffer_byref_ComputeBuffer_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			buffer = ((intPtr4 == 0) ? null : new ComputeBuffer(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr5) : null;
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x00052FC8 File Offset: 0x000511C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736132, XrefRangeEnd = 736134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeBuffer(ref ComputeBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ShaderData.NativeMethodInfoPtr_DisposeBuffer_Private_Void_byref_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				buffer = ((intPtr4 == 0) ? null : new ComputeBuffer(intPtr4));
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00053044 File Offset: 0x00051244
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderData()
		{
			Il2CppClassPointerStore<ShaderData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShaderData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderData>.NativeClassPtr);
			ShaderData.NativeFieldInfoPtr_m_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, "m_Instance");
			ShaderData.NativeFieldInfoPtr_m_LightDataBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, "m_LightDataBuffer");
			ShaderData.NativeFieldInfoPtr_m_LightIndicesBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, "m_LightIndicesBuffer");
			ShaderData.NativeFieldInfoPtr_m_AdditionalLightShadowParamsStructuredBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, "m_AdditionalLightShadowParamsStructuredBuffer");
			ShaderData.NativeFieldInfoPtr_m_AdditionalLightShadowSliceMatricesStructuredBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, "m_AdditionalLightShadowSliceMatricesStructuredBuffer");
			ShaderData.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665037);
			ShaderData.NativeMethodInfoPtr_get_instance_Internal_Static_get_ShaderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665038);
			ShaderData.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665039);
			ShaderData.NativeMethodInfoPtr_GetLightDataBuffer_Internal_ComputeBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665040);
			ShaderData.NativeMethodInfoPtr_GetLightIndicesBuffer_Internal_ComputeBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665041);
			ShaderData.NativeMethodInfoPtr_GetAdditionalLightShadowParamsStructuredBuffer_Internal_ComputeBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665042);
			ShaderData.NativeMethodInfoPtr_GetAdditionalLightShadowSliceMatricesStructuredBuffer_Internal_ComputeBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665043);
			ShaderData.NativeMethodInfoPtr_GetOrUpdateBuffer_Private_ComputeBuffer_byref_ComputeBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665044);
			ShaderData.NativeMethodInfoPtr_DisposeBuffer_Private_Void_byref_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderData>.NativeClassPtr, 100665045);
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShaderData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x0005318C File Offset: 0x0005138C
		// (set) Token: 0x06001266 RID: 4710 RVA: 0x000531B7 File Offset: 0x000513B7
		public unsafe static ShaderData m_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderData.NativeFieldInfoPtr_m_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShaderData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderData.NativeFieldInfoPtr_m_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x000531CC File Offset: 0x000513CC
		// (set) Token: 0x06001268 RID: 4712 RVA: 0x00053200 File Offset: 0x00051400
		public unsafe ComputeBuffer m_LightDataBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_LightDataBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_LightDataBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x00053228 File Offset: 0x00051428
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x0005325C File Offset: 0x0005145C
		public unsafe ComputeBuffer m_LightIndicesBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_LightIndicesBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_LightIndicesBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x00053284 File Offset: 0x00051484
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x000532B8 File Offset: 0x000514B8
		public unsafe ComputeBuffer m_AdditionalLightShadowParamsStructuredBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_AdditionalLightShadowParamsStructuredBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_AdditionalLightShadowParamsStructuredBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x000532E0 File Offset: 0x000514E0
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x00053314 File Offset: 0x00051514
		public unsafe ComputeBuffer m_AdditionalLightShadowSliceMatricesStructuredBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_AdditionalLightShadowSliceMatricesStructuredBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderData.NativeFieldInfoPtr_m_AdditionalLightShadowSliceMatricesStructuredBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeFieldInfoPtr_m_Instance;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeFieldInfoPtr_m_LightDataBuffer;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeFieldInfoPtr_m_LightIndicesBuffer;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightShadowParamsStructuredBuffer;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightShadowSliceMatricesStructuredBuffer;

		// Token: 0x04000D22 RID: 3362
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000D23 RID: 3363
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Internal_Static_get_ShaderData_0;

		// Token: 0x04000D24 RID: 3364
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000D25 RID: 3365
		private static readonly IntPtr NativeMethodInfoPtr_GetLightDataBuffer_Internal_ComputeBuffer_Int32_0;

		// Token: 0x04000D26 RID: 3366
		private static readonly IntPtr NativeMethodInfoPtr_GetLightIndicesBuffer_Internal_ComputeBuffer_Int32_0;

		// Token: 0x04000D27 RID: 3367
		private static readonly IntPtr NativeMethodInfoPtr_GetAdditionalLightShadowParamsStructuredBuffer_Internal_ComputeBuffer_Int32_0;

		// Token: 0x04000D28 RID: 3368
		private static readonly IntPtr NativeMethodInfoPtr_GetAdditionalLightShadowSliceMatricesStructuredBuffer_Internal_ComputeBuffer_Int32_0;

		// Token: 0x04000D29 RID: 3369
		private static readonly IntPtr NativeMethodInfoPtr_GetOrUpdateBuffer_Private_ComputeBuffer_byref_ComputeBuffer_Int32_0;

		// Token: 0x04000D2A RID: 3370
		private static readonly IntPtr NativeMethodInfoPtr_DisposeBuffer_Private_Void_byref_ComputeBuffer_0;

		// Token: 0x02000140 RID: 320
		private sealed class MethodInfoStoreGeneric_GetOrUpdateBuffer_Private_ComputeBuffer_byref_ComputeBuffer_Int32_0<T>
		{
			// Token: 0x04000D2B RID: 3371
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ShaderData.NativeMethodInfoPtr_GetOrUpdateBuffer_Private_ComputeBuffer_byref_ComputeBuffer_Int32_0, Il2CppClassPointerStore<ShaderData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
