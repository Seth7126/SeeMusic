using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem
{
	// Token: 0x020001E3 RID: 483
	public static class GC : Object
	{
		// Token: 0x06001731 RID: 5937 RVA: 0x0008E864 File Offset: 0x0008CA64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278911, XrefRangeEnd = 1278912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCollectionCount(int generation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref generation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_GetCollectionCount_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0008E8B8 File Offset: 0x0008CAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278912, XrefRangeEnd = 1278913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMaxGeneration()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_GetMaxGeneration_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x0008E8FC File Offset: 0x0008CAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278913, XrefRangeEnd = 1278914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalCollect(int generation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref generation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_InternalCollect_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x0008E944 File Offset: 0x0008CB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278914, XrefRangeEnd = 1278915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RecordPressure(long bytesAllocated)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bytesAllocated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_RecordPressure_Private_Static_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x0008E98C File Offset: 0x0008CB8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1278916, RefRangeEnd = 1278917, XrefRangeStart = 1278915, XrefRangeEnd = 1278916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void register_ephemeron_array(Il2CppReferenceArray<Ephemeron> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_register_ephemeron_array_Internal_Static_Void_Il2CppReferenceArray_1_Ephemeron_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x0008E9D8 File Offset: 0x0008CBD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1278917, XrefRangeEnd = 1278918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object get_ephemeron_tombstone()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_get_ephemeron_tombstone_Private_Static_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x0008EA20 File Offset: 0x0008CC20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1278923, RefRangeEnd = 1278925, XrefRangeStart = 1278918, XrefRangeEnd = 1278923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetMemoryInfo(out uint highMemLoadThreshold, out ulong totalPhysicalMem, out uint lastRecordedMemLoad, out UIntPtr lastRecordedHeapSize, out UIntPtr lastRecordedFragmentation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &highMemLoadThreshold;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &totalPhysicalMem;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastRecordedMemLoad;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastRecordedHeapSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastRecordedFragmentation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_GetMemoryInfo_Internal_Static_Void_byref_UInt32_byref_UInt64_byref_UInt32_byref_UIntPtr_byref_UIntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x0008EAB8 File Offset: 0x0008CCB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1278948, RefRangeEnd = 1278950, XrefRangeStart = 1278925, XrefRangeEnd = 1278948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddMemoryPressure(long bytesAllocated)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bytesAllocated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_AddMemoryPressure_Public_Static_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x0008EB00 File Offset: 0x0008CD00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1278973, RefRangeEnd = 1278974, XrefRangeStart = 1278950, XrefRangeEnd = 1278973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveMemoryPressure(long bytesAllocated)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bytesAllocated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_RemoveMemoryPressure_Public_Static_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x0008EB48 File Offset: 0x0008CD48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1278982, RefRangeEnd = 1278985, XrefRangeStart = 1278974, XrefRangeEnd = 1278982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Collect()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_Collect_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x0008EB7C File Offset: 0x0008CD7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1278998, RefRangeEnd = 1279002, XrefRangeStart = 1278985, XrefRangeEnd = 1278998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CollectionCount(int generation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref generation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_CollectionCount_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x0008EBD0 File Offset: 0x0008CDD0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void KeepAlive(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_KeepAlive_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x0008EC1C File Offset: 0x0008CE1C
		public unsafe static int MaxGeneration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1279002, XrefRangeEnd = 1279006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_get_MaxGeneration_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0008EC60 File Offset: 0x0008CE60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1279007, RefRangeEnd = 1279009, XrefRangeStart = 1279006, XrefRangeEnd = 1279007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WaitForPendingFinalizers()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_WaitForPendingFinalizers_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0008EC94 File Offset: 0x0008CE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1279009, XrefRangeEnd = 1279015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _SuppressFinalize(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr__SuppressFinalize_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0008ECE0 File Offset: 0x0008CEE0
		[CallerCount(122)]
		[CachedScanResults(RefRangeStart = 1279026, RefRangeEnd = 1279148, XrefRangeStart = 1279015, XrefRangeEnd = 1279026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SuppressFinalize(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_SuppressFinalize_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0008ED2C File Offset: 0x0008CF2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1279148, XrefRangeEnd = 1279149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _ReRegisterForFinalize(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr__ReRegisterForFinalize_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0008ED78 File Offset: 0x0008CF78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1279160, RefRangeEnd = 1279165, XrefRangeStart = 1279149, XrefRangeEnd = 1279160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReRegisterForFinalize(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GC.NativeMethodInfoPtr_ReRegisterForFinalize_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0008EDC4 File Offset: 0x0008CFC4
		// Note: this type is marked as 'beforefieldinit'.
		static GC()
		{
			Il2CppClassPointerStore<GC>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "GC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GC>.NativeClassPtr);
			GC.NativeFieldInfoPtr_EPHEMERON_TOMBSTONE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GC>.NativeClassPtr, "EPHEMERON_TOMBSTONE");
			GC.NativeMethodInfoPtr_GetCollectionCount_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666960);
			GC.NativeMethodInfoPtr_GetMaxGeneration_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666961);
			GC.NativeMethodInfoPtr_InternalCollect_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666962);
			GC.NativeMethodInfoPtr_RecordPressure_Private_Static_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666963);
			GC.NativeMethodInfoPtr_register_ephemeron_array_Internal_Static_Void_Il2CppReferenceArray_1_Ephemeron_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666964);
			GC.NativeMethodInfoPtr_get_ephemeron_tombstone_Private_Static_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666965);
			GC.NativeMethodInfoPtr_GetMemoryInfo_Internal_Static_Void_byref_UInt32_byref_UInt64_byref_UInt32_byref_UIntPtr_byref_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666966);
			GC.NativeMethodInfoPtr_AddMemoryPressure_Public_Static_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666967);
			GC.NativeMethodInfoPtr_RemoveMemoryPressure_Public_Static_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666968);
			GC.NativeMethodInfoPtr_Collect_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666969);
			GC.NativeMethodInfoPtr_CollectionCount_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666970);
			GC.NativeMethodInfoPtr_KeepAlive_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666971);
			GC.NativeMethodInfoPtr_get_MaxGeneration_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666972);
			GC.NativeMethodInfoPtr_WaitForPendingFinalizers_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666973);
			GC.NativeMethodInfoPtr__SuppressFinalize_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666974);
			GC.NativeMethodInfoPtr_SuppressFinalize_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666975);
			GC.NativeMethodInfoPtr__ReRegisterForFinalize_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666976);
			GC.NativeMethodInfoPtr_ReRegisterForFinalize_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GC>.NativeClassPtr, 100666977);
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x0000215C File Offset: 0x0000035C
		public GC(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x0008EF70 File Offset: 0x0008D170
		// (set) Token: 0x06001746 RID: 5958 RVA: 0x0008EF9B File Offset: 0x0008D19B
		public unsafe static Object EPHEMERON_TOMBSTONE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GC.NativeFieldInfoPtr_EPHEMERON_TOMBSTONE, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GC.NativeFieldInfoPtr_EPHEMERON_TOMBSTONE, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400153E RID: 5438
		private static readonly IntPtr NativeFieldInfoPtr_EPHEMERON_TOMBSTONE;

		// Token: 0x0400153F RID: 5439
		private static readonly IntPtr NativeMethodInfoPtr_GetCollectionCount_Private_Static_Int32_Int32_0;

		// Token: 0x04001540 RID: 5440
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxGeneration_Private_Static_Int32_0;

		// Token: 0x04001541 RID: 5441
		private static readonly IntPtr NativeMethodInfoPtr_InternalCollect_Private_Static_Void_Int32_0;

		// Token: 0x04001542 RID: 5442
		private static readonly IntPtr NativeMethodInfoPtr_RecordPressure_Private_Static_Void_Int64_0;

		// Token: 0x04001543 RID: 5443
		private static readonly IntPtr NativeMethodInfoPtr_register_ephemeron_array_Internal_Static_Void_Il2CppReferenceArray_1_Ephemeron_0;

		// Token: 0x04001544 RID: 5444
		private static readonly IntPtr NativeMethodInfoPtr_get_ephemeron_tombstone_Private_Static_Object_0;

		// Token: 0x04001545 RID: 5445
		private static readonly IntPtr NativeMethodInfoPtr_GetMemoryInfo_Internal_Static_Void_byref_UInt32_byref_UInt64_byref_UInt32_byref_UIntPtr_byref_UIntPtr_0;

		// Token: 0x04001546 RID: 5446
		private static readonly IntPtr NativeMethodInfoPtr_AddMemoryPressure_Public_Static_Void_Int64_0;

		// Token: 0x04001547 RID: 5447
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMemoryPressure_Public_Static_Void_Int64_0;

		// Token: 0x04001548 RID: 5448
		private static readonly IntPtr NativeMethodInfoPtr_Collect_Public_Static_Void_0;

		// Token: 0x04001549 RID: 5449
		private static readonly IntPtr NativeMethodInfoPtr_CollectionCount_Public_Static_Int32_Int32_0;

		// Token: 0x0400154A RID: 5450
		private static readonly IntPtr NativeMethodInfoPtr_KeepAlive_Public_Static_Void_Object_0;

		// Token: 0x0400154B RID: 5451
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxGeneration_Public_Static_get_Int32_0;

		// Token: 0x0400154C RID: 5452
		private static readonly IntPtr NativeMethodInfoPtr_WaitForPendingFinalizers_Public_Static_Void_0;

		// Token: 0x0400154D RID: 5453
		private static readonly IntPtr NativeMethodInfoPtr__SuppressFinalize_Private_Static_Void_Object_0;

		// Token: 0x0400154E RID: 5454
		private static readonly IntPtr NativeMethodInfoPtr_SuppressFinalize_Public_Static_Void_Object_0;

		// Token: 0x0400154F RID: 5455
		private static readonly IntPtr NativeMethodInfoPtr__ReRegisterForFinalize_Private_Static_Void_Object_0;

		// Token: 0x04001550 RID: 5456
		private static readonly IntPtr NativeMethodInfoPtr_ReRegisterForFinalize_Public_Static_Void_Object_0;
	}
}
