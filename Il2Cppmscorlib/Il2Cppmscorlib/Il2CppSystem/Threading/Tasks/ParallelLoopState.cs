using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D3 RID: 723
	public class ParallelLoopState : Object
	{
		// Token: 0x06002343 RID: 9027 RVA: 0x000CAFBC File Offset: 0x000C91BC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParallelLoopState(ParallelLoopStateFlags fbase)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelLoopState>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fbase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParallelLoopState.NativeMethodInfoPtr__ctor_Internal_Void_ParallelLoopStateFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x000CB020 File Offset: 0x000C9220
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelLoopState()
		{
			Il2CppClassPointerStore<ParallelLoopState>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelLoopState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelLoopState>.NativeClassPtr);
			ParallelLoopState.NativeFieldInfoPtr__flagsBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopState>.NativeClassPtr, "_flagsBase");
			ParallelLoopState.NativeMethodInfoPtr__ctor_Internal_Void_ParallelLoopStateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParallelLoopState>.NativeClassPtr, 100668477);
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x0000215C File Offset: 0x0000035C
		public ParallelLoopState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x000CB078 File Offset: 0x000C9278
		// (set) Token: 0x06002347 RID: 9031 RVA: 0x000CB0AC File Offset: 0x000C92AC
		public unsafe ParallelLoopStateFlags _flagsBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopState.NativeFieldInfoPtr__flagsBase);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParallelLoopStateFlags>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopState.NativeFieldInfoPtr__flagsBase), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040020B3 RID: 8371
		private static readonly IntPtr NativeFieldInfoPtr__flagsBase;

		// Token: 0x040020B4 RID: 8372
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParallelLoopStateFlags_0;
	}
}
