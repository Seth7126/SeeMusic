using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D4 RID: 724
	public class ParallelLoopState32 : ParallelLoopState
	{
		// Token: 0x06002348 RID: 9032 RVA: 0x000CB0D4 File Offset: 0x000C92D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 899913, RefRangeEnd = 899916, XrefRangeStart = 899913, XrefRangeEnd = 899916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParallelLoopState32(ParallelLoopStateFlags32 sharedParallelStateFlags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sharedParallelStateFlags);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopState32.NativeMethodInfoPtr__ctor_Internal_Void_ParallelLoopStateFlags32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (set) Token: 0x06002349 RID: 9033 RVA: 0x000CB138 File Offset: 0x000C9338
		public unsafe int CurrentIteration
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopState32.NativeMethodInfoPtr_set_CurrentIteration_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000CB18C File Offset: 0x000C938C
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelLoopState32()
		{
			Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelLoopState32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr);
			ParallelLoopState32.NativeFieldInfoPtr__sharedParallelStateFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr, "_sharedParallelStateFlags");
			ParallelLoopState32.NativeFieldInfoPtr__currentIteration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr, "_currentIteration");
			ParallelLoopState32.NativeMethodInfoPtr__ctor_Internal_Void_ParallelLoopStateFlags32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr, 100668478);
			ParallelLoopState32.NativeMethodInfoPtr_set_CurrentIteration_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopState32>.NativeClassPtr, 100668479);
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x000CB20C File Offset: 0x000C940C
		public ParallelLoopState32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600234C RID: 9036 RVA: 0x000CB218 File Offset: 0x000C9418
		// (set) Token: 0x0600234D RID: 9037 RVA: 0x000CB24C File Offset: 0x000C944C
		public unsafe ParallelLoopStateFlags32 _sharedParallelStateFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopState32.NativeFieldInfoPtr__sharedParallelStateFlags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelLoopStateFlags32>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopState32.NativeFieldInfoPtr__sharedParallelStateFlags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x000CB274 File Offset: 0x000C9474
		// (set) Token: 0x0600234F RID: 9039 RVA: 0x000CB29C File Offset: 0x000C949C
		public unsafe int _currentIteration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopState32.NativeFieldInfoPtr__currentIteration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopState32.NativeFieldInfoPtr__currentIteration)) = value;
			}
		}

		// Token: 0x040020B5 RID: 8373
		private static readonly IntPtr NativeFieldInfoPtr__sharedParallelStateFlags;

		// Token: 0x040020B6 RID: 8374
		private static readonly IntPtr NativeFieldInfoPtr__currentIteration;

		// Token: 0x040020B7 RID: 8375
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParallelLoopStateFlags32_0;

		// Token: 0x040020B8 RID: 8376
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentIteration_Internal_set_Void_Int32_0;
	}
}
