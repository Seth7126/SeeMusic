using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D5 RID: 725
	public class ParallelLoopStateFlags : Object
	{
		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x000CB2C0 File Offset: 0x000C94C0
		public unsafe int LoopStateFlags
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1297910, RefRangeEnd = 1297914, XrefRangeStart = 1297909, XrefRangeEnd = 1297910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags.NativeMethodInfoPtr_get_LoopStateFlags_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000CB310 File Offset: 0x000C9510
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1297922, RefRangeEnd = 1297924, XrefRangeStart = 1297914, XrefRangeEnd = 1297922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AtomicLoopStateUpdate(int newState, int illegalStates)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref illegalStates;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags.NativeMethodInfoPtr_AtomicLoopStateUpdate_Internal_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x000CB388 File Offset: 0x000C9588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297924, XrefRangeEnd = 1297932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AtomicLoopStateUpdate(int newState, int illegalStates, ref int oldState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref illegalStates;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &oldState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags.NativeMethodInfoPtr_AtomicLoopStateUpdate_Internal_Boolean_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x000CB414 File Offset: 0x000C9614
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297933, RefRangeEnd = 1297934, XrefRangeStart = 1297932, XrefRangeEnd = 1297933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExceptional()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags.NativeMethodInfoPtr_SetExceptional_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x000CB458 File Offset: 0x000C9658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297935, RefRangeEnd = 1297936, XrefRangeStart = 1297934, XrefRangeEnd = 1297935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Cancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags.NativeMethodInfoPtr_Cancel_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000CB4A8 File Offset: 0x000C96A8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParallelLoopStateFlags()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000CB4F4 File Offset: 0x000C96F4
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelLoopStateFlags()
		{
			Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelLoopStateFlags");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr);
			ParallelLoopStateFlags.NativeFieldInfoPtr__loopStateFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, "_loopStateFlags");
			ParallelLoopStateFlags.NativeMethodInfoPtr_get_LoopStateFlags_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, 100668480);
			ParallelLoopStateFlags.NativeMethodInfoPtr_AtomicLoopStateUpdate_Internal_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, 100668481);
			ParallelLoopStateFlags.NativeMethodInfoPtr_AtomicLoopStateUpdate_Internal_Boolean_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, 100668482);
			ParallelLoopStateFlags.NativeMethodInfoPtr_SetExceptional_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, 100668483);
			ParallelLoopStateFlags.NativeMethodInfoPtr_Cancel_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, 100668484);
			ParallelLoopStateFlags.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags>.NativeClassPtr, 100668485);
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x0000215C File Offset: 0x0000035C
		public ParallelLoopStateFlags(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x000CB5B0 File Offset: 0x000C97B0
		// (set) Token: 0x06002359 RID: 9049 RVA: 0x000CB5D8 File Offset: 0x000C97D8
		public unsafe int _loopStateFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopStateFlags.NativeFieldInfoPtr__loopStateFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopStateFlags.NativeFieldInfoPtr__loopStateFlags)) = value;
			}
		}

		// Token: 0x040020B9 RID: 8377
		private static readonly IntPtr NativeFieldInfoPtr__loopStateFlags;

		// Token: 0x040020BA RID: 8378
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopStateFlags_Internal_get_Int32_0;

		// Token: 0x040020BB RID: 8379
		private static readonly IntPtr NativeMethodInfoPtr_AtomicLoopStateUpdate_Internal_Boolean_Int32_Int32_0;

		// Token: 0x040020BC RID: 8380
		private static readonly IntPtr NativeMethodInfoPtr_AtomicLoopStateUpdate_Internal_Boolean_Int32_Int32_byref_Int32_0;

		// Token: 0x040020BD RID: 8381
		private static readonly IntPtr NativeMethodInfoPtr_SetExceptional_Internal_Void_0;

		// Token: 0x040020BE RID: 8382
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Internal_Boolean_0;

		// Token: 0x040020BF RID: 8383
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
