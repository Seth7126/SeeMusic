using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class TextStyle : Object
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00019778 File Offset: 0x00017978
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00019D58 File Offset: 0x00017F58
		public unsafe int hashCode
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyle.NativeMethodInfoPtr_get_hashCode_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = value != this.m_HashCode;
				if (flag)
				{
					this.m_HashCode = value;
				}
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000197C8 File Offset: 0x000179C8
		public unsafe Il2CppStructArray<int> styleOpeningTagArray
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627315, RefRangeEnd = 627322, XrefRangeStart = 627315, XrefRangeEnd = 627322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyle.NativeMethodInfoPtr_get_styleOpeningTagArray_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00019820 File Offset: 0x00017A20
		public unsafe Il2CppStructArray<int> styleClosingTagArray
		{
			[CallerCount(41)]
			[CachedScanResults(RefRangeStart = 628198, RefRangeEnd = 628239, XrefRangeStart = 628198, XrefRangeEnd = 628239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyle.NativeMethodInfoPtr_get_styleClosingTagArray_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00019878 File Offset: 0x00017A78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047523, RefRangeEnd = 1047524, XrefRangeStart = 1047502, XrefRangeEnd = 1047523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshStyle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyle.NativeMethodInfoPtr_RefreshStyle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000198BC File Offset: 0x00017ABC
		// Note: this type is marked as 'beforefieldinit'.
		static TextStyle()
		{
			Il2CppClassPointerStore<TextStyle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextStyle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextStyle>.NativeClassPtr);
			TextStyle.NativeFieldInfoPtr_k_NormalStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "k_NormalStyle");
			TextStyle.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_Name");
			TextStyle.NativeFieldInfoPtr_m_HashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_HashCode");
			TextStyle.NativeFieldInfoPtr_m_OpeningDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_OpeningDefinition");
			TextStyle.NativeFieldInfoPtr_m_ClosingDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_ClosingDefinition");
			TextStyle.NativeFieldInfoPtr_m_OpeningTagArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_OpeningTagArray");
			TextStyle.NativeFieldInfoPtr_m_ClosingTagArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_ClosingTagArray");
			TextStyle.NativeFieldInfoPtr_m_OpeningTagUnicodeArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_OpeningTagUnicodeArray");
			TextStyle.NativeFieldInfoPtr_m_ClosingTagUnicodeArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, "m_ClosingTagUnicodeArray");
			TextStyle.NativeMethodInfoPtr_get_hashCode_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, 100663647);
			TextStyle.NativeMethodInfoPtr_get_styleOpeningTagArray_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, 100663648);
			TextStyle.NativeMethodInfoPtr_get_styleClosingTagArray_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, 100663649);
			TextStyle.NativeMethodInfoPtr_RefreshStyle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyle>.NativeClassPtr, 100663650);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0000233C File Offset: 0x0000053C
		public TextStyle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x000199F0 File Offset: 0x00017BF0
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00019A1B File Offset: 0x00017C1B
		public unsafe static TextStyle k_NormalStyle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextStyle.NativeFieldInfoPtr_k_NormalStyle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextStyle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextStyle.NativeFieldInfoPtr_k_NormalStyle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00019A30 File Offset: 0x00017C30
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00019A59 File Offset: 0x00017C59
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00019A80 File Offset: 0x00017C80
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00019AA8 File Offset: 0x00017CA8
		public unsafe int m_HashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_HashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_HashCode)) = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00019ACC File Offset: 0x00017CCC
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00019AF5 File Offset: 0x00017CF5
		public unsafe string m_OpeningDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_OpeningDefinition);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_OpeningDefinition), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00019B1C File Offset: 0x00017D1C
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00019B45 File Offset: 0x00017D45
		public unsafe string m_ClosingDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_ClosingDefinition);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_ClosingDefinition), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00019B6C File Offset: 0x00017D6C
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00019BA0 File Offset: 0x00017DA0
		public unsafe Il2CppStructArray<int> m_OpeningTagArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_OpeningTagArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_OpeningTagArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00019BC8 File Offset: 0x00017DC8
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00019BFC File Offset: 0x00017DFC
		public unsafe Il2CppStructArray<int> m_ClosingTagArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_ClosingTagArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_ClosingTagArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00019C24 File Offset: 0x00017E24
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00019C58 File Offset: 0x00017E58
		public unsafe Il2CppStructArray<uint> m_OpeningTagUnicodeArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_OpeningTagUnicodeArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_OpeningTagUnicodeArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00019C80 File Offset: 0x00017E80
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00019CB4 File Offset: 0x00017EB4
		public unsafe Il2CppStructArray<uint> m_ClosingTagUnicodeArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_ClosingTagUnicodeArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyle.NativeFieldInfoPtr_m_ClosingTagUnicodeArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00019CDC File Offset: 0x00017EDC
		public static TextStyle NormalStyle
		{
			get
			{
				bool flag = TextStyle.k_NormalStyle == null;
				if (flag)
				{
					TextStyle.k_NormalStyle = new TextStyle("Normal", string.Empty, string.Empty);
				}
				return TextStyle.k_NormalStyle;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00019D18 File Offset: 0x00017F18
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00019D30 File Offset: 0x00017F30
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				bool flag = value != this.m_Name;
				if (flag)
				{
					this.m_Name = value;
				}
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00019D80 File Offset: 0x00017F80
		public string styleOpeningDefinition
		{
			get
			{
				return this.m_OpeningDefinition;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00019D98 File Offset: 0x00017F98
		public string styleClosingDefinition
		{
			get
			{
				return this.m_ClosingDefinition;
			}
		}

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalStyle;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeFieldInfoPtr_m_HashCode;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeFieldInfoPtr_m_OpeningDefinition;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeFieldInfoPtr_m_ClosingDefinition;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeFieldInfoPtr_m_OpeningTagArray;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeFieldInfoPtr_m_ClosingTagArray;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeFieldInfoPtr_m_OpeningTagUnicodeArray;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeFieldInfoPtr_m_ClosingTagUnicodeArray;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_get_hashCode_Public_get_Int32_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_get_styleOpeningTagArray_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_get_styleClosingTagArray_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_RefreshStyle_Public_Void_0;
	}
}
