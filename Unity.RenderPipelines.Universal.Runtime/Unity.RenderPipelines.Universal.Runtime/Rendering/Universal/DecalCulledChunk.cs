using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000CD RID: 205
	public class DecalCulledChunk : DecalChunk
	{
		// Token: 0x06000C38 RID: 3128 RVA: 0x0003853C File Offset: 0x0003673C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730633, XrefRangeEnd = 730639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RemoveAtSwapBack(int entityIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref entityIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalCulledChunk.NativeMethodInfoPtr_RemoveAtSwapBack_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0003859C File Offset: 0x0003679C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730639, XrefRangeEnd = 730650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCapacity(int newCapacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newCapacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalCulledChunk.NativeMethodInfoPtr_SetCapacity_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000385FC File Offset: 0x000367FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730650, XrefRangeEnd = 730656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalCulledChunk.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0003864C File Offset: 0x0003684C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalCulledChunk()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCulledChunk.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00038698 File Offset: 0x00036898
		// Note: this type is marked as 'beforefieldinit'.
		static DecalCulledChunk()
		{
			Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalCulledChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr);
			DecalCulledChunk.NativeFieldInfoPtr_cameraPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "cameraPosition");
			DecalCulledChunk.NativeFieldInfoPtr_sceneCullingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "sceneCullingMask");
			DecalCulledChunk.NativeFieldInfoPtr_cullingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "cullingMask");
			DecalCulledChunk.NativeFieldInfoPtr_cullingGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "cullingGroups");
			DecalCulledChunk.NativeFieldInfoPtr_visibleDecalIndexArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "visibleDecalIndexArray");
			DecalCulledChunk.NativeFieldInfoPtr_visibleDecalIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "visibleDecalIndices");
			DecalCulledChunk.NativeFieldInfoPtr_visibleDecalCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, "visibleDecalCount");
			DecalCulledChunk.NativeMethodInfoPtr_RemoveAtSwapBack_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, 100664514);
			DecalCulledChunk.NativeMethodInfoPtr_SetCapacity_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, 100664515);
			DecalCulledChunk.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, 100664516);
			DecalCulledChunk.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCulledChunk>.NativeClassPtr, 100664517);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00033984 File Offset: 0x00031B84
		public DecalCulledChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x000387A4 File Offset: 0x000369A4
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x000387CC File Offset: 0x000369CC
		public unsafe Vector3 cameraPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_cameraPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_cameraPosition)) = value;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x000387F0 File Offset: 0x000369F0
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00038818 File Offset: 0x00036A18
		public unsafe ulong sceneCullingMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_sceneCullingMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_sceneCullingMask)) = value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x0003883C File Offset: 0x00036A3C
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x00038864 File Offset: 0x00036A64
		public unsafe int cullingMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_cullingMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_cullingMask)) = value;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00038888 File Offset: 0x00036A88
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000388BC File Offset: 0x00036ABC
		public unsafe CullingGroup cullingGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_cullingGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CullingGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_cullingGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000388E4 File Offset: 0x00036AE4
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x00038918 File Offset: 0x00036B18
		public unsafe Il2CppStructArray<int> visibleDecalIndexArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_visibleDecalIndexArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_visibleDecalIndexArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00038940 File Offset: 0x00036B40
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x00038974 File Offset: 0x00036B74
		public unsafe NativeArray<int> visibleDecalIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_visibleDecalIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_visibleDecalIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0003899C File Offset: 0x00036B9C
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x000389C4 File Offset: 0x00036BC4
		public unsafe int visibleDecalCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_visibleDecalCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCulledChunk.NativeFieldInfoPtr_visibleDecalCount)) = value;
			}
		}

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeFieldInfoPtr_cameraPosition;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeFieldInfoPtr_sceneCullingMask;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeFieldInfoPtr_cullingMask;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeFieldInfoPtr_cullingGroups;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeFieldInfoPtr_visibleDecalIndexArray;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeFieldInfoPtr_visibleDecalIndices;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeFieldInfoPtr_visibleDecalCount;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAtSwapBack_Public_Virtual_Void_Int32_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_SetCapacity_Public_Virtual_Void_Int32_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
