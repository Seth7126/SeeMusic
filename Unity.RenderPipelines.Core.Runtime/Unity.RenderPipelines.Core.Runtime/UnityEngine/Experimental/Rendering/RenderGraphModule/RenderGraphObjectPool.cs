using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000056 RID: 86
	public sealed class RenderGraphObjectPool : Object
	{
		// Token: 0x0600050C RID: 1292 RVA: 0x000176F0 File Offset: 0x000158F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926205, RefRangeEnd = 926206, XrefRangeStart = 926182, XrefRangeEnd = 926205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphObjectPool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001773C File Offset: 0x0001593C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926206, XrefRangeEnd = 926251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<T> GetTempArray<T>(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.MethodInfoStoreGeneric_GetTempArray_Public_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001779C File Offset: 0x0001599C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926251, XrefRangeEnd = 926264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaterialPropertyBlock GetTempMaterialPropertyBlock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.NativeMethodInfoPtr_GetTempMaterialPropertyBlock_Public_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr3) : null;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000177F4 File Offset: 0x000159F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926311, RefRangeEnd = 926312, XrefRangeStart = 926264, XrefRangeEnd = 926311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseAllTempAlloc()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.NativeMethodInfoPtr_ReleaseAllTempAlloc_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00017838 File Offset: 0x00015A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926312, XrefRangeEnd = 926315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Get<T>() where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.MethodInfoStoreGeneric_Get_Internal_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00017888 File Offset: 0x00015A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926315, XrefRangeEnd = 926318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release<T>(T value) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.MethodInfoStoreGeneric_Release_Internal_Void_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00017920 File Offset: 0x00015B20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926330, RefRangeEnd = 926331, XrefRangeStart = 926318, XrefRangeEnd = 926330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00017964 File Offset: 0x00015B64
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphObjectPool()
		{
			Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphObjectPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr);
			RenderGraphObjectPool.NativeFieldInfoPtr_m_ArrayPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, "m_ArrayPool");
			RenderGraphObjectPool.NativeFieldInfoPtr_m_AllocatedArrays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, "m_AllocatedArrays");
			RenderGraphObjectPool.NativeFieldInfoPtr_m_AllocatedMaterialPropertyBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, "m_AllocatedMaterialPropertyBlocks");
			RenderGraphObjectPool.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663726);
			RenderGraphObjectPool.NativeMethodInfoPtr_GetTempArray_Public_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663727);
			RenderGraphObjectPool.NativeMethodInfoPtr_GetTempMaterialPropertyBlock_Public_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663728);
			RenderGraphObjectPool.NativeMethodInfoPtr_ReleaseAllTempAlloc_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663729);
			RenderGraphObjectPool.NativeMethodInfoPtr_Get_Internal_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663730);
			RenderGraphObjectPool.NativeMethodInfoPtr_Release_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663731);
			RenderGraphObjectPool.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, 100663732);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphObjectPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00017A5C File Offset: 0x00015C5C
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x00017A90 File Offset: 0x00015C90
		public unsafe Dictionary<ValueTuple<Type, int>, Stack<Object>> m_ArrayPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.NativeFieldInfoPtr_m_ArrayPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ValueTuple<Type, int>, Stack<Object>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.NativeFieldInfoPtr_m_ArrayPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00017AB8 File Offset: 0x00015CB8
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x00017AEC File Offset: 0x00015CEC
		public unsafe List<ValueTuple<Object, ValueTuple<Type, int>>> m_AllocatedArrays
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.NativeFieldInfoPtr_m_AllocatedArrays);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ValueTuple<Object, ValueTuple<Type, int>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.NativeFieldInfoPtr_m_AllocatedArrays), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00017B14 File Offset: 0x00015D14
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x00017B48 File Offset: 0x00015D48
		public unsafe List<MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.NativeFieldInfoPtr_m_AllocatedMaterialPropertyBlocks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MaterialPropertyBlock>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.NativeFieldInfoPtr_m_AllocatedMaterialPropertyBlocks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_m_ArrayPool;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocatedArrays;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocatedMaterialPropertyBlocks;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_GetTempArray_Public_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_GetTempMaterialPropertyBlock_Public_MaterialPropertyBlock_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseAllTempAlloc_Internal_Void_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_T_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_Release_Internal_Void_T_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x02000057 RID: 87
		public class SharedObjectPoolBase : Object
		{
			// Token: 0x0600051B RID: 1307 RVA: 0x00017B70 File Offset: 0x00015D70
			[CallerCount(0)]
			public unsafe virtual void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphObjectPool.SharedObjectPoolBase.NativeMethodInfoPtr_Clear_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600051C RID: 1308 RVA: 0x00017BC0 File Offset: 0x00015DC0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 926130, RefRangeEnd = 926131, XrefRangeStart = 926112, XrefRangeEnd = 926130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ClearAll()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPoolBase.NativeMethodInfoPtr_ClearAll_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600051D RID: 1309 RVA: 0x00017BF4 File Offset: 0x00015DF4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SharedObjectPoolBase()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPoolBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600051E RID: 1310 RVA: 0x00017C40 File Offset: 0x00015E40
			// Note: this type is marked as 'beforefieldinit'.
			static SharedObjectPoolBase()
			{
				Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, "SharedObjectPoolBase");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr);
				RenderGraphObjectPool.SharedObjectPoolBase.NativeFieldInfoPtr_s_AllocatedPools = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr, "s_AllocatedPools");
				RenderGraphObjectPool.SharedObjectPoolBase.NativeMethodInfoPtr_Clear_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr, 100663733);
				RenderGraphObjectPool.SharedObjectPoolBase.NativeMethodInfoPtr_ClearAll_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr, 100663734);
				RenderGraphObjectPool.SharedObjectPoolBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPoolBase>.NativeClassPtr, 100663735);
			}

			// Token: 0x0600051F RID: 1311 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public SharedObjectPoolBase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x06000520 RID: 1312 RVA: 0x00017CBC File Offset: 0x00015EBC
			// (set) Token: 0x06000521 RID: 1313 RVA: 0x00017CE7 File Offset: 0x00015EE7
			public unsafe static List<RenderGraphObjectPool.SharedObjectPoolBase> s_AllocatedPools
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraphObjectPool.SharedObjectPoolBase.NativeFieldInfoPtr_s_AllocatedPools, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderGraphObjectPool.SharedObjectPoolBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphObjectPool.SharedObjectPoolBase.NativeFieldInfoPtr_s_AllocatedPools, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400038C RID: 908
			private static readonly IntPtr NativeFieldInfoPtr_s_AllocatedPools;

			// Token: 0x0400038D RID: 909
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Protected_Abstract_Virtual_New_Void_0;

			// Token: 0x0400038E RID: 910
			private static readonly IntPtr NativeMethodInfoPtr_ClearAll_Public_Static_Void_0;

			// Token: 0x0400038F RID: 911
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x02000058 RID: 88
		public class SharedObjectPool<T> : RenderGraphObjectPool.SharedObjectPoolBase where T : new()
		{
			// Token: 0x06000522 RID: 1314 RVA: 0x00017CFC File Offset: 0x00015EFC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 926149, RefRangeEnd = 926150, XrefRangeStart = 926131, XrefRangeEnd = 926149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T Get()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_Get_Public_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06000523 RID: 1315 RVA: 0x00017D4C File Offset: 0x00015F4C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 926151, RefRangeEnd = 926152, XrefRangeStart = 926150, XrefRangeEnd = 926151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Release(T value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_Release_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x06000524 RID: 1316 RVA: 0x00017DE4 File Offset: 0x00015FE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926152, XrefRangeEnd = 926163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RenderGraphObjectPool.SharedObjectPool<T> AllocatePool()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_AllocatePool_Private_Static_SharedObjectPool_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderGraphObjectPool.SharedObjectPool<T>>(intPtr3) : null;
			}

			// Token: 0x06000525 RID: 1317 RVA: 0x00017E2C File Offset: 0x0001602C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926163, XrefRangeEnd = 926164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_Clear_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x06000526 RID: 1318 RVA: 0x00017E7C File Offset: 0x0001607C
			public unsafe static RenderGraphObjectPool.SharedObjectPool<T> sharedPool
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 926172, RefRangeEnd = 926174, XrefRangeStart = 926164, XrefRangeEnd = 926172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_get_sharedPool_Public_Static_get_SharedObjectPool_1_T_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderGraphObjectPool.SharedObjectPool<T>>(intPtr3) : null;
				}
			}

			// Token: 0x06000527 RID: 1319 RVA: 0x00017EC4 File Offset: 0x000160C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926174, XrefRangeEnd = 926182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SharedObjectPool()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000528 RID: 1320 RVA: 0x00017F10 File Offset: 0x00016110
			// Note: this type is marked as 'beforefieldinit'.
			static SharedObjectPool()
			{
				Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr, "SharedObjectPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr);
				RenderGraphObjectPool.SharedObjectPool<T>.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, "m_Pool");
				RenderGraphObjectPool.SharedObjectPool<T>.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, "s_Instance");
				RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_Get_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, 100663737);
				RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_Release_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, 100663738);
				RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_AllocatePool_Private_Static_SharedObjectPool_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, 100663739);
				RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_Clear_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, 100663740);
				RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr_get_sharedPool_Public_Static_get_SharedObjectPool_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, 100663741);
				RenderGraphObjectPool.SharedObjectPool<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphObjectPool.SharedObjectPool<T>>.NativeClassPtr, 100663742);
			}

			// Token: 0x06000529 RID: 1321 RVA: 0x00018016 File Offset: 0x00016216
			public SharedObjectPool(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x0600052A RID: 1322 RVA: 0x00018020 File Offset: 0x00016220
			// (set) Token: 0x0600052B RID: 1323 RVA: 0x00018054 File Offset: 0x00016254
			public unsafe Stack<T> m_Pool
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.SharedObjectPool<T>.NativeFieldInfoPtr_m_Pool);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphObjectPool.SharedObjectPool<T>.NativeFieldInfoPtr_m_Pool), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001807C File Offset: 0x0001627C
			// (set) Token: 0x0600052D RID: 1325 RVA: 0x000180A7 File Offset: 0x000162A7
			public unsafe static Lazy<RenderGraphObjectPool.SharedObjectPool<T>> s_Instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraphObjectPool.SharedObjectPool<T>.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<RenderGraphObjectPool.SharedObjectPool<T>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphObjectPool.SharedObjectPool<T>.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000390 RID: 912
			private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

			// Token: 0x04000391 RID: 913
			private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

			// Token: 0x04000392 RID: 914
			private static readonly IntPtr NativeMethodInfoPtr_Get_Public_T_0;

			// Token: 0x04000393 RID: 915
			private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_T_0;

			// Token: 0x04000394 RID: 916
			private static readonly IntPtr NativeMethodInfoPtr_AllocatePool_Private_Static_SharedObjectPool_1_T_0;

			// Token: 0x04000395 RID: 917
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Protected_Virtual_Void_0;

			// Token: 0x04000396 RID: 918
			private static readonly IntPtr NativeMethodInfoPtr_get_sharedPool_Public_Static_get_SharedObjectPool_1_T_0;

			// Token: 0x04000397 RID: 919
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000059 RID: 89
		private sealed class MethodInfoStoreGeneric_GetTempArray_Public_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x04000398 RID: 920
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraphObjectPool.NativeMethodInfoPtr_GetTempArray_Public_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005A RID: 90
		private sealed class MethodInfoStoreGeneric_Get_Internal_T_0<T>
		{
			// Token: 0x04000399 RID: 921
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraphObjectPool.NativeMethodInfoPtr_Get_Internal_T_0, Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005B RID: 91
		private sealed class MethodInfoStoreGeneric_Release_Internal_Void_T_0<T>
		{
			// Token: 0x0400039A RID: 922
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraphObjectPool.NativeMethodInfoPtr_Release_Internal_Void_T_0, Il2CppClassPointerStore<RenderGraphObjectPool>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
