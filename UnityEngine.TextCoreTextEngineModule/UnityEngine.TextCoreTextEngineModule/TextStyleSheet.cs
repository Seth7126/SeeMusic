using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class TextStyleSheet : ScriptableObject
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00019DB0 File Offset: 0x00017FB0
		public unsafe List<TextStyle> styles
		{
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 635087, RefRangeEnd = 635193, XrefRangeStart = 635087, XrefRangeEnd = 635193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyleSheet.NativeMethodInfoPtr_get_styles_Internal_get_List_1_TextStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TextStyle>>(intPtr3) : null;
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00019E08 File Offset: 0x00018008
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1047528, RefRangeEnd = 1047530, XrefRangeStart = 1047524, XrefRangeEnd = 1047528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextStyle GetStyle(int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hashCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyleSheet.NativeMethodInfoPtr_GetStyle_Public_TextStyle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextStyle>(intPtr3) : null;
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00019E70 File Offset: 0x00018070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047530, XrefRangeEnd = 1047535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextStyle GetStyle(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyleSheet.NativeMethodInfoPtr_GetStyle_Public_TextStyle_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextStyle>(intPtr3) : null;
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00019EE0 File Offset: 0x000180E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047535, XrefRangeEnd = 1047536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshStyles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyleSheet.NativeMethodInfoPtr_RefreshStyles_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00019F24 File Offset: 0x00018124
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1047565, RefRangeEnd = 1047568, XrefRangeStart = 1047536, XrefRangeEnd = 1047565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadStyleDictionaryInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyleSheet.NativeMethodInfoPtr_LoadStyleDictionaryInternal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00019F68 File Offset: 0x00018168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047568, XrefRangeEnd = 1047577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextStyleSheet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextStyleSheet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00019FB4 File Offset: 0x000181B4
		// Note: this type is marked as 'beforefieldinit'.
		static TextStyleSheet()
		{
			Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextStyleSheet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr);
			TextStyleSheet.NativeFieldInfoPtr_m_StyleList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, "m_StyleList");
			TextStyleSheet.NativeFieldInfoPtr_m_StyleLookupDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, "m_StyleLookupDictionary");
			TextStyleSheet.NativeMethodInfoPtr_get_styles_Internal_get_List_1_TextStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, 100663651);
			TextStyleSheet.NativeMethodInfoPtr_GetStyle_Public_TextStyle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, 100663652);
			TextStyleSheet.NativeMethodInfoPtr_GetStyle_Public_TextStyle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, 100663653);
			TextStyleSheet.NativeMethodInfoPtr_RefreshStyles_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, 100663654);
			TextStyleSheet.NativeMethodInfoPtr_LoadStyleDictionaryInternal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, 100663655);
			TextStyleSheet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextStyleSheet>.NativeClassPtr, 100663656);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0000BB7C File Offset: 0x00009D7C
		public TextStyleSheet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001A084 File Offset: 0x00018284
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0001A0B8 File Offset: 0x000182B8
		public unsafe List<TextStyle> m_StyleList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyleSheet.NativeFieldInfoPtr_m_StyleList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TextStyle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyleSheet.NativeFieldInfoPtr_m_StyleList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001A0E0 File Offset: 0x000182E0
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0001A114 File Offset: 0x00018314
		public unsafe Dictionary<int, TextStyle> m_StyleLookupDictionary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyleSheet.NativeFieldInfoPtr_m_StyleLookupDictionary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, TextStyle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextStyleSheet.NativeFieldInfoPtr_m_StyleLookupDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleList;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleLookupDictionary;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_get_styles_Internal_get_List_1_TextStyle_0;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr_GetStyle_Public_TextStyle_Int32_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_GetStyle_Public_TextStyle_String_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_RefreshStyles_Public_Void_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_LoadStyleDictionaryInternal_Private_Void_0;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
