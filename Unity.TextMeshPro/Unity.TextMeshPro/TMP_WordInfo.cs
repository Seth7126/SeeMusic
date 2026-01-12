using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x0200001A RID: 26
	public sealed class TMP_WordInfo : ValueType
	{
		// Token: 0x0600026A RID: 618 RVA: 0x0000D440 File Offset: 0x0000B640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907221, XrefRangeEnd = 907228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetWord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_WordInfo.NativeMethodInfoPtr_GetWord_Public_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000D490 File Offset: 0x0000B690
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_WordInfo()
		{
			Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_WordInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr);
			TMP_WordInfo.NativeFieldInfoPtr_textComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr, "textComponent");
			TMP_WordInfo.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr, "firstCharacterIndex");
			TMP_WordInfo.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr, "lastCharacterIndex");
			TMP_WordInfo.NativeFieldInfoPtr_characterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr, "characterCount");
			TMP_WordInfo.NativeMethodInfoPtr_GetWord_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr, 100663575);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00003C5C File Offset: 0x00001E5C
		public TMP_WordInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000D524 File Offset: 0x0000B724
		public TMP_WordInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_WordInfo>.NativeClassPtr))
		{
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000D538 File Offset: 0x0000B738
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000D56C File Offset: 0x0000B76C
		public unsafe TMP_Text textComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_textComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_textComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000D594 File Offset: 0x0000B794
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		public unsafe int firstCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_firstCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_firstCharacterIndex)) = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000D608 File Offset: 0x0000B808
		public unsafe int lastCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_lastCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_lastCharacterIndex)) = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000D62C File Offset: 0x0000B82C
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000D654 File Offset: 0x0000B854
		public unsafe int characterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_characterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_WordInfo.NativeFieldInfoPtr_characterCount)) = value;
			}
		}

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_textComponent;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_characterCount;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_GetWord_Public_String_0;
	}
}
