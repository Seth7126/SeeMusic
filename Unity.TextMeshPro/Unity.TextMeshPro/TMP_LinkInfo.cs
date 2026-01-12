using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000019 RID: 25
	public sealed class TMP_LinkInfo : ValueType
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907204, XrefRangeEnd = 907208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLinkID(Il2CppStructArray<char> text, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_LinkInfo.NativeMethodInfoPtr_SetLinkID_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000D060 File Offset: 0x0000B260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907208, XrefRangeEnd = 907215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLinkText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_LinkInfo.NativeMethodInfoPtr_GetLinkText_Public_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907215, XrefRangeEnd = 907221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLinkID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_LinkInfo.NativeMethodInfoPtr_GetLinkID_Public_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000D100 File Offset: 0x0000B300
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_LinkInfo()
		{
			Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_LinkInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr);
			TMP_LinkInfo.NativeFieldInfoPtr_textComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "textComponent");
			TMP_LinkInfo.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "hashCode");
			TMP_LinkInfo.NativeFieldInfoPtr_linkIdFirstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "linkIdFirstCharacterIndex");
			TMP_LinkInfo.NativeFieldInfoPtr_linkIdLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "linkIdLength");
			TMP_LinkInfo.NativeFieldInfoPtr_linkTextfirstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "linkTextfirstCharacterIndex");
			TMP_LinkInfo.NativeFieldInfoPtr_linkTextLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "linkTextLength");
			TMP_LinkInfo.NativeFieldInfoPtr_linkID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, "linkID");
			TMP_LinkInfo.NativeMethodInfoPtr_SetLinkID_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, 100663572);
			TMP_LinkInfo.NativeMethodInfoPtr_GetLinkText_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, 100663573);
			TMP_LinkInfo.NativeMethodInfoPtr_GetLinkID_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr, 100663574);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00003C5C File Offset: 0x00001E5C
		public TMP_LinkInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
		public TMP_LinkInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_LinkInfo>.NativeClassPtr))
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000D20C File Offset: 0x0000B40C
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000D240 File Offset: 0x0000B440
		public unsafe TMP_Text textComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_textComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_textComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000D268 File Offset: 0x0000B468
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000D290 File Offset: 0x0000B490
		public unsafe int hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_hashCode)) = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000D2B4 File Offset: 0x0000B4B4
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		public unsafe int linkIdFirstCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkIdFirstCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkIdFirstCharacterIndex)) = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000D300 File Offset: 0x0000B500
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000D328 File Offset: 0x0000B528
		public unsafe int linkIdLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkIdLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkIdLength)) = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000D34C File Offset: 0x0000B54C
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000D374 File Offset: 0x0000B574
		public unsafe int linkTextfirstCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkTextfirstCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkTextfirstCharacterIndex)) = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000D398 File Offset: 0x0000B598
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
		public unsafe int linkTextLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkTextLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkTextLength)) = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000D3E4 File Offset: 0x0000B5E4
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000D418 File Offset: 0x0000B618
		public unsafe Il2CppStructArray<char> linkID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkID);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_LinkInfo.NativeFieldInfoPtr_linkID), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_textComponent;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeFieldInfoPtr_hashCode;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeFieldInfoPtr_linkIdFirstCharacterIndex;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeFieldInfoPtr_linkIdLength;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeFieldInfoPtr_linkTextfirstCharacterIndex;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeFieldInfoPtr_linkTextLength;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeFieldInfoPtr_linkID;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_SetLinkID_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_GetLinkText_Public_String_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_GetLinkID_Public_String_0;
	}
}
