using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000E5 RID: 229
	public sealed class ExclusiveReference : Object
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x000365D4 File Offset: 0x000347D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571167, XrefRangeEnd = 571169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexRunner Get()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveReference.NativeMethodInfoPtr_Get_Public_RegexRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexRunner>(intPtr3) : null;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0003662C File Offset: 0x0003482C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571169, XrefRangeEnd = 571173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(RegexRunner obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveReference.NativeMethodInfoPtr_Release_Public_Void_RegexRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00036688 File Offset: 0x00034888
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExclusiveReference()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveReference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000366D4 File Offset: 0x000348D4
		// Note: this type is marked as 'beforefieldinit'.
		static ExclusiveReference()
		{
			Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "ExclusiveReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr);
			ExclusiveReference.NativeFieldInfoPtr__ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr, "_ref");
			ExclusiveReference.NativeFieldInfoPtr__obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr, "_obj");
			ExclusiveReference.NativeFieldInfoPtr__locked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr, "_locked");
			ExclusiveReference.NativeMethodInfoPtr_Get_Public_RegexRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr, 100664580);
			ExclusiveReference.NativeMethodInfoPtr_Release_Public_Void_RegexRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr, 100664581);
			ExclusiveReference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveReference>.NativeClassPtr, 100664582);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0000257C File Offset: 0x0000077C
		public ExclusiveReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0003677C File Offset: 0x0003497C
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x000367B0 File Offset: 0x000349B0
		public unsafe RegexRunner _ref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExclusiveReference.NativeFieldInfoPtr__ref);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExclusiveReference.NativeFieldInfoPtr__ref), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x000367D8 File Offset: 0x000349D8
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x0003680C File Offset: 0x00034A0C
		public unsafe RegexRunner _obj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExclusiveReference.NativeFieldInfoPtr__obj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExclusiveReference.NativeFieldInfoPtr__obj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00036834 File Offset: 0x00034A34
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0003685C File Offset: 0x00034A5C
		public unsafe int _locked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExclusiveReference.NativeFieldInfoPtr__locked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExclusiveReference.NativeFieldInfoPtr__locked)) = value;
			}
		}

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeFieldInfoPtr__ref;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeFieldInfoPtr__obj;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeFieldInfoPtr__locked;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_RegexRunner_0;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_RegexRunner_0;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
