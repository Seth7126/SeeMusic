using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace CjLib
{
	// Token: 0x020003C9 RID: 969
	public class LatexFormula : MonoBehaviour
	{
		// Token: 0x0600AC41 RID: 44097 RVA: 0x0038F9B0 File Offset: 0x0038DBB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 402588, XrefRangeEnd = 402598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LatexFormula()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LatexFormula.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AC42 RID: 44098 RVA: 0x0038F9FC File Offset: 0x0038DBFC
		// Note: this type is marked as 'beforefieldinit'.
		static LatexFormula()
		{
			Il2CppClassPointerStore<LatexFormula>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "CjLib", "LatexFormula");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr);
			LatexFormula.NativeFieldInfoPtr_BaseUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr, "BaseUrl");
			LatexFormula.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr, "CIBDCMKLMKK");
			LatexFormula.NativeFieldInfoPtr_m_formula = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr, "m_formula");
			LatexFormula.NativeFieldInfoPtr_field_Private_Texture_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr, "CPFOPCFHDOC");
			LatexFormula.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LatexFormula>.NativeClassPtr, 100690477);
		}

		// Token: 0x0600AC43 RID: 44099 RVA: 0x000057FC File Offset: 0x000039FC
		public LatexFormula(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700218C RID: 8588
		// (get) Token: 0x0600AC44 RID: 44100 RVA: 0x0038FA90 File Offset: 0x0038DC90
		// (set) Token: 0x0600AC45 RID: 44101 RVA: 0x0038FAB0 File Offset: 0x0038DCB0
		public unsafe static string BaseUrl
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LatexFormula.NativeFieldInfoPtr_BaseUrl, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LatexFormula.NativeFieldInfoPtr_BaseUrl, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700218D RID: 8589
		// (get) Token: 0x0600AC46 RID: 44102 RVA: 0x0038FAC8 File Offset: 0x0038DCC8
		// (set) Token: 0x0600AC47 RID: 44103 RVA: 0x0038FAF0 File Offset: 0x0038DCF0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LatexFormula.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LatexFormula.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700218E RID: 8590
		// (get) Token: 0x0600AC48 RID: 44104 RVA: 0x0038FB14 File Offset: 0x0038DD14
		// (set) Token: 0x0600AC49 RID: 44105 RVA: 0x0038FB3D File Offset: 0x0038DD3D
		public unsafe string m_formula
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LatexFormula.NativeFieldInfoPtr_m_formula);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LatexFormula.NativeFieldInfoPtr_m_formula), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700218F RID: 8591
		// (get) Token: 0x0600AC4A RID: 44106 RVA: 0x0038FB64 File Offset: 0x0038DD64
		// (set) Token: 0x0600AC4B RID: 44107 RVA: 0x0038FB98 File Offset: 0x0038DD98
		public unsafe Texture field_Private_Texture_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LatexFormula.NativeFieldInfoPtr_field_Private_Texture_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LatexFormula.NativeFieldInfoPtr_field_Private_Texture_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008B83 RID: 35715
		private static readonly IntPtr NativeFieldInfoPtr_BaseUrl;

		// Token: 0x04008B84 RID: 35716
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04008B85 RID: 35717
		private static readonly IntPtr NativeFieldInfoPtr_m_formula;

		// Token: 0x04008B86 RID: 35718
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture_0;

		// Token: 0x04008B87 RID: 35719
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
