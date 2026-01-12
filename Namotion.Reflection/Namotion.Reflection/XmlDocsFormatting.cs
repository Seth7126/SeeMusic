using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;
using Il2CppSystem.Xml.Linq;

namespace Namotion.Reflection
{
	// Token: 0x02000041 RID: 65
	public static class XmlDocsFormatting : Object
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147659, XrefRangeEnd = 1147667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder AppendFormattedElement(this StringBuilder stringBuilder, XElement element, XmlDocsFormattingMode formattingMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formattingMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.NativeMethodInfoPtr_AppendFormattedElement_Public_Static_StringBuilder_StringBuilder_XElement_XmlDocsFormattingMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D64C File Offset: 0x0000B84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147667, XrefRangeEnd = 1147669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder AppendUnformattedElement(this StringBuilder stringBuilder, XElement element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.NativeMethodInfoPtr_AppendUnformattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147669, XrefRangeEnd = 1147681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder AppendHtmlFormattedElement(StringBuilder stringBuilder, XElement element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.NativeMethodInfoPtr_AppendHtmlFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D73C File Offset: 0x0000B93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147681, XrefRangeEnd = 1147693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder AppendMarkdownFormattedElement(StringBuilder stringBuilder, XElement element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.NativeMethodInfoPtr_AppendMarkdownFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147693, XrefRangeEnd = 1147701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder AppendMapFormattedElement(StringBuilder stringBuilder, XElement element, Dictionary<string, Func<StringBuilder, XElement, StringBuilder>> map)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(map);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.NativeMethodInfoPtr_AppendMapFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_Dictionary_2_String_Func_3_StringBuilder_XElement_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D844 File Offset: 0x0000BA44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147701, XrefRangeEnd = 1147714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder AppendSimpleTaggedElement(StringBuilder stringBuilder, XElement element, string startTag, string endTag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(startTag);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(endTag);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.NativeMethodInfoPtr_AppendSimpleTaggedElement_Private_Static_StringBuilder_StringBuilder_XElement_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000D8EC File Offset: 0x0000BAEC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDocsFormatting()
		{
			Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "XmlDocsFormatting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr);
			XmlDocsFormatting.NativeFieldInfoPtr_formattingFunctions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, "formattingFunctions");
			XmlDocsFormatting.NativeFieldInfoPtr_htmlTagMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, "htmlTagMap");
			XmlDocsFormatting.NativeFieldInfoPtr_markdownTagMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, "markdownTagMap");
			XmlDocsFormatting.NativeMethodInfoPtr_AppendFormattedElement_Public_Static_StringBuilder_StringBuilder_XElement_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, 100663524);
			XmlDocsFormatting.NativeMethodInfoPtr_AppendUnformattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, 100663525);
			XmlDocsFormatting.NativeMethodInfoPtr_AppendHtmlFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, 100663526);
			XmlDocsFormatting.NativeMethodInfoPtr_AppendMarkdownFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, 100663527);
			XmlDocsFormatting.NativeMethodInfoPtr_AppendMapFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_Dictionary_2_String_Func_3_StringBuilder_XElement_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, 100663528);
			XmlDocsFormatting.NativeMethodInfoPtr_AppendSimpleTaggedElement_Private_Static_StringBuilder_StringBuilder_XElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, 100663529);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002BBC File Offset: 0x00000DBC
		public XmlDocsFormatting(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000D9FB File Offset: 0x0000BBFB
		public unsafe static Dictionary<XmlDocsFormattingMode, Func<StringBuilder, XElement, StringBuilder>> formattingFunctions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsFormatting.NativeFieldInfoPtr_formattingFunctions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlDocsFormattingMode, Func<StringBuilder, XElement, StringBuilder>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsFormatting.NativeFieldInfoPtr_formattingFunctions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000DA10 File Offset: 0x0000BC10
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000DA3B File Offset: 0x0000BC3B
		public unsafe static Dictionary<string, Func<StringBuilder, XElement, StringBuilder>> htmlTagMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsFormatting.NativeFieldInfoPtr_htmlTagMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Func<StringBuilder, XElement, StringBuilder>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsFormatting.NativeFieldInfoPtr_htmlTagMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000DA50 File Offset: 0x0000BC50
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000DA7B File Offset: 0x0000BC7B
		public unsafe static Dictionary<string, Func<StringBuilder, XElement, StringBuilder>> markdownTagMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsFormatting.NativeFieldInfoPtr_markdownTagMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Func<StringBuilder, XElement, StringBuilder>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsFormatting.NativeFieldInfoPtr_markdownTagMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_formattingFunctions;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_htmlTagMap;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_markdownTagMap;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormattedElement_Public_Static_StringBuilder_StringBuilder_XElement_XmlDocsFormattingMode_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_AppendUnformattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_AppendHtmlFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_AppendMarkdownFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_AppendMapFormattedElement_Private_Static_StringBuilder_StringBuilder_XElement_Dictionary_2_String_Func_3_StringBuilder_XElement_StringBuilder_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_AppendSimpleTaggedElement_Private_Static_StringBuilder_StringBuilder_XElement_String_String_0;

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("Namotion.Reflection.XmlDocsFormatting/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x060002AD RID: 685 RVA: 0x0000DA90 File Offset: 0x0000BC90
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002AE RID: 686 RVA: 0x0000DADC File Offset: 0x0000BCDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147507, XrefRangeEnd = 1147527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_0(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_0_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002AF RID: 687 RVA: 0x0000DB64 File Offset: 0x0000BD64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147527, XrefRangeEnd = 1147547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_1(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_1_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x0000DBEC File Offset: 0x0000BDEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147547, XrefRangeEnd = 1147567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_2(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_2_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B1 RID: 689 RVA: 0x0000DC74 File Offset: 0x0000BE74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147567, XrefRangeEnd = 1147587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_3(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_3_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x0000DCFC File Offset: 0x0000BEFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147587, XrefRangeEnd = 1147605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_4(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_4_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x0000DD84 File Offset: 0x0000BF84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147605, XrefRangeEnd = 1147623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_5(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_5_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000DE0C File Offset: 0x0000C00C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147623, XrefRangeEnd = 1147641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_6(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_6_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x0000DE94 File Offset: 0x0000C094
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147641, XrefRangeEnd = 1147659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringBuilder __cctor_b__9_7(StringBuilder sb, XElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_7_Internal_StringBuilder_StringBuilder_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x0000DF1C File Offset: 0x0000C11C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsFormatting>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663532);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_0_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663533);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_1_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663534);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_2_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663535);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_3_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663536);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_4_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663537);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_5_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663538);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_6_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663539);
				XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_7_Internal_StringBuilder_StringBuilder_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663540);
			}

			// Token: 0x060002B7 RID: 695 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000E010 File Offset: 0x0000C210
			// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000E03B File Offset: 0x0000C23B
			public unsafe static XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsFormatting.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_0_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_1_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_2_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_3_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_4_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_5_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001A9 RID: 425
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_6_Internal_StringBuilder_StringBuilder_XElement_0;

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_7_Internal_StringBuilder_StringBuilder_XElement_0;
		}
	}
}
