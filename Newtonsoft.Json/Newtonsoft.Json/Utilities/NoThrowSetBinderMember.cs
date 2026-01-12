using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Dynamic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000073 RID: 115
	public class NoThrowSetBinderMember : SetMemberBinder
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x00021878 File Offset: 0x0001FA78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 884923, RefRangeEnd = 884924, XrefRangeStart = 884920, XrefRangeEnd = 884923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoThrowSetBinderMember(SetMemberBinder innerBinder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoThrowSetBinderMember>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerBinder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoThrowSetBinderMember.NativeMethodInfoPtr__ctor_Public_Void_SetMemberBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000218DC File Offset: 0x0001FADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884924, XrefRangeEnd = 884937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoThrowSetBinderMember.NativeMethodInfoPtr_FallbackSetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00021984 File Offset: 0x0001FB84
		// Note: this type is marked as 'beforefieldinit'.
		static NoThrowSetBinderMember()
		{
			Il2CppClassPointerStore<NoThrowSetBinderMember>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "NoThrowSetBinderMember");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoThrowSetBinderMember>.NativeClassPtr);
			NoThrowSetBinderMember.NativeFieldInfoPtr__innerBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoThrowSetBinderMember>.NativeClassPtr, "_innerBinder");
			NoThrowSetBinderMember.NativeMethodInfoPtr__ctor_Public_Void_SetMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoThrowSetBinderMember>.NativeClassPtr, 100664048);
			NoThrowSetBinderMember.NativeMethodInfoPtr_FallbackSetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoThrowSetBinderMember>.NativeClassPtr, 100664049);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000219F0 File Offset: 0x0001FBF0
		public NoThrowSetBinderMember(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000219FC File Offset: 0x0001FBFC
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00021A30 File Offset: 0x0001FC30
		public unsafe SetMemberBinder _innerBinder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoThrowSetBinderMember.NativeFieldInfoPtr__innerBinder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SetMemberBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoThrowSetBinderMember.NativeFieldInfoPtr__innerBinder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeFieldInfoPtr__innerBinder;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SetMemberBinder_0;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_FallbackSetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;
	}
}
