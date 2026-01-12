using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000110 RID: 272
	public sealed class MemberListBinding : MemberBinding
	{
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0003FEDC File Offset: 0x0003E0DC
		public unsafe ReadOnlyCollection<ElementInit> Initializers
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberListBinding.NativeMethodInfoPtr_get_Initializers_Public_get_ReadOnlyCollection_1_ElementInit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ElementInit>>(intPtr3) : null;
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0003FF34 File Offset: 0x0003E134
		// Note: this type is marked as 'beforefieldinit'.
		static MemberListBinding()
		{
			Il2CppClassPointerStore<MemberListBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "MemberListBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberListBinding>.NativeClassPtr);
			MemberListBinding.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberListBinding>.NativeClassPtr, "<Initializers>k__BackingField");
			MemberListBinding.NativeMethodInfoPtr_get_Initializers_Public_get_ReadOnlyCollection_1_ElementInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberListBinding>.NativeClassPtr, 100664593);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0003F1AC File Offset: 0x0003D3AC
		public MemberListBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0003FF8C File Offset: 0x0003E18C
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x0003FFC0 File Offset: 0x0003E1C0
		public unsafe ReadOnlyCollection<ElementInit> field_Private_ReadOnlyCollection_1_ElementInit_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberListBinding.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ElementInit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberListBinding.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_ElementInit_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr_get_Initializers_Public_get_ReadOnlyCollection_1_ElementInit_0;
	}
}
