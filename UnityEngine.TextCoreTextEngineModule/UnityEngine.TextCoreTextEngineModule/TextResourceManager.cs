using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200003A RID: 58
	public class TextResourceManager : Object
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x0001662C File Offset: 0x0001482C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046871, RefRangeEnd = 1046872, XrefRangeStart = 1046807, XrefRangeEnd = 1046871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddFontAsset(FontAsset fontAsset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextResourceManager.NativeMethodInfoPtr_AddFontAsset_Internal_Static_Void_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00016678 File Offset: 0x00014878
		// Note: this type is marked as 'beforefieldinit'.
		static TextResourceManager()
		{
			Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextResourceManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr);
			TextResourceManager.NativeFieldInfoPtr_s_FontAssetReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, "s_FontAssetReferences");
			TextResourceManager.NativeFieldInfoPtr_s_FontAssetNameReferenceLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, "s_FontAssetNameReferenceLookup");
			TextResourceManager.NativeFieldInfoPtr_s_FontAssetFamilyNameAndStyleReferenceLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, "s_FontAssetFamilyNameAndStyleReferenceLookup");
			TextResourceManager.NativeFieldInfoPtr_s_FontAssetRemovalList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, "s_FontAssetRemovalList");
			TextResourceManager.NativeFieldInfoPtr_k_RegularStyleHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, "k_RegularStyleHashCode");
			TextResourceManager.NativeMethodInfoPtr_AddFontAsset_Internal_Static_Void_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, 100663601);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000233C File Offset: 0x0000053C
		public TextResourceManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00016720 File Offset: 0x00014920
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0001674B File Offset: 0x0001494B
		public unsafe static Dictionary<int, TextResourceManager.FontAssetRef> s_FontAssetReferences
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetReferences, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, TextResourceManager.FontAssetRef>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetReferences, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00016760 File Offset: 0x00014960
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0001678B File Offset: 0x0001498B
		public unsafe static Dictionary<int, FontAsset> s_FontAssetNameReferenceLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetNameReferenceLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, FontAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetNameReferenceLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000167A0 File Offset: 0x000149A0
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x000167CB File Offset: 0x000149CB
		public unsafe static Dictionary<long, FontAsset> s_FontAssetFamilyNameAndStyleReferenceLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetFamilyNameAndStyleReferenceLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<long, FontAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetFamilyNameAndStyleReferenceLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000167E0 File Offset: 0x000149E0
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0001680B File Offset: 0x00014A0B
		public unsafe static List<int> s_FontAssetRemovalList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetRemovalList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextResourceManager.NativeFieldInfoPtr_s_FontAssetRemovalList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00016820 File Offset: 0x00014A20
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0001683E File Offset: 0x00014A3E
		public unsafe static int k_RegularStyleHashCode
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextResourceManager.NativeFieldInfoPtr_k_RegularStyleHashCode, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextResourceManager.NativeFieldInfoPtr_k_RegularStyleHashCode, (void*)(&value));
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001684E File Offset: 0x00014A4E
		public static void RemoveFontAsset(FontAsset fontAsset)
		{
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00008605 File Offset: 0x00006805
		public static bool TryGetFontAssetByName(int nameHashcode, out FontAsset fontAsset)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00008605 File Offset: 0x00006805
		public static bool TryGetFontAssetByFamilyName(int familyNameHashCode, int styleNameHashCode, out FontAsset fontAsset)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00008605 File Offset: 0x00006805
		public static void RebuildFontAssetCache()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeFieldInfoPtr_s_FontAssetReferences;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeFieldInfoPtr_s_FontAssetNameReferenceLookup;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeFieldInfoPtr_s_FontAssetFamilyNameAndStyleReferenceLookup;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeFieldInfoPtr_s_FontAssetRemovalList;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeFieldInfoPtr_k_RegularStyleHashCode;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_AddFontAsset_Internal_Static_Void_FontAsset_0;

		// Token: 0x0200003B RID: 59
		public sealed class FontAssetRef : ValueType
		{
			// Token: 0x060004E7 RID: 1255 RVA: 0x00016854 File Offset: 0x00014A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046806, XrefRangeEnd = 1046807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FontAssetRef(int nameHashCode, int familyNameHashCode, int styleNameHashCode, FontAsset fontAsset)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref nameHashCode;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref familyNameHashCode;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styleNameHashCode;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextResourceManager.FontAssetRef.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_FontAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004E8 RID: 1256 RVA: 0x000168F4 File Offset: 0x00014AF4
			// Note: this type is marked as 'beforefieldinit'.
			static FontAssetRef()
			{
				Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextResourceManager>.NativeClassPtr, "FontAssetRef");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr);
				TextResourceManager.FontAssetRef.NativeFieldInfoPtr_nameHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr, "nameHashCode");
				TextResourceManager.FontAssetRef.NativeFieldInfoPtr_familyNameHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr, "familyNameHashCode");
				TextResourceManager.FontAssetRef.NativeFieldInfoPtr_styleNameHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr, "styleNameHashCode");
				TextResourceManager.FontAssetRef.NativeFieldInfoPtr_familyNameAndStyleHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr, "familyNameAndStyleHashCode");
				TextResourceManager.FontAssetRef.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr, "fontAsset");
				TextResourceManager.FontAssetRef.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr, 100663603);
			}

			// Token: 0x060004E9 RID: 1257 RVA: 0x0000248C File Offset: 0x0000068C
			public FontAssetRef(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060004EA RID: 1258 RVA: 0x00016997 File Offset: 0x00014B97
			public FontAssetRef()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextResourceManager.FontAssetRef>.NativeClassPtr))
			{
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x060004EB RID: 1259 RVA: 0x000169AC File Offset: 0x00014BAC
			// (set) Token: 0x060004EC RID: 1260 RVA: 0x000169D4 File Offset: 0x00014BD4
			public unsafe int nameHashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_nameHashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_nameHashCode)) = value;
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x060004ED RID: 1261 RVA: 0x000169F8 File Offset: 0x00014BF8
			// (set) Token: 0x060004EE RID: 1262 RVA: 0x00016A20 File Offset: 0x00014C20
			public unsafe int familyNameHashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_familyNameHashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_familyNameHashCode)) = value;
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x060004EF RID: 1263 RVA: 0x00016A44 File Offset: 0x00014C44
			// (set) Token: 0x060004F0 RID: 1264 RVA: 0x00016A6C File Offset: 0x00014C6C
			public unsafe int styleNameHashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_styleNameHashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_styleNameHashCode)) = value;
				}
			}

			// Token: 0x170001DC RID: 476
			// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00016A90 File Offset: 0x00014C90
			// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00016AB8 File Offset: 0x00014CB8
			public unsafe long familyNameAndStyleHashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_familyNameAndStyleHashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_familyNameAndStyleHashCode)) = value;
				}
			}

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00016ADC File Offset: 0x00014CDC
			// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00016B10 File Offset: 0x00014D10
			public unsafe FontAsset fontAsset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_fontAsset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextResourceManager.FontAssetRef.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000421 RID: 1057
			private static readonly IntPtr NativeFieldInfoPtr_nameHashCode;

			// Token: 0x04000422 RID: 1058
			private static readonly IntPtr NativeFieldInfoPtr_familyNameHashCode;

			// Token: 0x04000423 RID: 1059
			private static readonly IntPtr NativeFieldInfoPtr_styleNameHashCode;

			// Token: 0x04000424 RID: 1060
			private static readonly IntPtr NativeFieldInfoPtr_familyNameAndStyleHashCode;

			// Token: 0x04000425 RID: 1061
			private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

			// Token: 0x04000426 RID: 1062
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_FontAsset_0;
		}
	}
}
