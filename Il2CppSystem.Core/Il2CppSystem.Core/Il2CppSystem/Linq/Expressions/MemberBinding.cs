using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200010B RID: 267
	public class MemberBinding : Object
	{
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0003F214 File Offset: 0x0003D414
		public unsafe MemberBindingType BindingType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberBinding.NativeMethodInfoPtr_get_BindingType_Public_get_MemberBindingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0003F264 File Offset: 0x0003D464
		public unsafe MemberInfo Member
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberBinding.NativeMethodInfoPtr_get_Member_Public_get_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0003F2BC File Offset: 0x0003D4BC
		// Note: this type is marked as 'beforefieldinit'.
		static MemberBinding()
		{
			Il2CppClassPointerStore<MemberBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "MemberBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberBinding>.NativeClassPtr);
			MemberBinding.NativeFieldInfoPtr_field_Private_MemberBindingType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberBinding>.NativeClassPtr, "<BindingType>k__BackingField");
			MemberBinding.NativeFieldInfoPtr_field_Private_MemberInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberBinding>.NativeClassPtr, "<Member>k__BackingField");
			MemberBinding.NativeMethodInfoPtr_get_BindingType_Public_get_MemberBindingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberBinding>.NativeClassPtr, 100664574);
			MemberBinding.NativeMethodInfoPtr_get_Member_Public_get_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberBinding>.NativeClassPtr, 100664575);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00002075 File Offset: 0x00000275
		public MemberBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0003F33C File Offset: 0x0003D53C
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0003F364 File Offset: 0x0003D564
		public unsafe MemberBindingType field_Private_MemberBindingType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberBinding.NativeFieldInfoPtr_field_Private_MemberBindingType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberBinding.NativeFieldInfoPtr_field_Private_MemberBindingType_0)) = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0003F388 File Offset: 0x0003D588
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0003F3BC File Offset: 0x0003D5BC
		public unsafe MemberInfo field_Private_MemberInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberBinding.NativeFieldInfoPtr_field_Private_MemberInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberBinding.NativeFieldInfoPtr_field_Private_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MemberBindingType_0;

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MemberInfo_0;

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingType_Public_get_MemberBindingType_0;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeMethodInfoPtr_get_Member_Public_get_MemberInfo_0;
	}
}
