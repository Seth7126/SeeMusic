using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000109 RID: 265
	public sealed class MemberAssignment : MemberBinding
	{
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0003F0FC File Offset: 0x0003D2FC
		public unsafe Expression Expression
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberAssignment.NativeMethodInfoPtr_get_Expression_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0003F154 File Offset: 0x0003D354
		// Note: this type is marked as 'beforefieldinit'.
		static MemberAssignment()
		{
			Il2CppClassPointerStore<MemberAssignment>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "MemberAssignment");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberAssignment>.NativeClassPtr);
			MemberAssignment.NativeFieldInfoPtr__expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberAssignment>.NativeClassPtr, "_expression");
			MemberAssignment.NativeMethodInfoPtr_get_Expression_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberAssignment>.NativeClassPtr, 100664573);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0003F1AC File Offset: 0x0003D3AC
		public MemberAssignment(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0003F1B8 File Offset: 0x0003D3B8
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0003F1EC File Offset: 0x0003D3EC
		public unsafe Expression _expression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberAssignment.NativeFieldInfoPtr__expression);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberAssignment.NativeFieldInfoPtr__expression), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeFieldInfoPtr__expression;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeMethodInfoPtr_get_Expression_Public_get_Expression_0;
	}
}
