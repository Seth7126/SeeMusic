using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Dynamic.Utils;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000308 RID: 776
	public class CallSite : Object
	{
		// Token: 0x06001944 RID: 6468 RVA: 0x0008DD00 File Offset: 0x0008BF00
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallSite(CallSiteBinder binder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallSite>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite.NativeMethodInfoPtr__ctor_Internal_Void_CallSiteBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x0008DD64 File Offset: 0x0008BF64
		public unsafe CallSiteBinder Binder
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite.NativeMethodInfoPtr_get_Binder_Public_get_CallSiteBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
			}
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x0008DDBC File Offset: 0x0008BFBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 871670, RefRangeEnd = 871671, XrefRangeStart = 871617, XrefRangeEnd = 871670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSite Create(Type delegateType, CallSiteBinder binder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSite.NativeMethodInfoPtr_Create_Public_Static_CallSite_Type_CallSiteBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSite>(intPtr3) : null;
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x0008DE34 File Offset: 0x0008C034
		// Note: this type is marked as 'beforefieldinit'.
		static CallSite()
		{
			Il2CppClassPointerStore<CallSite>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "CallSite");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallSite>.NativeClassPtr);
			CallSite.NativeFieldInfoPtr_s_siteCtors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite>.NativeClassPtr, "s_siteCtors");
			CallSite.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite>.NativeClassPtr, "_binder");
			CallSite.NativeFieldInfoPtr__match = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSite>.NativeClassPtr, "_match");
			CallSite.NativeMethodInfoPtr__ctor_Internal_Void_CallSiteBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite>.NativeClassPtr, 100666388);
			CallSite.NativeMethodInfoPtr_get_Binder_Public_get_CallSiteBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite>.NativeClassPtr, 100666389);
			CallSite.NativeMethodInfoPtr_Create_Public_Static_CallSite_Type_CallSiteBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSite>.NativeClassPtr, 100666390);
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00002075 File Offset: 0x00000275
		public CallSite(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0008DEDC File Offset: 0x0008C0DC
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x0008DF07 File Offset: 0x0008C107
		public unsafe static CacheDict<Type, Func<CallSiteBinder, CallSite>> s_siteCtors
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CallSite.NativeFieldInfoPtr_s_siteCtors, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CacheDict<Type, Func<CallSiteBinder, CallSite>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CallSite.NativeFieldInfoPtr_s_siteCtors, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x0008DF1C File Offset: 0x0008C11C
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x0008DF50 File Offset: 0x0008C150
		public unsafe CallSiteBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite.NativeFieldInfoPtr__binder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite.NativeFieldInfoPtr__binder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x0008DF78 File Offset: 0x0008C178
		// (set) Token: 0x0600194E RID: 6478 RVA: 0x0008DFA0 File Offset: 0x0008C1A0
		public unsafe bool _match
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite.NativeFieldInfoPtr__match);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSite.NativeFieldInfoPtr__match)) = value;
			}
		}

		// Token: 0x040010FC RID: 4348
		private static readonly IntPtr NativeFieldInfoPtr_s_siteCtors;

		// Token: 0x040010FD RID: 4349
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x040010FE RID: 4350
		private static readonly IntPtr NativeFieldInfoPtr__match;

		// Token: 0x040010FF RID: 4351
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CallSiteBinder_0;

		// Token: 0x04001100 RID: 4352
		private static readonly IntPtr NativeMethodInfoPtr_get_Binder_Public_get_CallSiteBinder_0;

		// Token: 0x04001101 RID: 4353
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CallSite_Type_CallSiteBinder_0;
	}
}
