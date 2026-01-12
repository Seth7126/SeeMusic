using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200021B RID: 539
[ObfuscatedName("BLGOECLJOBH")]
public class ObjectPublicVo1 : Object
{
	// Token: 0x060064AC RID: 25772 RVA: 0x0022234C File Offset: 0x0022054C
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicVo1()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVo1>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060064AD RID: 25773 RVA: 0x00222397 File Offset: 0x00220597
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicVo1()
	{
		Il2CppClassPointerStore<ObjectPublicVo1>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BLGOECLJOBH");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVo1>.NativeClassPtr);
		ObjectPublicVo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVo1>.NativeClassPtr, 100679932);
	}

	// Token: 0x060064AE RID: 25774 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicVo1(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04005351 RID: 21329
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200021C RID: 540
	[Serializable]
	public class purchase : Object
	{
		// Token: 0x060064AF RID: 25775 RVA: 0x002223D0 File Offset: 0x002205D0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe purchase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVo1.purchase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVo1.purchase.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060064B0 RID: 25776 RVA: 0x0022241C File Offset: 0x0022061C
		// Note: this type is marked as 'beforefieldinit'.
		static purchase()
		{
			Il2CppClassPointerStore<ObjectPublicVo1.purchase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicVo1>.NativeClassPtr, "purchase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVo1.purchase>.NativeClassPtr);
			ObjectPublicVo1.purchase.NativeFieldInfoPtr_virtual_currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVo1.purchase>.NativeClassPtr, "virtual_currency");
			ObjectPublicVo1.purchase.NativeFieldInfoPtr_puntos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVo1.purchase>.NativeClassPtr, "puntos");
			ObjectPublicVo1.purchase.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVo1.purchase>.NativeClassPtr, 100679933);
		}

		// Token: 0x060064B1 RID: 25777 RVA: 0x00003C40 File Offset: 0x00001E40
		public purchase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x060064B2 RID: 25778 RVA: 0x00222484 File Offset: 0x00220684
		// (set) Token: 0x060064B3 RID: 25779 RVA: 0x002224AD File Offset: 0x002206AD
		public unsafe string virtual_currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVo1.purchase.NativeFieldInfoPtr_virtual_currency);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVo1.purchase.NativeFieldInfoPtr_virtual_currency), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x060064B4 RID: 25780 RVA: 0x002224D4 File Offset: 0x002206D4
		// (set) Token: 0x060064B5 RID: 25781 RVA: 0x002224FC File Offset: 0x002206FC
		public unsafe int puntos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVo1.purchase.NativeFieldInfoPtr_puntos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVo1.purchase.NativeFieldInfoPtr_puntos)) = value;
			}
		}

		// Token: 0x04005352 RID: 21330
		private static readonly IntPtr NativeFieldInfoPtr_virtual_currency;

		// Token: 0x04005353 RID: 21331
		private static readonly IntPtr NativeFieldInfoPtr_puntos;

		// Token: 0x04005354 RID: 21332
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
