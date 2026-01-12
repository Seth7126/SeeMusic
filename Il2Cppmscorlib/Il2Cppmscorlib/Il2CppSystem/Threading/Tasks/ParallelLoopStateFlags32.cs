using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D6 RID: 726
	public class ParallelLoopStateFlags32 : ParallelLoopStateFlags
	{
		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x000CB5FC File Offset: 0x000C97FC
		public unsafe int LowestBreakIteration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297936, XrefRangeEnd = 1297937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags32.NativeMethodInfoPtr_get_LowestBreakIteration_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000CB64C File Offset: 0x000C984C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1297938, RefRangeEnd = 1297942, XrefRangeStart = 1297937, XrefRangeEnd = 1297938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldExitLoop(int CallerIteration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref CallerIteration;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags32.NativeMethodInfoPtr_ShouldExitLoop_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000CB6B0 File Offset: 0x000C98B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297943, RefRangeEnd = 1297944, XrefRangeStart = 1297942, XrefRangeEnd = 1297943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldExitLoop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags32.NativeMethodInfoPtr_ShouldExitLoop_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000CB700 File Offset: 0x000C9900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297946, RefRangeEnd = 1297947, XrefRangeStart = 1297944, XrefRangeEnd = 1297946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParallelLoopStateFlags32()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopStateFlags32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000CB74C File Offset: 0x000C994C
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelLoopStateFlags32()
		{
			Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelLoopStateFlags32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr);
			ParallelLoopStateFlags32.NativeFieldInfoPtr__lowestBreakIteration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr, "_lowestBreakIteration");
			ParallelLoopStateFlags32.NativeMethodInfoPtr_get_LowestBreakIteration_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr, 100668486);
			ParallelLoopStateFlags32.NativeMethodInfoPtr_ShouldExitLoop_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr, 100668487);
			ParallelLoopStateFlags32.NativeMethodInfoPtr_ShouldExitLoop_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr, 100668488);
			ParallelLoopStateFlags32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopStateFlags32>.NativeClassPtr, 100668489);
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000CB7E0 File Offset: 0x000C99E0
		public ParallelLoopStateFlags32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x000CB7EC File Offset: 0x000C99EC
		// (set) Token: 0x06002361 RID: 9057 RVA: 0x000CB814 File Offset: 0x000C9A14
		public unsafe int _lowestBreakIteration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopStateFlags32.NativeFieldInfoPtr__lowestBreakIteration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopStateFlags32.NativeFieldInfoPtr__lowestBreakIteration)) = value;
			}
		}

		// Token: 0x040020C0 RID: 8384
		private static readonly IntPtr NativeFieldInfoPtr__lowestBreakIteration;

		// Token: 0x040020C1 RID: 8385
		private static readonly IntPtr NativeMethodInfoPtr_get_LowestBreakIteration_Internal_get_Int32_0;

		// Token: 0x040020C2 RID: 8386
		private static readonly IntPtr NativeMethodInfoPtr_ShouldExitLoop_Internal_Boolean_Int32_0;

		// Token: 0x040020C3 RID: 8387
		private static readonly IntPtr NativeMethodInfoPtr_ShouldExitLoop_Internal_Boolean_0;

		// Token: 0x040020C4 RID: 8388
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
