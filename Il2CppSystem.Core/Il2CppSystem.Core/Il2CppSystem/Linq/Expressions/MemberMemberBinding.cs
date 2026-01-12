using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000111 RID: 273
	public sealed class MemberMemberBinding : MemberBinding
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
		public unsafe ReadOnlyCollection<MemberBinding> Bindings
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberMemberBinding.NativeMethodInfoPtr_get_Bindings_Public_get_ReadOnlyCollection_1_MemberBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<MemberBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00040040 File Offset: 0x0003E240
		// Note: this type is marked as 'beforefieldinit'.
		static MemberMemberBinding()
		{
			Il2CppClassPointerStore<MemberMemberBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "MemberMemberBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberMemberBinding>.NativeClassPtr);
			MemberMemberBinding.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberMemberBinding>.NativeClassPtr, "<Bindings>k__BackingField");
			MemberMemberBinding.NativeMethodInfoPtr_get_Bindings_Public_get_ReadOnlyCollection_1_MemberBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberMemberBinding>.NativeClassPtr, 100664594);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0003F1AC File Offset: 0x0003D3AC
		public MemberMemberBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00040098 File Offset: 0x0003E298
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x000400CC File Offset: 0x0003E2CC
		public unsafe ReadOnlyCollection<MemberBinding> field_Private_ReadOnlyCollection_1_MemberBinding_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberMemberBinding.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<MemberBinding>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberMemberBinding.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_MemberBinding_0;

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr_get_Bindings_Public_get_ReadOnlyCollection_1_MemberBinding_0;
	}
}
