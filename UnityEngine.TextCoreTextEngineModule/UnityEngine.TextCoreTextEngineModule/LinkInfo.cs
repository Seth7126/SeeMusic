using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000012 RID: 18
	public sealed class LinkInfo : ValueType
	{
		// Token: 0x0600014B RID: 331 RVA: 0x000082DC File Offset: 0x000064DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1042965, XrefRangeEnd = 1042969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLinkId(Il2CppStructArray<char> text, int startIndex, int length)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkInfo.NativeMethodInfoPtr_SetLinkId_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008360 File Offset: 0x00006560
		// Note: this type is marked as 'beforefieldinit'.
		static LinkInfo()
		{
			Il2CppClassPointerStore<LinkInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "LinkInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr);
			LinkInfo.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, "hashCode");
			LinkInfo.NativeFieldInfoPtr_linkIdFirstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, "linkIdFirstCharacterIndex");
			LinkInfo.NativeFieldInfoPtr_linkIdLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, "linkIdLength");
			LinkInfo.NativeFieldInfoPtr_linkTextfirstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, "linkTextfirstCharacterIndex");
			LinkInfo.NativeFieldInfoPtr_linkTextLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, "linkTextLength");
			LinkInfo.NativeFieldInfoPtr_linkId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, "linkId");
			LinkInfo.NativeMethodInfoPtr_SetLinkId_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr, 100663433);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000248C File Offset: 0x0000068C
		public LinkInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000841C File Offset: 0x0000661C
		public LinkInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinkInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00008430 File Offset: 0x00006630
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00008458 File Offset: 0x00006658
		public unsafe int hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_hashCode)) = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000847C File Offset: 0x0000667C
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000084A4 File Offset: 0x000066A4
		public unsafe int linkIdFirstCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkIdFirstCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkIdFirstCharacterIndex)) = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000084C8 File Offset: 0x000066C8
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000084F0 File Offset: 0x000066F0
		public unsafe int linkIdLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkIdLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkIdLength)) = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00008514 File Offset: 0x00006714
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000853C File Offset: 0x0000673C
		public unsafe int linkTextfirstCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkTextfirstCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkTextfirstCharacterIndex)) = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00008560 File Offset: 0x00006760
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00008588 File Offset: 0x00006788
		public unsafe int linkTextLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkTextLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkTextLength)) = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000085AC File Offset: 0x000067AC
		// (set) Token: 0x0600015A RID: 346 RVA: 0x000085E0 File Offset: 0x000067E0
		public unsafe Il2CppStructArray<char> linkId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinkInfo.NativeFieldInfoPtr_linkId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00008605 File Offset: 0x00006805
		public string GetLinkText(TextInfo textInfo)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00008614 File Offset: 0x00006814
		public string GetLinkId()
		{
			return new string(this.linkId, 0, this.linkIdLength);
		}

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeFieldInfoPtr_hashCode;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeFieldInfoPtr_linkIdFirstCharacterIndex;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeFieldInfoPtr_linkIdLength;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeFieldInfoPtr_linkTextfirstCharacterIndex;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeFieldInfoPtr_linkTextLength;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeFieldInfoPtr_linkId;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_SetLinkId_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;
	}
}
