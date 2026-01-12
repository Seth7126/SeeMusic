using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Common.Internal
{
	// Token: 0x02000106 RID: 262
	public class PreserveWrapperTypes : Object
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x000337DC File Offset: 0x000319DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022409, XrefRangeEnd = 1024129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Object> CreateWrapperTypes()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreserveWrapperTypes.NativeMethodInfoPtr_CreateWrapperTypes_Private_Static_List_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Object>>(intPtr3) : null;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00033824 File Offset: 0x00031A24
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PreserveWrapperTypes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PreserveWrapperTypes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreserveWrapperTypes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00033870 File Offset: 0x00031A70
		// Note: this type is marked as 'beforefieldinit'.
		static PreserveWrapperTypes()
		{
			Il2CppClassPointerStore<PreserveWrapperTypes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "PreserveWrapperTypes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PreserveWrapperTypes>.NativeClassPtr);
			PreserveWrapperTypes.NativeMethodInfoPtr_CreateWrapperTypes_Private_Static_List_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreserveWrapperTypes>.NativeClassPtr, 100664468);
			PreserveWrapperTypes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreserveWrapperTypes>.NativeClassPtr, 100664469);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00002409 File Offset: 0x00000609
		public PreserveWrapperTypes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrapperTypes_Private_Static_List_1_Object_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
