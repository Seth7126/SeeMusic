using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Jobs
{
	// Token: 0x020006CF RID: 1743
	[StructLayout(2)]
	public struct TransformAccessArray
	{
		// Token: 0x06002458 RID: 9304 RVA: 0x00073934 File Offset: 0x00071B34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 836965, RefRangeEnd = 836967, XrefRangeStart = 836963, XrefRangeEnd = 836965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransformAccessArray(int capacity, int desiredJobCount = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredJobCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x0007398C File Offset: 0x00071B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836967, XrefRangeEnd = 836969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Allocate(int capacity, int desiredJobCount, out TransformAccessArray array)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredJobCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &array;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_Allocate_Public_Static_Void_Int32_Int32_byref_TransformAccessArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600245A RID: 9306 RVA: 0x000739F8 File Offset: 0x00071BF8
		public unsafe bool isCreated
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 836972, RefRangeEnd = 836974, XrefRangeStart = 836969, XrefRangeEnd = 836972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_get_isCreated_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x00073A3C File Offset: 0x00071C3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 836978, RefRangeEnd = 836981, XrefRangeStart = 836974, XrefRangeEnd = 836978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00073A70 File Offset: 0x00071C70
		[CallerCount(73)]
		[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetTransformAccessArrayForSchedule()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_GetTransformAccessArrayForSchedule_Internal_IntPtr_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000589 RID: 1417
		public unsafe Transform this[int index]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 836983, RefRangeEnd = 836984, XrefRangeStart = 836981, XrefRangeEnd = 836983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_get_Item_Public_get_Transform_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
				}
			}
			set
			{
				TransformAccessArray.SetTransform(this.m_TransformArray, index, value);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x00073B10 File Offset: 0x00071D10
		public unsafe int length
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 836986, RefRangeEnd = 836990, XrefRangeStart = 836984, XrefRangeEnd = 836986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_get_length_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x00073B54 File Offset: 0x00071D54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 836992, RefRangeEnd = 836995, XrefRangeStart = 836990, XrefRangeEnd = 836992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_Add_Public_Void_Transform_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x00073BA0 File Offset: 0x00071DA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836997, RefRangeEnd = 836998, XrefRangeStart = 836995, XrefRangeEnd = 836997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAtSwapBack(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_RemoveAtSwapBack_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x00073BE8 File Offset: 0x00071DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836998, XrefRangeEnd = 837000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Create(int capacity, int desiredJobCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredJobCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_Create_Private_Static_IntPtr_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00073C50 File Offset: 0x00071E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837000, XrefRangeEnd = 837002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyTransformAccessArray(IntPtr transformArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArray;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_DestroyTransformAccessArray_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00073C98 File Offset: 0x00071E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837002, XrefRangeEnd = 837004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Add(IntPtr transformArrayIntPtr, Transform transform)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArrayIntPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_Add_Private_Static_Void_IntPtr_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x00073CF8 File Offset: 0x00071EF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837004, XrefRangeEnd = 837006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveAtSwapBack(IntPtr transformArrayIntPtr, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArrayIntPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_RemoveAtSwapBack_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x00073D50 File Offset: 0x00071F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 837008, RefRangeEnd = 837009, XrefRangeStart = 837006, XrefRangeEnd = 837008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetSortedTransformAccess(IntPtr transformArrayIntPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArrayIntPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_GetSortedTransformAccess_Internal_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x00073DA4 File Offset: 0x00071FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 837011, RefRangeEnd = 837012, XrefRangeStart = 837009, XrefRangeEnd = 837011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetSortedToUserIndex(IntPtr transformArrayIntPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArrayIntPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_GetSortedToUserIndex_Internal_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x00073DF8 File Offset: 0x00071FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837012, XrefRangeEnd = 837014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLength(IntPtr transformArrayIntPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArrayIntPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_GetLength_Internal_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x00073E4C File Offset: 0x0007204C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837014, XrefRangeEnd = 837016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform GetTransform(IntPtr transformArrayIntPtr, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transformArrayIntPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccessArray.NativeMethodInfoPtr_GetTransform_Internal_Static_Transform_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x00073EB8 File Offset: 0x000720B8
		// Note: this type is marked as 'beforefieldinit'.
		static TransformAccessArray()
		{
			Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Jobs", "TransformAccessArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr);
			TransformAccessArray.NativeFieldInfoPtr_m_TransformArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, "m_TransformArray");
			TransformAccessArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666003);
			TransformAccessArray.NativeMethodInfoPtr_Allocate_Public_Static_Void_Int32_Int32_byref_TransformAccessArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666004);
			TransformAccessArray.NativeMethodInfoPtr_get_isCreated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666005);
			TransformAccessArray.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666006);
			TransformAccessArray.NativeMethodInfoPtr_GetTransformAccessArrayForSchedule_Internal_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666007);
			TransformAccessArray.NativeMethodInfoPtr_get_Item_Public_get_Transform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666008);
			TransformAccessArray.NativeMethodInfoPtr_get_length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666009);
			TransformAccessArray.NativeMethodInfoPtr_Add_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666010);
			TransformAccessArray.NativeMethodInfoPtr_RemoveAtSwapBack_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666011);
			TransformAccessArray.NativeMethodInfoPtr_Create_Private_Static_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666012);
			TransformAccessArray.NativeMethodInfoPtr_DestroyTransformAccessArray_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666013);
			TransformAccessArray.NativeMethodInfoPtr_Add_Private_Static_Void_IntPtr_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666014);
			TransformAccessArray.NativeMethodInfoPtr_RemoveAtSwapBack_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666015);
			TransformAccessArray.NativeMethodInfoPtr_GetSortedTransformAccess_Internal_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666016);
			TransformAccessArray.NativeMethodInfoPtr_GetSortedToUserIndex_Internal_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666017);
			TransformAccessArray.NativeMethodInfoPtr_GetLength_Internal_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666018);
			TransformAccessArray.NativeMethodInfoPtr_GetTransform_Internal_Static_Transform_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, 100666019);
			TransformAccessArray.SetTransformsDelegateField = IL2CPP.ResolveICall<TransformAccessArray.SetTransformsDelegate>("UnityEngine.Jobs.TransformAccessArray::SetTransforms");
			TransformAccessArray.GetCapacityDelegateField = IL2CPP.ResolveICall<TransformAccessArray.GetCapacityDelegate>("UnityEngine.Jobs.TransformAccessArray::GetCapacity");
			TransformAccessArray.SetCapacityDelegateField = IL2CPP.ResolveICall<TransformAccessArray.SetCapacityDelegate>("UnityEngine.Jobs.TransformAccessArray::SetCapacity");
			TransformAccessArray.SetTransformDelegateField = IL2CPP.ResolveICall<TransformAccessArray.SetTransformDelegate>("UnityEngine.Jobs.TransformAccessArray::SetTransform");
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x0007408C File Offset: 0x0007228C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TransformAccessArray>.NativeClassPtr, ref this));
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x000740B0 File Offset: 0x000722B0
		// (set) Token: 0x0600246D RID: 9325 RVA: 0x000740CD File Offset: 0x000722CD
		public int capacity
		{
			get
			{
				return TransformAccessArray.GetCapacity(this.m_TransformArray);
			}
			set
			{
				TransformAccessArray.SetCapacity(this.m_TransformArray, value);
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000740DD File Offset: 0x000722DD
		public void SetTransforms(Il2CppReferenceArray<Transform> transforms)
		{
			TransformAccessArray.SetTransforms(this.m_TransformArray, transforms);
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000740ED File Offset: 0x000722ED
		public static void SetTransforms(IntPtr transformArrayIntPtr, Il2CppReferenceArray<Transform> transforms)
		{
			TransformAccessArray.SetTransformsDelegateField(transformArrayIntPtr, IL2CPP.Il2CppObjectBaseToPtr(transforms));
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x00074106 File Offset: 0x00072306
		public static int GetCapacity(IntPtr transformArrayIntPtr)
		{
			return TransformAccessArray.GetCapacityDelegateField(transformArrayIntPtr);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x00074116 File Offset: 0x00072316
		public static void SetCapacity(IntPtr transformArrayIntPtr, int capacity)
		{
			TransformAccessArray.SetCapacityDelegateField(transformArrayIntPtr, capacity);
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x0007412A File Offset: 0x0007232A
		public static void SetTransform(IntPtr transformArrayIntPtr, int index, Transform transform)
		{
			TransformAccessArray.SetTransformDelegateField(transformArrayIntPtr, index, IL2CPP.Il2CppObjectBaseToPtr(transform));
		}

		// Token: 0x0400163A RID: 5690
		private static readonly IntPtr NativeFieldInfoPtr_m_TransformArray;

		// Token: 0x0400163B RID: 5691
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x0400163C RID: 5692
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Static_Void_Int32_Int32_byref_TransformAccessArray_0;

		// Token: 0x0400163D RID: 5693
		private static readonly IntPtr NativeMethodInfoPtr_get_isCreated_Public_get_Boolean_0;

		// Token: 0x0400163E RID: 5694
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400163F RID: 5695
		private static readonly IntPtr NativeMethodInfoPtr_GetTransformAccessArrayForSchedule_Internal_IntPtr_0;

		// Token: 0x04001640 RID: 5696
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Transform_Int32_0;

		// Token: 0x04001641 RID: 5697
		private static readonly IntPtr NativeMethodInfoPtr_get_length_Public_get_Int32_0;

		// Token: 0x04001642 RID: 5698
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Transform_0;

		// Token: 0x04001643 RID: 5699
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAtSwapBack_Public_Void_Int32_0;

		// Token: 0x04001644 RID: 5700
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_IntPtr_Int32_Int32_0;

		// Token: 0x04001645 RID: 5701
		private static readonly IntPtr NativeMethodInfoPtr_DestroyTransformAccessArray_Private_Static_Void_IntPtr_0;

		// Token: 0x04001646 RID: 5702
		private static readonly IntPtr NativeMethodInfoPtr_Add_Private_Static_Void_IntPtr_Transform_0;

		// Token: 0x04001647 RID: 5703
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAtSwapBack_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x04001648 RID: 5704
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedTransformAccess_Internal_Static_IntPtr_IntPtr_0;

		// Token: 0x04001649 RID: 5705
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedToUserIndex_Internal_Static_IntPtr_IntPtr_0;

		// Token: 0x0400164A RID: 5706
		private static readonly IntPtr NativeMethodInfoPtr_GetLength_Internal_Static_Int32_IntPtr_0;

		// Token: 0x0400164B RID: 5707
		private static readonly IntPtr NativeMethodInfoPtr_GetTransform_Internal_Static_Transform_IntPtr_Int32_0;

		// Token: 0x0400164C RID: 5708
		[FieldOffset(0)]
		public IntPtr m_TransformArray;

		// Token: 0x0400164D RID: 5709
		private static readonly TransformAccessArray.SetTransformsDelegate SetTransformsDelegateField;

		// Token: 0x0400164E RID: 5710
		private static readonly TransformAccessArray.GetCapacityDelegate GetCapacityDelegateField;

		// Token: 0x0400164F RID: 5711
		private static readonly TransformAccessArray.SetCapacityDelegate SetCapacityDelegateField;

		// Token: 0x04001650 RID: 5712
		private static readonly TransformAccessArray.SetTransformDelegate SetTransformDelegateField;

		// Token: 0x020006D0 RID: 1744
		// (Invoke) Token: 0x06002474 RID: 9332
		private delegate void SetTransformsDelegate(IntPtr transformArrayIntPtr, IntPtr transforms);

		// Token: 0x020006D1 RID: 1745
		// (Invoke) Token: 0x06002476 RID: 9334
		private delegate int GetCapacityDelegate(IntPtr transformArrayIntPtr);

		// Token: 0x020006D2 RID: 1746
		// (Invoke) Token: 0x06002478 RID: 9336
		private delegate void SetCapacityDelegate(IntPtr transformArrayIntPtr, int capacity);

		// Token: 0x020006D3 RID: 1747
		// (Invoke) Token: 0x0600247A RID: 9338
		private delegate void SetTransformDelegate(IntPtr transformArrayIntPtr, int index, IntPtr transform);
	}
}
