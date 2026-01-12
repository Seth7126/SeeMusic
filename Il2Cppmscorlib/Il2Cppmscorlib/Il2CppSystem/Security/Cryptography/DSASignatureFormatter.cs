using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A8 RID: 936
	public class DSASignatureFormatter : AsymmetricSignatureFormatter
	{
		// Token: 0x06002D6E RID: 11630 RVA: 0x001020DC File Offset: 0x001002DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312606, XrefRangeEnd = 1312614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DSASignatureFormatter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DSASignatureFormatter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DSASignatureFormatter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x00102128 File Offset: 0x00100328
		// Note: this type is marked as 'beforefieldinit'.
		static DSASignatureFormatter()
		{
			Il2CppClassPointerStore<DSASignatureFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "DSASignatureFormatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DSASignatureFormatter>.NativeClassPtr);
			DSASignatureFormatter.NativeFieldInfoPtr__oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DSASignatureFormatter>.NativeClassPtr, "_oid");
			DSASignatureFormatter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DSASignatureFormatter>.NativeClassPtr, 100669755);
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x00102180 File Offset: 0x00100380
		public DSASignatureFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x0010218C File Offset: 0x0010038C
		// (set) Token: 0x06002D72 RID: 11634 RVA: 0x001021B5 File Offset: 0x001003B5
		public unsafe string _oid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSASignatureFormatter.NativeFieldInfoPtr__oid);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DSASignatureFormatter.NativeFieldInfoPtr__oid), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002824 RID: 10276
		private static readonly IntPtr NativeFieldInfoPtr__oid;

		// Token: 0x04002825 RID: 10277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
