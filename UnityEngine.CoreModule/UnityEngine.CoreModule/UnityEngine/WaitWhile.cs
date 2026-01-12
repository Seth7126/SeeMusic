using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020005C6 RID: 1478
	public sealed class WaitWhile : CustomYieldInstruction
	{
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x00063740 File Offset: 0x00061940
		public unsafe override bool keepWaiting
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 821691, XrefRangeEnd = 821692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitWhile.NativeMethodInfoPtr_get_keepWaiting_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x00063790 File Offset: 0x00061990
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaitWhile(Func<bool> predicate)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaitWhile>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitWhile.NativeMethodInfoPtr__ctor_Public_Void_Func_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000637F4 File Offset: 0x000619F4
		// Note: this type is marked as 'beforefieldinit'.
		static WaitWhile()
		{
			Il2CppClassPointerStore<WaitWhile>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "WaitWhile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaitWhile>.NativeClassPtr);
			WaitWhile.NativeFieldInfoPtr_m_Predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitWhile>.NativeClassPtr, "m_Predicate");
			WaitWhile.NativeMethodInfoPtr_get_keepWaiting_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitWhile>.NativeClassPtr, 100665580);
			WaitWhile.NativeMethodInfoPtr__ctor_Public_Void_Func_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitWhile>.NativeClassPtr, 100665581);
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00063520 File Offset: 0x00061720
		public WaitWhile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x00063860 File Offset: 0x00061A60
		// (set) Token: 0x06001EB2 RID: 7858 RVA: 0x00063894 File Offset: 0x00061A94
		public unsafe Func<bool> m_Predicate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitWhile.NativeFieldInfoPtr_m_Predicate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitWhile.NativeFieldInfoPtr_m_Predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400133C RID: 4924
		private static readonly IntPtr NativeFieldInfoPtr_m_Predicate;

		// Token: 0x0400133D RID: 4925
		private static readonly IntPtr NativeMethodInfoPtr_get_keepWaiting_Public_Virtual_get_Boolean_0;

		// Token: 0x0400133E RID: 4926
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_1_Boolean_0;
	}
}
