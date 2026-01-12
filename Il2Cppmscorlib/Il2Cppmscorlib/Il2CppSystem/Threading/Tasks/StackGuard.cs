using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000311 RID: 785
	public class StackGuard : Object
	{
		// Token: 0x060025A8 RID: 9640 RVA: 0x000D7B64 File Offset: 0x000D5D64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301411, RefRangeEnd = 1301412, XrefRangeStart = 1301410, XrefRangeEnd = 1301411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryBeginInliningScope()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.NativeMethodInfoPtr_TryBeginInliningScope_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000D7BB4 File Offset: 0x000D5DB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1301412, RefRangeEnd = 1301414, XrefRangeStart = 1301412, XrefRangeEnd = 1301412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInliningScope()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.NativeMethodInfoPtr_EndInliningScope_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x000D7BF8 File Offset: 0x000D5DF8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackGuard()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackGuard>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x000D7C44 File Offset: 0x000D5E44
		// Note: this type is marked as 'beforefieldinit'.
		static StackGuard()
		{
			Il2CppClassPointerStore<StackGuard>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "StackGuard");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackGuard>.NativeClassPtr);
			StackGuard.NativeFieldInfoPtr_m_inliningDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, "m_inliningDepth");
			StackGuard.NativeFieldInfoPtr_MAX_UNCHECKED_INLINING_DEPTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, "MAX_UNCHECKED_INLINING_DEPTH");
			StackGuard.NativeMethodInfoPtr_TryBeginInliningScope_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100668761);
			StackGuard.NativeMethodInfoPtr_EndInliningScope_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100668762);
			StackGuard.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100668763);
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x0000215C File Offset: 0x0000035C
		public StackGuard(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x000D7CD8 File Offset: 0x000D5ED8
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x000D7D00 File Offset: 0x000D5F00
		public unsafe int m_inliningDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackGuard.NativeFieldInfoPtr_m_inliningDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackGuard.NativeFieldInfoPtr_m_inliningDepth)) = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000D7D24 File Offset: 0x000D5F24
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x000D7D42 File Offset: 0x000D5F42
		public unsafe static int MAX_UNCHECKED_INLINING_DEPTH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StackGuard.NativeFieldInfoPtr_MAX_UNCHECKED_INLINING_DEPTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StackGuard.NativeFieldInfoPtr_MAX_UNCHECKED_INLINING_DEPTH, (void*)(&value));
			}
		}

		// Token: 0x04002281 RID: 8833
		private static readonly IntPtr NativeFieldInfoPtr_m_inliningDepth;

		// Token: 0x04002282 RID: 8834
		private static readonly IntPtr NativeFieldInfoPtr_MAX_UNCHECKED_INLINING_DEPTH;

		// Token: 0x04002283 RID: 8835
		private static readonly IntPtr NativeMethodInfoPtr_TryBeginInliningScope_Internal_Boolean_0;

		// Token: 0x04002284 RID: 8836
		private static readonly IntPtr NativeMethodInfoPtr_EndInliningScope_Internal_Void_0;

		// Token: 0x04002285 RID: 8837
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
