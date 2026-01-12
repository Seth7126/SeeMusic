using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text.RegularExpressions;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200009F RID: 159
	[Serializable]
	public class LocalizedProductDescription : Object
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001CF8C File Offset: 0x0001B18C
		public unsafe string Title
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067630, XrefRangeEnd = 1067631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalizedProductDescription.NativeMethodInfoPtr_get_Title_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001CFD8 File Offset: 0x0001B1D8
		public unsafe string Description
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067631, XrefRangeEnd = 1067632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalizedProductDescription.NativeMethodInfoPtr_get_Description_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001D024 File Offset: 0x0001B224
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1067653, RefRangeEnd = 1067657, XrefRangeStart = 1067632, XrefRangeEnd = 1067653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DecodeNonLatinCharacters(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalizedProductDescription.NativeMethodInfoPtr_DecodeNonLatinCharacters_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001D078 File Offset: 0x0001B278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedProductDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalizedProductDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001D0C4 File Offset: 0x0001B2C4
		// Note: this type is marked as 'beforefieldinit'.
		static LocalizedProductDescription()
		{
			Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "LocalizedProductDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr);
			LocalizedProductDescription.NativeFieldInfoPtr_googleLocale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, "googleLocale");
			LocalizedProductDescription.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, "title");
			LocalizedProductDescription.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, "description");
			LocalizedProductDescription.NativeMethodInfoPtr_get_Title_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, 100663863);
			LocalizedProductDescription.NativeMethodInfoPtr_get_Description_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, 100663864);
			LocalizedProductDescription.NativeMethodInfoPtr_DecodeNonLatinCharacters_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, 100663865);
			LocalizedProductDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, 100663866);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00002510 File Offset: 0x00000710
		public LocalizedProductDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001D180 File Offset: 0x0001B380
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001D1A8 File Offset: 0x0001B3A8
		public unsafe TranslationLocale googleLocale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalizedProductDescription.NativeFieldInfoPtr_googleLocale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalizedProductDescription.NativeFieldInfoPtr_googleLocale)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001D1CC File Offset: 0x0001B3CC
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001D1F5 File Offset: 0x0001B3F5
		public unsafe string title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalizedProductDescription.NativeFieldInfoPtr_title);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalizedProductDescription.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001D21C File Offset: 0x0001B41C
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001D245 File Offset: 0x0001B445
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalizedProductDescription.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalizedProductDescription.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeFieldInfoPtr_googleLocale;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeFieldInfoPtr_title;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_get_Title_Public_get_String_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_get_String_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_DecodeNonLatinCharacters_Private_Static_String_String_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000A0 RID: 160
		[ObfuscatedName("UnityEngine.Purchasing.LocalizedProductDescription/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObMaUnique : Object
		{
			// Token: 0x0600061B RID: 1563 RVA: 0x0001D26C File Offset: 0x0001B46C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObMaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061C RID: 1564 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067621, XrefRangeEnd = 1067630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _DecodeNonLatinCharacters_b__11_0(Match m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__DecodeNonLatinCharacters_b__11_0_Internal_String_Match_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600061D RID: 1565 RVA: 0x0001D31C File Offset: 0x0001B51C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObMaUnique()
			{
				Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LocalizedProductDescription>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr);
				LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, "<>9");
				LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, "<>9__11_0");
				LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, 100663868);
				LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__DecodeNonLatinCharacters_b__11_0_Internal_String_Match_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, 100663869);
			}

			// Token: 0x0600061E RID: 1566 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObMaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001D398 File Offset: 0x0001B598
			// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001D3C3 File Offset: 0x0001B5C3
			public unsafe static LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001D3D8 File Offset: 0x0001B5D8
			// (set) Token: 0x06000622 RID: 1570 RVA: 0x0001D403 File Offset: 0x0001B603
			public unsafe static MatchEvaluator __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MatchEvaluator>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LocalizedProductDescription.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003D1 RID: 977
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003D2 RID: 978
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x040003D3 RID: 979
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003D4 RID: 980
			private static readonly IntPtr NativeMethodInfoPtr__DecodeNonLatinCharacters_b__11_0_Internal_String_Match_0;
		}
	}
}
