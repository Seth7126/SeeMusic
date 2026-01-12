using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace VLB
{
	// Token: 0x0200001E RID: 30
	public class MaterialKeywordSRP : Object
	{
		// Token: 0x060001BD RID: 445 RVA: 0x00008908 File Offset: 0x00006B08
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaterialKeywordSRP()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaterialKeywordSRP>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialKeywordSRP.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00008954 File Offset: 0x00006B54
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialKeywordSRP()
		{
			Il2CppClassPointerStore<MaterialKeywordSRP>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "MaterialKeywordSRP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialKeywordSRP>.NativeClassPtr);
			MaterialKeywordSRP.NativeFieldInfoPtr_kKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialKeywordSRP>.NativeClassPtr, "kKeyword");
			MaterialKeywordSRP.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialKeywordSRP>.NativeClassPtr, 100663436);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000027A0 File Offset: 0x000009A0
		public MaterialKeywordSRP(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x000089AC File Offset: 0x00006BAC
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x000089CC File Offset: 0x00006BCC
		public unsafe static string kKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialKeywordSRP.NativeFieldInfoPtr_kKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialKeywordSRP.NativeFieldInfoPtr_kKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeFieldInfoPtr_kKeyword;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
