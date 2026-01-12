using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x0200002C RID: 44
	public sealed class VFXSpawnerState : Object
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00004288 File Offset: 0x00002488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174434, XrefRangeEnd = 1174435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXSpawnerState(IntPtr ptr, bool owner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr))
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref owner;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000042F8 File Offset: 0x000024F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174435, XrefRangeEnd = 1174449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VFXSpawnerState CreateSpawnerStateWrapper()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_CreateSpawnerStateWrapper_Internal_Static_VFXSpawnerState_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXSpawnerState>(intPtr3) : null;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004340 File Offset: 0x00002540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174449, XrefRangeEnd = 1174472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareWrapper()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_PrepareWrapper_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004384 File Offset: 0x00002584
		[CallerCount(0)]
		public unsafe void SetWrapValue(IntPtr ptrToSpawnerState, IntPtr ptrToEventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ptrToSpawnerState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptrToEventAttribute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_SetWrapValue_Internal_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000043EC File Offset: 0x000025EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1174479, RefRangeEnd = 1174481, XrefRangeStart = 1174472, XrefRangeEnd = 1174479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004430 File Offset: 0x00002630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174481, XrefRangeEnd = 1174485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004474 File Offset: 0x00002674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174485, XrefRangeEnd = 1174490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000044B8 File Offset: 0x000026B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174490, XrefRangeEnd = 1174492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Destroy(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_Internal_Destroy_Private_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004500 File Offset: 0x00002700
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00004550 File Offset: 0x00002750
		public unsafe bool playing
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1174494, RefRangeEnd = 1174496, XrefRangeStart = 1174492, XrefRangeEnd = 1174494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_get_playing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1174499, RefRangeEnd = 1174501, XrefRangeStart = 1174496, XrefRangeEnd = 1174499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_set_playing_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000045A4 File Offset: 0x000027A4
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000045F4 File Offset: 0x000027F4
		public unsafe VFXSpawnerLoopState loopState
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174501, XrefRangeEnd = 1174503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_get_loopState_Public_get_VFXSpawnerLoopState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174503, XrefRangeEnd = 1174505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_set_loopState_Public_set_Void_VFXSpawnerLoopState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00004648 File Offset: 0x00002848
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00004698 File Offset: 0x00002898
		public unsafe float spawnCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1174507, RefRangeEnd = 1174508, XrefRangeStart = 1174505, XrefRangeEnd = 1174507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_get_spawnCount_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1174510, RefRangeEnd = 1174511, XrefRangeStart = 1174508, XrefRangeEnd = 1174510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_set_spawnCount_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000046EC File Offset: 0x000028EC
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00004C66 File Offset: 0x00002E66
		public unsafe float deltaTime
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1174513, RefRangeEnd = 1174515, XrefRangeStart = 1174511, XrefRangeEnd = 1174513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_get_deltaTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				VFXSpawnerState.set_deltaTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000473C File Offset: 0x0000293C
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000478C File Offset: 0x0000298C
		public unsafe float totalTime
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1174517, RefRangeEnd = 1174519, XrefRangeStart = 1174515, XrefRangeEnd = 1174517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_get_totalTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1174530, RefRangeEnd = 1174531, XrefRangeStart = 1174519, XrefRangeEnd = 1174530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_set_totalTime_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000047E0 File Offset: 0x000029E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174531, XrefRangeEnd = 1174533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXEventAttribute Internal_GetVFXEventAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_Internal_GetVFXEventAttribute_Internal_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004838 File Offset: 0x00002A38
		public unsafe VFXEventAttribute vfxEventAttribute
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1174535, RefRangeEnd = 1174539, XrefRangeStart = 1174533, XrefRangeEnd = 1174535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXSpawnerState.NativeMethodInfoPtr_get_vfxEventAttribute_Public_get_VFXEventAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004890 File Offset: 0x00002A90
		// Note: this type is marked as 'beforefieldinit'.
		static VFXSpawnerState()
		{
			Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VFXSpawnerState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr);
			VFXSpawnerState.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, "m_Ptr");
			VFXSpawnerState.NativeFieldInfoPtr_m_Owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, "m_Owner");
			VFXSpawnerState.NativeFieldInfoPtr_m_WrapEventAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, "m_WrapEventAttribute");
			VFXSpawnerState.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663342);
			VFXSpawnerState.NativeMethodInfoPtr_CreateSpawnerStateWrapper_Internal_Static_VFXSpawnerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663343);
			VFXSpawnerState.NativeMethodInfoPtr_PrepareWrapper_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663344);
			VFXSpawnerState.NativeMethodInfoPtr_SetWrapValue_Internal_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663345);
			VFXSpawnerState.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663346);
			VFXSpawnerState.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663347);
			VFXSpawnerState.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663348);
			VFXSpawnerState.NativeMethodInfoPtr_Internal_Destroy_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663349);
			VFXSpawnerState.NativeMethodInfoPtr_get_playing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663350);
			VFXSpawnerState.NativeMethodInfoPtr_set_playing_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663351);
			VFXSpawnerState.NativeMethodInfoPtr_get_loopState_Public_get_VFXSpawnerLoopState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663352);
			VFXSpawnerState.NativeMethodInfoPtr_set_loopState_Public_set_Void_VFXSpawnerLoopState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663353);
			VFXSpawnerState.NativeMethodInfoPtr_get_spawnCount_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663354);
			VFXSpawnerState.NativeMethodInfoPtr_set_spawnCount_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663355);
			VFXSpawnerState.NativeMethodInfoPtr_get_deltaTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663356);
			VFXSpawnerState.NativeMethodInfoPtr_get_totalTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663357);
			VFXSpawnerState.NativeMethodInfoPtr_set_totalTime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663358);
			VFXSpawnerState.NativeMethodInfoPtr_Internal_GetVFXEventAttribute_Internal_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663359);
			VFXSpawnerState.NativeMethodInfoPtr_get_vfxEventAttribute_Public_get_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXSpawnerState>.NativeClassPtr, 100663360);
			VFXSpawnerState.Internal_CreateDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.Internal_CreateDelegate>("UnityEngine.VFX.VFXSpawnerState::Internal_Create");
			VFXSpawnerState.get_newLoopDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.get_newLoopDelegate>("UnityEngine.VFX.VFXSpawnerState::get_newLoop");
			VFXSpawnerState.set_deltaTimeDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.set_deltaTimeDelegate>("UnityEngine.VFX.VFXSpawnerState::set_deltaTime");
			VFXSpawnerState.get_delayBeforeLoopDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.get_delayBeforeLoopDelegate>("UnityEngine.VFX.VFXSpawnerState::get_delayBeforeLoop");
			VFXSpawnerState.set_delayBeforeLoopDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.set_delayBeforeLoopDelegate>("UnityEngine.VFX.VFXSpawnerState::set_delayBeforeLoop");
			VFXSpawnerState.get_loopDurationDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.get_loopDurationDelegate>("UnityEngine.VFX.VFXSpawnerState::get_loopDuration");
			VFXSpawnerState.set_loopDurationDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.set_loopDurationDelegate>("UnityEngine.VFX.VFXSpawnerState::set_loopDuration");
			VFXSpawnerState.get_delayAfterLoopDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.get_delayAfterLoopDelegate>("UnityEngine.VFX.VFXSpawnerState::get_delayAfterLoop");
			VFXSpawnerState.set_delayAfterLoopDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.set_delayAfterLoopDelegate>("UnityEngine.VFX.VFXSpawnerState::set_delayAfterLoop");
			VFXSpawnerState.get_loopIndexDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.get_loopIndexDelegate>("UnityEngine.VFX.VFXSpawnerState::get_loopIndex");
			VFXSpawnerState.set_loopIndexDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.set_loopIndexDelegate>("UnityEngine.VFX.VFXSpawnerState::set_loopIndex");
			VFXSpawnerState.get_loopCountDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.get_loopCountDelegate>("UnityEngine.VFX.VFXSpawnerState::get_loopCount");
			VFXSpawnerState.set_loopCountDelegateField = IL2CPP.ResolveICall<VFXSpawnerState.set_loopCountDelegate>("UnityEngine.VFX.VFXSpawnerState::set_loopCount");
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002D11 File Offset: 0x00000F11
		public VFXSpawnerState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004B3C File Offset: 0x00002D3C
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00004B64 File Offset: 0x00002D64
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXSpawnerState.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXSpawnerState.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00004B88 File Offset: 0x00002D88
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00004BB0 File Offset: 0x00002DB0
		public unsafe bool m_Owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXSpawnerState.NativeFieldInfoPtr_m_Owner);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXSpawnerState.NativeFieldInfoPtr_m_Owner)) = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00004BD4 File Offset: 0x00002DD4
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00004C08 File Offset: 0x00002E08
		public unsafe VFXEventAttribute m_WrapEventAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXSpawnerState.NativeFieldInfoPtr_m_WrapEventAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXSpawnerState.NativeFieldInfoPtr_m_WrapEventAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004C2D File Offset: 0x00002E2D
		public static IntPtr Internal_Create()
		{
			return VFXSpawnerState.Internal_CreateDelegateField();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004C3C File Offset: 0x00002E3C
		public IntPtr GetPtr()
		{
			return this.m_Ptr;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00004C54 File Offset: 0x00002E54
		public bool newLoop
		{
			get
			{
				return VFXSpawnerState.get_newLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00004C7C File Offset: 0x00002E7C
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00004C8E File Offset: 0x00002E8E
		public float delayBeforeLoop
		{
			get
			{
				return VFXSpawnerState.get_delayBeforeLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VFXSpawnerState.set_delayBeforeLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00004CA4 File Offset: 0x00002EA4
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00004CB6 File Offset: 0x00002EB6
		public float loopDuration
		{
			get
			{
				return VFXSpawnerState.get_loopDurationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VFXSpawnerState.set_loopDurationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00004CCC File Offset: 0x00002ECC
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00004CDE File Offset: 0x00002EDE
		public float delayAfterLoop
		{
			get
			{
				return VFXSpawnerState.get_delayAfterLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VFXSpawnerState.set_delayAfterLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00004CF4 File Offset: 0x00002EF4
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00004D06 File Offset: 0x00002F06
		public int loopIndex
		{
			get
			{
				return VFXSpawnerState.get_loopIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VFXSpawnerState.set_loopIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00004D1C File Offset: 0x00002F1C
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00004D2E File Offset: 0x00002F2E
		public int loopCount
		{
			get
			{
				return VFXSpawnerState.get_loopCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VFXSpawnerState.set_loopCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_m_Owner;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_m_WrapEventAttribute;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_CreateSpawnerStateWrapper_Internal_Static_VFXSpawnerState_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_PrepareWrapper_Private_Void_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_SetWrapValue_Internal_Void_IntPtr_IntPtr_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Destroy_Private_Static_Void_IntPtr_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_get_playing_Public_get_Boolean_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_set_playing_Public_set_Void_Boolean_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_get_loopState_Public_get_VFXSpawnerLoopState_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_set_loopState_Public_set_Void_VFXSpawnerLoopState_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_get_spawnCount_Public_get_Single_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_set_spawnCount_Public_set_Void_Single_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_get_Single_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_totalTime_Public_get_Single_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_set_totalTime_Public_set_Void_Single_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetVFXEventAttribute_Internal_VFXEventAttribute_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_get_vfxEventAttribute_Public_get_VFXEventAttribute_0;

		// Token: 0x04000075 RID: 117
		private static readonly VFXSpawnerState.Internal_CreateDelegate Internal_CreateDelegateField;

		// Token: 0x04000076 RID: 118
		private static readonly VFXSpawnerState.get_newLoopDelegate get_newLoopDelegateField;

		// Token: 0x04000077 RID: 119
		private static readonly VFXSpawnerState.set_deltaTimeDelegate set_deltaTimeDelegateField;

		// Token: 0x04000078 RID: 120
		private static readonly VFXSpawnerState.get_delayBeforeLoopDelegate get_delayBeforeLoopDelegateField;

		// Token: 0x04000079 RID: 121
		private static readonly VFXSpawnerState.set_delayBeforeLoopDelegate set_delayBeforeLoopDelegateField;

		// Token: 0x0400007A RID: 122
		private static readonly VFXSpawnerState.get_loopDurationDelegate get_loopDurationDelegateField;

		// Token: 0x0400007B RID: 123
		private static readonly VFXSpawnerState.set_loopDurationDelegate set_loopDurationDelegateField;

		// Token: 0x0400007C RID: 124
		private static readonly VFXSpawnerState.get_delayAfterLoopDelegate get_delayAfterLoopDelegateField;

		// Token: 0x0400007D RID: 125
		private static readonly VFXSpawnerState.set_delayAfterLoopDelegate set_delayAfterLoopDelegateField;

		// Token: 0x0400007E RID: 126
		private static readonly VFXSpawnerState.get_loopIndexDelegate get_loopIndexDelegateField;

		// Token: 0x0400007F RID: 127
		private static readonly VFXSpawnerState.set_loopIndexDelegate set_loopIndexDelegateField;

		// Token: 0x04000080 RID: 128
		private static readonly VFXSpawnerState.get_loopCountDelegate get_loopCountDelegateField;

		// Token: 0x04000081 RID: 129
		private static readonly VFXSpawnerState.set_loopCountDelegate set_loopCountDelegateField;

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000103 RID: 259
		private delegate IntPtr Internal_CreateDelegate();

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000105 RID: 261
		private delegate bool get_newLoopDelegate(IntPtr @this);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x06000107 RID: 263
		private delegate void set_deltaTimeDelegate(IntPtr @this, float value);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x06000109 RID: 265
		private delegate float get_delayBeforeLoopDelegate(IntPtr @this);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600010B RID: 267
		private delegate void set_delayBeforeLoopDelegate(IntPtr @this, float value);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x0600010D RID: 269
		private delegate float get_loopDurationDelegate(IntPtr @this);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x0600010F RID: 271
		private delegate void set_loopDurationDelegate(IntPtr @this, float value);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000111 RID: 273
		private delegate float get_delayAfterLoopDelegate(IntPtr @this);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000113 RID: 275
		private delegate void set_delayAfterLoopDelegate(IntPtr @this, float value);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000115 RID: 277
		private delegate int get_loopIndexDelegate(IntPtr @this);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x06000117 RID: 279
		private delegate void set_loopIndexDelegate(IntPtr @this, int value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x06000119 RID: 281
		private delegate int get_loopCountDelegate(IntPtr @this);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600011B RID: 283
		private delegate void set_loopCountDelegate(IntPtr @this, int value);
	}
}
