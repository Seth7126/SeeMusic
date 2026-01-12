using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x02000161 RID: 353
	public class Volume : MonoBehaviour
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x00054BFC File Offset: 0x00052DFC
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x00054C4C File Offset: 0x00052E4C
		public unsafe virtual bool isGlobal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_get_isGlobal_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_set_isGlobal_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00054CA0 File Offset: 0x00052EA0
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00054CF8 File Offset: 0x00052EF8
		public unsafe VolumeProfile profile
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937403, XrefRangeEnd = 937438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_get_profile_Public_get_VolumeProfile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeProfile>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_set_profile_Public_set_Void_VolumeProfile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00054D54 File Offset: 0x00052F54
		public unsafe virtual List<Collider> colliders
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_get_colliders_Public_Virtual_Final_New_get_List_1_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Collider>>(intPtr3) : null;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x00054DAC File Offset: 0x00052FAC
		public unsafe VolumeProfile profileRef
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 937442, RefRangeEnd = 937447, XrefRangeStart = 937438, XrefRangeEnd = 937442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_get_profileRef_Internal_get_VolumeProfile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeProfile>(intPtr3) : null;
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00054E04 File Offset: 0x00053004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937447, XrefRangeEnd = 937451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasInstantiatedProfile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_HasInstantiatedProfile_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00054E54 File Offset: 0x00053054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937451, XrefRangeEnd = 937462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00054E98 File Offset: 0x00053098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937462, XrefRangeEnd = 937470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00054EDC File Offset: 0x000530DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937470, XrefRangeEnd = 937485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00054F20 File Offset: 0x00053120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937485, XrefRangeEnd = 937493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateLayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr_UpdateLayer_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00054F64 File Offset: 0x00053164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937493, XrefRangeEnd = 937502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Volume()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Volume>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volume.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00054FB0 File Offset: 0x000531B0
		// Note: this type is marked as 'beforefieldinit'.
		static Volume()
		{
			Il2CppClassPointerStore<Volume>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "Volume");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volume>.NativeClassPtr);
			Volume.NativeFieldInfoPtr_m_IsGlobal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "m_IsGlobal");
			Volume.NativeFieldInfoPtr_priority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "priority");
			Volume.NativeFieldInfoPtr_blendDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "blendDistance");
			Volume.NativeFieldInfoPtr_weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "weight");
			Volume.NativeFieldInfoPtr_sharedProfile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "sharedProfile");
			Volume.NativeFieldInfoPtr_m_Colliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "m_Colliders");
			Volume.NativeFieldInfoPtr_m_PreviousLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "m_PreviousLayer");
			Volume.NativeFieldInfoPtr_m_PreviousPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "m_PreviousPriority");
			Volume.NativeFieldInfoPtr_m_InternalProfile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volume>.NativeClassPtr, "m_InternalProfile");
			Volume.NativeMethodInfoPtr_get_isGlobal_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665155);
			Volume.NativeMethodInfoPtr_set_isGlobal_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665156);
			Volume.NativeMethodInfoPtr_get_profile_Public_get_VolumeProfile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665157);
			Volume.NativeMethodInfoPtr_set_profile_Public_set_Void_VolumeProfile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665158);
			Volume.NativeMethodInfoPtr_get_colliders_Public_Virtual_Final_New_get_List_1_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665159);
			Volume.NativeMethodInfoPtr_get_profileRef_Internal_get_VolumeProfile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665160);
			Volume.NativeMethodInfoPtr_HasInstantiatedProfile_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665161);
			Volume.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665162);
			Volume.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665163);
			Volume.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665164);
			Volume.NativeMethodInfoPtr_UpdateLayer_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665165);
			Volume.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volume>.NativeClassPtr, 100665166);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x000022B8 File Offset: 0x000004B8
		public Volume(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00055184 File Offset: 0x00053384
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x000551AC File Offset: 0x000533AC
		public unsafe bool m_IsGlobal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_IsGlobal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_IsGlobal)) = value;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x000551D0 File Offset: 0x000533D0
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x000551F8 File Offset: 0x000533F8
		public unsafe float priority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_priority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_priority)) = value;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0005521C File Offset: 0x0005341C
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x00055244 File Offset: 0x00053444
		public unsafe float blendDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_blendDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_blendDistance)) = value;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00055268 File Offset: 0x00053468
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x00055290 File Offset: 0x00053490
		public unsafe float weight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_weight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_weight)) = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x000552B4 File Offset: 0x000534B4
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x000552E8 File Offset: 0x000534E8
		public unsafe VolumeProfile sharedProfile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_sharedProfile);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeProfile>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_sharedProfile), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00055310 File Offset: 0x00053510
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x00055344 File Offset: 0x00053544
		public unsafe List<Collider> m_Colliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_Colliders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Collider>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_Colliders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x0005536C File Offset: 0x0005356C
		// (set) Token: 0x06001161 RID: 4449 RVA: 0x00055394 File Offset: 0x00053594
		public unsafe int m_PreviousLayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_PreviousLayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_PreviousLayer)) = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x000553B8 File Offset: 0x000535B8
		// (set) Token: 0x06001163 RID: 4451 RVA: 0x000553E0 File Offset: 0x000535E0
		public unsafe float m_PreviousPriority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_PreviousPriority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_PreviousPriority)) = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x00055404 File Offset: 0x00053604
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x00055438 File Offset: 0x00053638
		public unsafe VolumeProfile m_InternalProfile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_InternalProfile);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeProfile>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Volume.NativeFieldInfoPtr_m_InternalProfile), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CCA RID: 3274
		private static readonly IntPtr NativeFieldInfoPtr_m_IsGlobal;

		// Token: 0x04000CCB RID: 3275
		private static readonly IntPtr NativeFieldInfoPtr_priority;

		// Token: 0x04000CCC RID: 3276
		private static readonly IntPtr NativeFieldInfoPtr_blendDistance;

		// Token: 0x04000CCD RID: 3277
		private static readonly IntPtr NativeFieldInfoPtr_weight;

		// Token: 0x04000CCE RID: 3278
		private static readonly IntPtr NativeFieldInfoPtr_sharedProfile;

		// Token: 0x04000CCF RID: 3279
		private static readonly IntPtr NativeFieldInfoPtr_m_Colliders;

		// Token: 0x04000CD0 RID: 3280
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousLayer;

		// Token: 0x04000CD1 RID: 3281
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPriority;

		// Token: 0x04000CD2 RID: 3282
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalProfile;

		// Token: 0x04000CD3 RID: 3283
		private static readonly IntPtr NativeMethodInfoPtr_get_isGlobal_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000CD4 RID: 3284
		private static readonly IntPtr NativeMethodInfoPtr_set_isGlobal_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04000CD5 RID: 3285
		private static readonly IntPtr NativeMethodInfoPtr_get_profile_Public_get_VolumeProfile_0;

		// Token: 0x04000CD6 RID: 3286
		private static readonly IntPtr NativeMethodInfoPtr_set_profile_Public_set_Void_VolumeProfile_0;

		// Token: 0x04000CD7 RID: 3287
		private static readonly IntPtr NativeMethodInfoPtr_get_colliders_Public_Virtual_Final_New_get_List_1_Collider_0;

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeMethodInfoPtr_get_profileRef_Internal_get_VolumeProfile_0;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeMethodInfoPtr_HasInstantiatedProfile_Public_Boolean_0;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeMethodInfoPtr_UpdateLayer_Internal_Void_0;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
