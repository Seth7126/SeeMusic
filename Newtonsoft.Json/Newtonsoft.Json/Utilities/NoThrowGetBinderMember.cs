using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000072 RID: 114
	public class NoThrowGetBinderMember : GetMemberBinder
	{
		// Token: 0x060005E4 RID: 1508 RVA: 0x000216BC File Offset: 0x0001F8BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 884906, RefRangeEnd = 884907, XrefRangeStart = 884903, XrefRangeEnd = 884906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoThrowGetBinderMember(GetMemberBinder innerBinder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoThrowGetBinderMember>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerBinder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoThrowGetBinderMember.NativeMethodInfoPtr__ctor_Public_Void_GetMemberBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00021720 File Offset: 0x0001F920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884907, XrefRangeEnd = 884920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoThrowGetBinderMember.NativeMethodInfoPtr_FallbackGetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000217B0 File Offset: 0x0001F9B0
		// Note: this type is marked as 'beforefieldinit'.
		static NoThrowGetBinderMember()
		{
			Il2CppClassPointerStore<NoThrowGetBinderMember>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "NoThrowGetBinderMember");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoThrowGetBinderMember>.NativeClassPtr);
			NoThrowGetBinderMember.NativeFieldInfoPtr__innerBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoThrowGetBinderMember>.NativeClassPtr, "_innerBinder");
			NoThrowGetBinderMember.NativeMethodInfoPtr__ctor_Public_Void_GetMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoThrowGetBinderMember>.NativeClassPtr, 100664046);
			NoThrowGetBinderMember.NativeMethodInfoPtr_FallbackGetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoThrowGetBinderMember>.NativeClassPtr, 100664047);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001F1A2 File Offset: 0x0001D3A2
		public NoThrowGetBinderMember(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0002181C File Offset: 0x0001FA1C
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00021850 File Offset: 0x0001FA50
		public unsafe GetMemberBinder _innerBinder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoThrowGetBinderMember.NativeFieldInfoPtr__innerBinder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GetMemberBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoThrowGetBinderMember.NativeFieldInfoPtr__innerBinder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeFieldInfoPtr__innerBinder;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GetMemberBinder_0;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_FallbackGetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;
	}
}
