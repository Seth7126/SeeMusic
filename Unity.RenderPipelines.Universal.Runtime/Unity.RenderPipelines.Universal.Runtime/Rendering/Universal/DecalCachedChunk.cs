using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000C9 RID: 201
	public class DecalCachedChunk : DecalChunk
	{
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00036E08 File Offset: 0x00035008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730362, XrefRangeEnd = 730406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RemoveAtSwapBack(int entityIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref entityIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalCachedChunk.NativeMethodInfoPtr_RemoveAtSwapBack_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00036E68 File Offset: 0x00035068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730406, XrefRangeEnd = 730450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCapacity(int newCapacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newCapacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalCachedChunk.NativeMethodInfoPtr_SetCapacity_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00036EC8 File Offset: 0x000350C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730450, XrefRangeEnd = 730491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalCachedChunk.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00036F18 File Offset: 0x00035118
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalCachedChunk()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCachedChunk.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00036F64 File Offset: 0x00035164
		// Note: this type is marked as 'beforefieldinit'.
		static DecalCachedChunk()
		{
			Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalCachedChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr);
			DecalCachedChunk.NativeFieldInfoPtr_propertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "propertyBlock");
			DecalCachedChunk.NativeFieldInfoPtr_passIndexDBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "passIndexDBuffer");
			DecalCachedChunk.NativeFieldInfoPtr_passIndexEmissive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "passIndexEmissive");
			DecalCachedChunk.NativeFieldInfoPtr_passIndexScreenSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "passIndexScreenSpace");
			DecalCachedChunk.NativeFieldInfoPtr_passIndexGBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "passIndexGBuffer");
			DecalCachedChunk.NativeFieldInfoPtr_drawOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "drawOrder");
			DecalCachedChunk.NativeFieldInfoPtr_isCreated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "isCreated");
			DecalCachedChunk.NativeFieldInfoPtr_decalToWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "decalToWorlds");
			DecalCachedChunk.NativeFieldInfoPtr_normalToWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "normalToWorlds");
			DecalCachedChunk.NativeFieldInfoPtr_sizeOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "sizeOffsets");
			DecalCachedChunk.NativeFieldInfoPtr_drawDistances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "drawDistances");
			DecalCachedChunk.NativeFieldInfoPtr_angleFades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "angleFades");
			DecalCachedChunk.NativeFieldInfoPtr_uvScaleBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "uvScaleBias");
			DecalCachedChunk.NativeFieldInfoPtr_layerMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "layerMasks");
			DecalCachedChunk.NativeFieldInfoPtr_sceneLayerMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "sceneLayerMasks");
			DecalCachedChunk.NativeFieldInfoPtr_fadeFactors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "fadeFactors");
			DecalCachedChunk.NativeFieldInfoPtr_boundingSpheres = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "boundingSpheres");
			DecalCachedChunk.NativeFieldInfoPtr_scaleModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "scaleModes");
			DecalCachedChunk.NativeFieldInfoPtr_positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "positions");
			DecalCachedChunk.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "rotation");
			DecalCachedChunk.NativeFieldInfoPtr_scales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "scales");
			DecalCachedChunk.NativeFieldInfoPtr_dirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "dirty");
			DecalCachedChunk.NativeFieldInfoPtr_boundingSphereArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, "boundingSphereArray");
			DecalCachedChunk.NativeMethodInfoPtr_RemoveAtSwapBack_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, 100664500);
			DecalCachedChunk.NativeMethodInfoPtr_SetCapacity_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, 100664501);
			DecalCachedChunk.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, 100664502);
			DecalCachedChunk.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCachedChunk>.NativeClassPtr, 100664503);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00033984 File Offset: 0x00031B84
		public DecalCachedChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x000371B0 File Offset: 0x000353B0
		// (set) Token: 0x06000BDB RID: 3035 RVA: 0x000371E4 File Offset: 0x000353E4
		public unsafe MaterialPropertyBlock propertyBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_propertyBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_propertyBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0003720C File Offset: 0x0003540C
		// (set) Token: 0x06000BDD RID: 3037 RVA: 0x00037234 File Offset: 0x00035434
		public unsafe int passIndexDBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexDBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexDBuffer)) = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00037258 File Offset: 0x00035458
		// (set) Token: 0x06000BDF RID: 3039 RVA: 0x00037280 File Offset: 0x00035480
		public unsafe int passIndexEmissive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexEmissive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexEmissive)) = value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x000372A4 File Offset: 0x000354A4
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x000372CC File Offset: 0x000354CC
		public unsafe int passIndexScreenSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexScreenSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexScreenSpace)) = value;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x000372F0 File Offset: 0x000354F0
		// (set) Token: 0x06000BE3 RID: 3043 RVA: 0x00037318 File Offset: 0x00035518
		public unsafe int passIndexGBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexGBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_passIndexGBuffer)) = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x0003733C File Offset: 0x0003553C
		// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x00037364 File Offset: 0x00035564
		public unsafe int drawOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_drawOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_drawOrder)) = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x00037388 File Offset: 0x00035588
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x000373B0 File Offset: 0x000355B0
		public unsafe bool isCreated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_isCreated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_isCreated)) = value;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x000373D4 File Offset: 0x000355D4
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x00037408 File Offset: 0x00035608
		public unsafe NativeArray<float4x4> decalToWorlds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_decalToWorlds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_decalToWorlds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00037430 File Offset: 0x00035630
		// (set) Token: 0x06000BEB RID: 3051 RVA: 0x00037464 File Offset: 0x00035664
		public unsafe NativeArray<float4x4> normalToWorlds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_normalToWorlds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_normalToWorlds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0003748C File Offset: 0x0003568C
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x000374C0 File Offset: 0x000356C0
		public unsafe NativeArray<float4x4> sizeOffsets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_sizeOffsets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_sizeOffsets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x000374E8 File Offset: 0x000356E8
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0003751C File Offset: 0x0003571C
		public unsafe NativeArray<float2> drawDistances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_drawDistances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_drawDistances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00037544 File Offset: 0x00035744
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x00037578 File Offset: 0x00035778
		public unsafe NativeArray<float2> angleFades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_angleFades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_angleFades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x000375A0 File Offset: 0x000357A0
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x000375D4 File Offset: 0x000357D4
		public unsafe NativeArray<float4> uvScaleBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_uvScaleBias);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_uvScaleBias), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x000375FC File Offset: 0x000357FC
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00037630 File Offset: 0x00035830
		public unsafe NativeArray<int> layerMasks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_layerMasks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_layerMasks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x00037658 File Offset: 0x00035858
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x0003768C File Offset: 0x0003588C
		public unsafe NativeArray<ulong> sceneLayerMasks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_sceneLayerMasks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<ulong>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_sceneLayerMasks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x000376B4 File Offset: 0x000358B4
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x000376E8 File Offset: 0x000358E8
		public unsafe NativeArray<float> fadeFactors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_fadeFactors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_fadeFactors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00037710 File Offset: 0x00035910
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x00037744 File Offset: 0x00035944
		public unsafe NativeArray<BoundingSphere> boundingSpheres
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_boundingSpheres);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<BoundingSphere>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_boundingSpheres), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0003776C File Offset: 0x0003596C
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x000377A0 File Offset: 0x000359A0
		public unsafe NativeArray<DecalScaleMode> scaleModes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_scaleModes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<DecalScaleMode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_scaleModes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x000377C8 File Offset: 0x000359C8
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x000377FC File Offset: 0x000359FC
		public unsafe NativeArray<float3> positions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_positions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_positions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00037824 File Offset: 0x00035A24
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00037858 File Offset: 0x00035A58
		public unsafe NativeArray<quaternion> rotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_rotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<quaternion>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_rotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x00037880 File Offset: 0x00035A80
		// (set) Token: 0x06000C03 RID: 3075 RVA: 0x000378B4 File Offset: 0x00035AB4
		public unsafe NativeArray<float3> scales
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_scales);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_scales), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000378DC File Offset: 0x00035ADC
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x00037910 File Offset: 0x00035B10
		public unsafe NativeArray<bool> dirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_dirty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_dirty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x00037938 File Offset: 0x00035B38
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x0003796C File Offset: 0x00035B6C
		public unsafe Il2CppStructArray<BoundingSphere> boundingSphereArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_boundingSphereArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<BoundingSphere>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCachedChunk.NativeFieldInfoPtr_boundingSphereArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeFieldInfoPtr_propertyBlock;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeFieldInfoPtr_passIndexDBuffer;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeFieldInfoPtr_passIndexEmissive;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeFieldInfoPtr_passIndexScreenSpace;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeFieldInfoPtr_passIndexGBuffer;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeFieldInfoPtr_drawOrder;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeFieldInfoPtr_isCreated;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeFieldInfoPtr_decalToWorlds;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeFieldInfoPtr_normalToWorlds;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeFieldInfoPtr_sizeOffsets;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeFieldInfoPtr_drawDistances;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeFieldInfoPtr_angleFades;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeFieldInfoPtr_uvScaleBias;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeFieldInfoPtr_layerMasks;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeFieldInfoPtr_sceneLayerMasks;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeFieldInfoPtr_fadeFactors;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeFieldInfoPtr_boundingSpheres;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeFieldInfoPtr_scaleModes;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeFieldInfoPtr_positions;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeFieldInfoPtr_rotation;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeFieldInfoPtr_scales;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeFieldInfoPtr_dirty;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeFieldInfoPtr_boundingSphereArray;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAtSwapBack_Public_Virtual_Void_Int32_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_SetCapacity_Public_Virtual_Void_Int32_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
