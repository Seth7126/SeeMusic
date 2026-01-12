using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200006A RID: 106
	[ObfuscatedName("UnityEngine.Purchasing.UDP")]
	public class ObjectPublicStNaUnique : Object
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00013838 File Offset: 0x00011A38
		public unsafe static string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065131, XrefRangeEnd = 1065157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicStNaUnique.NativeMethodInfoPtr_get_Name_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00013874 File Offset: 0x00011A74
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectPublicStNaUnique()
		{
			Il2CppClassPointerStore<ObjectPublicStNaUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UDP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicStNaUnique>.NativeClassPtr);
			ObjectPublicStNaUnique.NativeMethodInfoPtr_get_Name_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicStNaUnique>.NativeClassPtr, 100663651);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00002510 File Offset: 0x00000710
		public ObjectPublicStNaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Static_get_String_0;
	}
}
