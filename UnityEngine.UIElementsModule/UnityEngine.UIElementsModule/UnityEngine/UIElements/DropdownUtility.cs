using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000028 RID: 40
	public static class DropdownUtility : Object
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x0000986C File Offset: 0x00007A6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622018, RefRangeEnd = 622019, XrefRangeStart = 622015, XrefRangeEnd = 622018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IGenericMenu CreateDropdown()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownUtility.NativeMethodInfoPtr_CreateDropdown_Internal_Static_IGenericMenu_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGenericMenu>(intPtr3) : null;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000098B4 File Offset: 0x00007AB4
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownUtility()
		{
			Il2CppClassPointerStore<DropdownUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownUtility>.NativeClassPtr);
			DropdownUtility.NativeFieldInfoPtr_MakeDropdownFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownUtility>.NativeClassPtr, "MakeDropdownFunc");
			DropdownUtility.NativeMethodInfoPtr_CreateDropdown_Internal_Static_IGenericMenu_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownUtility>.NativeClassPtr, 100663477);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000022B4 File Offset: 0x000004B4
		public DropdownUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000990C File Offset: 0x00007B0C
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00009937 File Offset: 0x00007B37
		public unsafe static Func<IGenericMenu> MakeDropdownFunc
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownUtility.NativeFieldInfoPtr_MakeDropdownFunc, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGenericMenu>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownUtility.NativeFieldInfoPtr_MakeDropdownFunc, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeFieldInfoPtr_MakeDropdownFunc;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_CreateDropdown_Internal_Static_IGenericMenu_0;
	}
}
