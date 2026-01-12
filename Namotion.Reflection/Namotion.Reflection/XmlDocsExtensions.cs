using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Text.RegularExpressions;
using Il2CppSystem.Xml.Linq;

namespace Namotion.Reflection
{
	// Token: 0x02000037 RID: 55
	public static class XmlDocsExtensions : Object
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00009ECC File Offset: 0x000080CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1145693, RefRangeEnd = 1145695, XrefRangeStart = 1145681, XrefRangeEnd = 1145693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsSummary(this CachedType type, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_CachedType_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00009F38 File Offset: 0x00008138
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1145705, RefRangeEnd = 1145706, XrefRangeStart = 1145695, XrefRangeEnd = 1145705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsTag(this CachedType type, string tagName, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tagName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_CachedType_String_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00009FBC File Offset: 0x000081BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1145711, RefRangeEnd = 1145712, XrefRangeStart = 1145706, XrefRangeEnd = 1145711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsTag(this ContextualMemberInfo member, string tagName, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tagName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_ContextualMemberInfo_String_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000A040 File Offset: 0x00008240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145712, XrefRangeEnd = 1145719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsSummary(this Type type, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_Type_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000A0AC File Offset: 0x000082AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145719, XrefRangeEnd = 1145724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsTag(this Type type, string tagName, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tagName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_Type_String_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A130 File Offset: 0x00008330
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1145736, RefRangeEnd = 1145737, XrefRangeStart = 1145724, XrefRangeEnd = 1145736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsSummary(this MemberInfo member, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_MemberInfo_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000A19C File Offset: 0x0000839C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1145752, RefRangeEnd = 1145754, XrefRangeStart = 1145737, XrefRangeEnd = 1145752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XElement GetXmlDocsElement(this MemberInfo member, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsElement_Public_Static_XElement_MemberInfo_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000A214 File Offset: 0x00008414
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1145775, RefRangeEnd = 1145778, XrefRangeStart = 1145754, XrefRangeEnd = 1145775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XElement GetXmlDocsElement(this MemberInfo member, string pathToXmlFile, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pathToXmlFile);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsElement_Public_Static_XElement_MemberInfo_String_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A2A4 File Offset: 0x000084A4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1145800, RefRangeEnd = 1145806, XrefRangeStart = 1145778, XrefRangeEnd = 1145800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsTag(this MemberInfo member, string tagName, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tagName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_MemberInfo_String_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000A328 File Offset: 0x00008528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1145844, RefRangeEnd = 1145845, XrefRangeStart = 1145806, XrefRangeEnd = 1145844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsRecordPropertySummary(this PropertyInfo member, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsRecordPropertySummary_Public_Static_String_PropertyInfo_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000A394 File Offset: 0x00008594
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1145869, RefRangeEnd = 1145871, XrefRangeStart = 1145845, XrefRangeEnd = 1145869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToXmlDocsContent(this XElement element, XmlDocsOptions options = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_ToXmlDocsContent_Public_Static_String_XElement_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000A400 File Offset: 0x00008600
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1145911, RefRangeEnd = 1145913, XrefRangeStart = 1145871, XrefRangeEnd = 1145911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CachingXDocument TryGetXmlDocsDocument(AssemblyName assemblyName, string pathToXmlFile, bool resolveExternalXmlDocs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pathToXmlFile);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveExternalXmlDocs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_TryGetXmlDocsDocument_Private_Static_CachingXDocument_AssemblyName_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CachingXDocument>(intPtr3) : null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000A48C File Offset: 0x0000868C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1145927, RefRangeEnd = 1145930, XrefRangeStart = 1145913, XrefRangeEnd = 1145927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAssemblyIgnored(AssemblyName assemblyName, bool resolveExternalXmlDocs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveExternalXmlDocs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_IsAssemblyIgnored_Private_Static_Boolean_AssemblyName_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000A4F8 File Offset: 0x000086F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145930, XrefRangeEnd = 1145936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XElement GetXmlDocsElement(this MemberInfo member, CachingXDocument xml)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xml);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsElement_Private_Static_XElement_MemberInfo_CachingXDocument_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000A570 File Offset: 0x00008770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1146004, RefRangeEnd = 1146005, XrefRangeStart = 1145936, XrefRangeEnd = 1146004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReplaceInheritdocElements(this MemberInfo member, XElement element, XmlDocsOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_ReplaceInheritdocElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000A5EC File Offset: 0x000087EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1146054, RefRangeEnd = 1146055, XrefRangeStart = 1146005, XrefRangeEnd = 1146054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessInheritdocInterfaceElements(this MemberInfo member, XElement child, XmlDocsOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_ProcessInheritdocInterfaceElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000A668 File Offset: 0x00008868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1146055, XrefRangeEnd = 1146076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveLineBreakWhiteSpaces(string documentation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(documentation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_RemoveLineBreakWhiteSpaces_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000A6BC File Offset: 0x000088BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1146735, RefRangeEnd = 1146737, XrefRangeStart = 1146076, XrefRangeEnd = 1146735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMemberElementName(Object member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetMemberElementName_Internal_Static_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000A710 File Offset: 0x00008910
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1146999, RefRangeEnd = 1147003, XrefRangeStart = 1146737, XrefRangeEnd = 1146999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsPath(Assembly assembly, XmlDocsOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsPath_Public_Static_String_Assembly_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000A77C File Offset: 0x0000897C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1147058, RefRangeEnd = 1147059, XrefRangeStart = 1147003, XrefRangeEnd = 1147058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessInheritDocTypeElements(this MemberInfo member, XElement child, XmlDocsOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_ProcessInheritDocTypeElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000A7F8 File Offset: 0x000089F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1147123, RefRangeEnd = 1147124, XrefRangeStart = 1147059, XrefRangeEnd = 1147123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeByXmlDocTypeName(string xmlDocTypeName, Assembly assembly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlDocTypeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetTypeByXmlDocTypeName_Private_Static_Type_String_Assembly_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000A870 File Offset: 0x00008A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147124, XrefRangeEnd = 1147134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NormalizeTypeName(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_NormalizeTypeName_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000A8C4 File Offset: 0x00008AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1147267, RefRangeEnd = 1147268, XrefRangeStart = 1147134, XrefRangeEnd = 1147267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPathByOs(Object assembly, AssemblyName assemblyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetPathByOs_Private_Static_String_Object_AssemblyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000A930 File Offset: 0x00008B30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1147445, RefRangeEnd = 1147446, XrefRangeStart = 1147268, XrefRangeEnd = 1147445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsPathFromNuGetCacheOrDotNetSdk(string assemblyDirectory, AssemblyName assemblyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyDirectory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsPathFromNuGetCacheOrDotNetSdk_Private_Static_String_String_AssemblyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000A99C File Offset: 0x00008B9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1147500, RefRangeEnd = 1147501, XrefRangeStart = 1147446, XrefRangeEnd = 1147500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlDocsPathFromNuGetCacheFile(string nuGetCacheFile, AssemblyName assemblyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(nuGetCacheFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsPathFromNuGetCacheFile_Private_Static_String_String_AssemblyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000AA08 File Offset: 0x00008C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1147501, XrefRangeEnd = 1147507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCacheKey(string assemblyFullName, bool resolveExternalXmlDocs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyFullName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveExternalXmlDocs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.NativeMethodInfoPtr_GetCacheKey_Private_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000AA70 File Offset: 0x00008C70
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDocsExtensions()
		{
			Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "XmlDocsExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr);
			XmlDocsExtensions.NativeFieldInfoPtr_Cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "Cache");
			XmlDocsExtensions.NativeFieldInfoPtr_ToXmlDocsContentTrimChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "ToXmlDocsContentTrimChars");
			XmlDocsExtensions.NativeFieldInfoPtr_RemoveLineBreakWhiteSpacesTrimChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "RemoveLineBreakWhiteSpacesTrimChars");
			XmlDocsExtensions.NativeFieldInfoPtr_LineBreakRegex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "LineBreakRegex");
			XmlDocsExtensions.NativeFieldInfoPtr_runtimeConfigRegex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "runtimeConfigRegex");
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_CachedType_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663474);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_CachedType_String_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663475);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_ContextualMemberInfo_String_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663476);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_Type_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663477);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_Type_String_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663478);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_MemberInfo_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663479);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsElement_Public_Static_XElement_MemberInfo_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663480);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsElement_Public_Static_XElement_MemberInfo_String_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663481);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_MemberInfo_String_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663482);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsRecordPropertySummary_Public_Static_String_PropertyInfo_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663483);
			XmlDocsExtensions.NativeMethodInfoPtr_ToXmlDocsContent_Public_Static_String_XElement_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663484);
			XmlDocsExtensions.NativeMethodInfoPtr_TryGetXmlDocsDocument_Private_Static_CachingXDocument_AssemblyName_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663485);
			XmlDocsExtensions.NativeMethodInfoPtr_IsAssemblyIgnored_Private_Static_Boolean_AssemblyName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663486);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsElement_Private_Static_XElement_MemberInfo_CachingXDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663487);
			XmlDocsExtensions.NativeMethodInfoPtr_ReplaceInheritdocElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663488);
			XmlDocsExtensions.NativeMethodInfoPtr_ProcessInheritdocInterfaceElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663489);
			XmlDocsExtensions.NativeMethodInfoPtr_RemoveLineBreakWhiteSpaces_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663490);
			XmlDocsExtensions.NativeMethodInfoPtr_GetMemberElementName_Internal_Static_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663491);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsPath_Public_Static_String_Assembly_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663492);
			XmlDocsExtensions.NativeMethodInfoPtr_ProcessInheritDocTypeElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663493);
			XmlDocsExtensions.NativeMethodInfoPtr_GetTypeByXmlDocTypeName_Private_Static_Type_String_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663494);
			XmlDocsExtensions.NativeMethodInfoPtr_NormalizeTypeName_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663495);
			XmlDocsExtensions.NativeMethodInfoPtr_GetPathByOs_Private_Static_String_Object_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663496);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsPathFromNuGetCacheOrDotNetSdk_Private_Static_String_String_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663497);
			XmlDocsExtensions.NativeMethodInfoPtr_GetXmlDocsPathFromNuGetCacheFile_Private_Static_String_String_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663498);
			XmlDocsExtensions.NativeMethodInfoPtr_GetCacheKey_Private_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, 100663499);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00002BBC File Offset: 0x00000DBC
		public XmlDocsExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000AD0C File Offset: 0x00008F0C
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000AD37 File Offset: 0x00008F37
		public unsafe static ConcurrentDictionary<string, CachingXDocument> Cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.NativeFieldInfoPtr_Cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<string, CachingXDocument>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.NativeFieldInfoPtr_Cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000AD4C File Offset: 0x00008F4C
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000AD77 File Offset: 0x00008F77
		public unsafe static Il2CppStructArray<char> ToXmlDocsContentTrimChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.NativeFieldInfoPtr_ToXmlDocsContentTrimChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.NativeFieldInfoPtr_ToXmlDocsContentTrimChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000AD8C File Offset: 0x00008F8C
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000ADB7 File Offset: 0x00008FB7
		public unsafe static Il2CppStructArray<char> RemoveLineBreakWhiteSpacesTrimChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.NativeFieldInfoPtr_RemoveLineBreakWhiteSpacesTrimChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.NativeFieldInfoPtr_RemoveLineBreakWhiteSpacesTrimChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000ADCC File Offset: 0x00008FCC
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000ADF7 File Offset: 0x00008FF7
		public unsafe static Regex LineBreakRegex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.NativeFieldInfoPtr_LineBreakRegex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.NativeFieldInfoPtr_LineBreakRegex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000AE0C File Offset: 0x0000900C
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000AE37 File Offset: 0x00009037
		public unsafe static Regex runtimeConfigRegex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.NativeFieldInfoPtr_runtimeConfigRegex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.NativeFieldInfoPtr_runtimeConfigRegex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeFieldInfoPtr_Cache;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeFieldInfoPtr_ToXmlDocsContentTrimChars;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeFieldInfoPtr_RemoveLineBreakWhiteSpacesTrimChars;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeFieldInfoPtr_LineBreakRegex;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeFieldInfoPtr_runtimeConfigRegex;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_CachedType_XmlDocsOptions_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_CachedType_String_XmlDocsOptions_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_ContextualMemberInfo_String_XmlDocsOptions_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_Type_XmlDocsOptions_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_Type_String_XmlDocsOptions_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsSummary_Public_Static_String_MemberInfo_XmlDocsOptions_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsElement_Public_Static_XElement_MemberInfo_XmlDocsOptions_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsElement_Public_Static_XElement_MemberInfo_String_XmlDocsOptions_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsTag_Public_Static_String_MemberInfo_String_XmlDocsOptions_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsRecordPropertySummary_Public_Static_String_PropertyInfo_XmlDocsOptions_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_ToXmlDocsContent_Public_Static_String_XElement_XmlDocsOptions_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_TryGetXmlDocsDocument_Private_Static_CachingXDocument_AssemblyName_String_Boolean_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_IsAssemblyIgnored_Private_Static_Boolean_AssemblyName_Boolean_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsElement_Private_Static_XElement_MemberInfo_CachingXDocument_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceInheritdocElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_ProcessInheritdocInterfaceElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_RemoveLineBreakWhiteSpaces_Private_Static_String_String_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberElementName_Internal_Static_String_Object_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsPath_Public_Static_String_Assembly_XmlDocsOptions_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_ProcessInheritDocTypeElements_Private_Static_Void_MemberInfo_XElement_XmlDocsOptions_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeByXmlDocTypeName_Private_Static_Type_String_Assembly_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_NormalizeTypeName_Private_Static_String_String_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_GetPathByOs_Private_Static_String_Object_AssemblyName_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsPathFromNuGetCacheOrDotNetSdk_Private_Static_String_String_AssemblyName_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsPathFromNuGetCacheFile_Private_Static_String_String_AssemblyName_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_GetCacheKey_Private_Static_String_String_Boolean_0;

		// Token: 0x02000038 RID: 56
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique : Object
		{
			// Token: 0x060001D1 RID: 465 RVA: 0x0000AE4C File Offset: 0x0000904C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D2 RID: 466 RVA: 0x0000AE98 File Offset: 0x00009098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144801, XrefRangeEnd = 1145389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetMemberElementName_b__33_0(Object p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_0_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x0000AEFC File Offset: 0x000090FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145389, XrefRangeEnd = 1145440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetMemberElementName_b__33_3(Object u)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_3_Internal_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000AF6C File Offset: 0x0000916C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145440, XrefRangeEnd = 1145612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetMemberElementName_b__33_1(ParameterInfo x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_1_Internal_String_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x0000AFD0 File Offset: 0x000091D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145612, XrefRangeEnd = 1145618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetMemberElementName_b__33_4(Type a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_4_Internal_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x0000B034 File Offset: 0x00009234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145618, XrefRangeEnd = 1145647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetMemberElementName_b__33_2(string x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_2_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001D7 RID: 471 RVA: 0x0000B098 File Offset: 0x00009298
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145647, XrefRangeEnd = 1145662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyValuePair<string, Type> _GetTypeByXmlDocTypeName_b__36_0(Type type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_0_Internal_KeyValuePair_2_String_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, Type>(intPtr);
				}
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x0000B0FC File Offset: 0x000092FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145662, XrefRangeEnd = 1145663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetTypeByXmlDocTypeName_b__36_1(KeyValuePair<string, Type> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_1_Internal_String_KeyValuePair_2_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x0000B164 File Offset: 0x00009364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145663, XrefRangeEnd = 1145664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type _GetTypeByXmlDocTypeName_b__36_2(KeyValuePair<string, Type> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_2_Internal_Type_KeyValuePair_2_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000B1D8 File Offset: 0x000093D8
			[CallerCount(0)]
			public unsafe string _GetPathByOs_b__38_0(string f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetPathByOs_b__38_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001DB RID: 475 RVA: 0x0000B23C File Offset: 0x0000943C
			[CallerCount(0)]
			public unsafe string _GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_0(string f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001DC RID: 476 RVA: 0x0000B2A0 File Offset: 0x000094A0
			[CallerCount(0)]
			public unsafe string _GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_2(string f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_2_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001DD RID: 477 RVA: 0x0000B304 File Offset: 0x00009504
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__33_3");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__33_0");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__33_4");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__33_1");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__33_2");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__36_0");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__36_1");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__36_2");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__38_0");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__41_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__41_0");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__41_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, "<>9__41_2");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663502);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_0_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663503);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_3_Internal_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663504);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_1_Internal_String_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663505);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_4_Internal_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663506);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetMemberElementName_b__33_2_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663507);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_0_Internal_KeyValuePair_2_String_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663508);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_1_Internal_String_KeyValuePair_2_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663509);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_2_Internal_Type_KeyValuePair_2_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663510);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetPathByOs_b__38_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663511);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663512);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_2_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>.NativeClassPtr, 100663513);
			}

			// Token: 0x060001DE RID: 478 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B510 File Offset: 0x00009710
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B53B File Offset: 0x0000973B
			public unsafe static XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B550 File Offset: 0x00009750
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B57B File Offset: 0x0000977B
			public unsafe static Func<Object, Object> __9__33_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B590 File Offset: 0x00009790
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B5BB File Offset: 0x000097BB
			public unsafe static Func<Object, string> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B5D0 File Offset: 0x000097D0
			// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B5FB File Offset: 0x000097FB
			public unsafe static Func<Type, string> __9__33_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B610 File Offset: 0x00009810
			// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000B63B File Offset: 0x0000983B
			public unsafe static Func<ParameterInfo, string> __9__33_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParameterInfo, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000B650 File Offset: 0x00009850
			// (set) Token: 0x060001EA RID: 490 RVA: 0x0000B67B File Offset: 0x0000987B
			public unsafe static Func<string, string> __9__33_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__33_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x060001EB RID: 491 RVA: 0x0000B690 File Offset: 0x00009890
			// (set) Token: 0x060001EC RID: 492 RVA: 0x0000B6BB File Offset: 0x000098BB
			public unsafe static Func<Type, KeyValuePair<string, Type>> __9__36_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, KeyValuePair<string, Type>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x060001ED RID: 493 RVA: 0x0000B6D0 File Offset: 0x000098D0
			// (set) Token: 0x060001EE RID: 494 RVA: 0x0000B6FB File Offset: 0x000098FB
			public unsafe static Func<KeyValuePair<string, Type>, string> __9__36_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Type>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x060001EF RID: 495 RVA: 0x0000B710 File Offset: 0x00009910
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000B73B File Offset: 0x0000993B
			public unsafe static Func<KeyValuePair<string, Type>, Type> __9__36_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Type>, Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__36_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000B750 File Offset: 0x00009950
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000B77B File Offset: 0x0000997B
			public unsafe static Func<string, string> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000B790 File Offset: 0x00009990
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000B7BB File Offset: 0x000099BB
			public unsafe static Func<string, string> __9__41_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__41_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__41_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000B7D0 File Offset: 0x000099D0
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000B7FB File Offset: 0x000099FB
			public unsafe static Func<string, string> __9__41_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__41_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2StObFu2TyPaObUnique.NativeFieldInfoPtr___9__41_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400012F RID: 303
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000130 RID: 304
			private static readonly IntPtr NativeFieldInfoPtr___9__33_3;

			// Token: 0x04000131 RID: 305
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x04000132 RID: 306
			private static readonly IntPtr NativeFieldInfoPtr___9__33_4;

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeFieldInfoPtr___9__33_1;

			// Token: 0x04000134 RID: 308
			private static readonly IntPtr NativeFieldInfoPtr___9__33_2;

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeFieldInfoPtr___9__36_0;

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr___9__36_1;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeFieldInfoPtr___9__36_2;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr___9__41_0;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr___9__41_2;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeMethodInfoPtr__GetMemberElementName_b__33_0_Internal_String_Object_0;

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeMethodInfoPtr__GetMemberElementName_b__33_3_Internal_Object_Object_0;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeMethodInfoPtr__GetMemberElementName_b__33_1_Internal_String_ParameterInfo_0;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeMethodInfoPtr__GetMemberElementName_b__33_4_Internal_String_Type_0;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeMethodInfoPtr__GetMemberElementName_b__33_2_Internal_String_String_0;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_0_Internal_KeyValuePair_2_String_Type_Type_0;

			// Token: 0x04000142 RID: 322
			private static readonly IntPtr NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_1_Internal_String_KeyValuePair_2_String_Type_0;

			// Token: 0x04000143 RID: 323
			private static readonly IntPtr NativeMethodInfoPtr__GetTypeByXmlDocTypeName_b__36_2_Internal_Type_KeyValuePair_2_String_Type_0;

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeMethodInfoPtr__GetPathByOs_b__38_0_Internal_String_String_0;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_0_Internal_String_String_0;

			// Token: 0x04000146 RID: 326
			private static readonly IntPtr NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__41_2_Internal_String_String_0;
		}

		// Token: 0x02000039 RID: 57
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>c__DisplayClass17_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrmeUnique : Object
		{
			// Token: 0x060001F7 RID: 503 RVA: 0x0000B810 File Offset: 0x00009A10
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrmeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x0000B85C File Offset: 0x00009A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145664, XrefRangeEnd = 1145671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetXmlDocsRecordPropertySummary_b__0(XElement x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeMethodInfoPtr__GetXmlDocsRecordPropertySummary_b__0_Internal_Boolean_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x0000B8C4 File Offset: 0x00009AC4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrmeUnique()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique>.NativeClassPtr);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeFieldInfoPtr_member = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique>.NativeClassPtr, "member");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique>.NativeClassPtr, 100663514);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeMethodInfoPtr__GetXmlDocsRecordPropertySummary_b__0_Internal_Boolean_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique>.NativeClassPtr, 100663515);
			}

			// Token: 0x060001FA RID: 506 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedPrmeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060001FB RID: 507 RVA: 0x0000B92C File Offset: 0x00009B2C
			// (set) Token: 0x060001FC RID: 508 RVA: 0x0000B960 File Offset: 0x00009B60
			public unsafe PropertyInfo member
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeFieldInfoPtr_member);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedPrmeUnique.NativeFieldInfoPtr_member), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000147 RID: 327
			private static readonly IntPtr NativeFieldInfoPtr_member;

			// Token: 0x04000148 RID: 328
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000149 RID: 329
			private static readonly IntPtr NativeMethodInfoPtr__GetXmlDocsRecordPropertySummary_b__0_Internal_Boolean_XElement_0;
		}

		// Token: 0x0200003A RID: 58
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>c__DisplayClass28_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0 : Object
		{
			// Token: 0x060001FD RID: 509 RVA: 0x0000B988 File Offset: 0x00009B88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001FE RID: 510 RVA: 0x0000B9D4 File Offset: 0x00009BD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ReplaceInheritdocElements_b__0(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeMethodInfoPtr__ReplaceInheritdocElements_b__0_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001FF RID: 511 RVA: 0x0000BA3C File Offset: 0x00009C3C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>c__DisplayClass28_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeFieldInfoPtr_member = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr, "member");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr, "<>9__0");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr, 100663516);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeMethodInfoPtr__ReplaceInheritdocElements_b__0_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0>.NativeClassPtr, 100663517);
			}

			// Token: 0x06000200 RID: 512 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000BAB8 File Offset: 0x00009CB8
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000BAEC File Offset: 0x00009CEC
			public unsafe MemberInfo member
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeFieldInfoPtr_member);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeFieldInfoPtr_member), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000BB14 File Offset: 0x00009D14
			// (set) Token: 0x06000204 RID: 516 RVA: 0x0000BB48 File Offset: 0x00009D48
			public unsafe Func<MemberInfo, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400014A RID: 330
			private static readonly IntPtr NativeFieldInfoPtr_member;

			// Token: 0x0400014B RID: 331
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400014C RID: 332
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeMethodInfoPtr__ReplaceInheritdocElements_b__0_Internal_Boolean_MemberInfo_0;
		}

		// Token: 0x0200003B RID: 59
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>c__DisplayClass29_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1 : Object
		{
			// Token: 0x06000205 RID: 517 RVA: 0x0000BB70 File Offset: 0x00009D70
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000206 RID: 518 RVA: 0x0000BBBC File Offset: 0x00009DBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ProcessInheritdocInterfaceElements_b__0(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeMethodInfoPtr__ProcessInheritdocInterfaceElements_b__0_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000207 RID: 519 RVA: 0x0000BC24 File Offset: 0x00009E24
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>c__DisplayClass29_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeFieldInfoPtr_member = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr, "member");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr, "<>9__0");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr, 100663518);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeMethodInfoPtr__ProcessInheritdocInterfaceElements_b__0_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1>.NativeClassPtr, 100663519);
			}

			// Token: 0x06000208 RID: 520 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000209 RID: 521 RVA: 0x0000BCA0 File Offset: 0x00009EA0
			// (set) Token: 0x0600020A RID: 522 RVA: 0x0000BCD4 File Offset: 0x00009ED4
			public unsafe MemberInfo member
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeFieldInfoPtr_member);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeFieldInfoPtr_member), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600020B RID: 523 RVA: 0x0000BCFC File Offset: 0x00009EFC
			// (set) Token: 0x0600020C RID: 524 RVA: 0x0000BD30 File Offset: 0x00009F30
			public unsafe Func<MemberInfo, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeVomBoMe1.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeFieldInfoPtr_member;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeMethodInfoPtr__ProcessInheritdocInterfaceElements_b__0_Internal_Boolean_MemberInfo_0;
		}

		// Token: 0x0200003C RID: 60
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>c__DisplayClass35_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMereUnique : Object
		{
			// Token: 0x0600020D RID: 525 RVA: 0x0000BD58 File Offset: 0x00009F58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMereUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020E RID: 526 RVA: 0x0000BDA4 File Offset: 0x00009FA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145671, XrefRangeEnd = 1145678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ProcessInheritDocTypeElements_b__0(XElement x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeMethodInfoPtr__ProcessInheritDocTypeElements_b__0_Internal_Boolean_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000BE0C File Offset: 0x0000A00C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMereUnique()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>c__DisplayClass35_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique>.NativeClassPtr);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeFieldInfoPtr_referencedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique>.NativeClassPtr, "referencedType");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique>.NativeClassPtr, 100663520);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeMethodInfoPtr__ProcessInheritDocTypeElements_b__0_Internal_Boolean_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique>.NativeClassPtr, 100663521);
			}

			// Token: 0x06000210 RID: 528 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedMereUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000211 RID: 529 RVA: 0x0000BE74 File Offset: 0x0000A074
			// (set) Token: 0x06000212 RID: 530 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
			public unsafe MemberInfo referencedType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeFieldInfoPtr_referencedType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedMereUnique.NativeFieldInfoPtr_referencedType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeFieldInfoPtr_referencedType;

			// Token: 0x04000153 RID: 339
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000154 RID: 340
			private static readonly IntPtr NativeMethodInfoPtr__ProcessInheritDocTypeElements_b__0_Internal_Boolean_XElement_0;
		}

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>c__DisplayClass41_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStseUnique : Object
		{
			// Token: 0x06000213 RID: 531 RVA: 0x0000BED0 File Offset: 0x0000A0D0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0000BF1C File Offset: 0x0000A11C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1145678, XrefRangeEnd = 1145681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__1(string f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__1_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000215 RID: 533 RVA: 0x0000BF84 File Offset: 0x0000A184
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStseUnique()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>c__DisplayClass41_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique>.NativeClassPtr);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeFieldInfoPtr_search = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique>.NativeClassPtr, "search");
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique>.NativeClassPtr, 100663522);
				XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__1_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique>.NativeClassPtr, 100663523);
			}

			// Token: 0x06000216 RID: 534 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedStseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x06000217 RID: 535 RVA: 0x0000BFEC File Offset: 0x0000A1EC
			// (set) Token: 0x06000218 RID: 536 RVA: 0x0000C015 File Offset: 0x0000A215
			public unsafe string search
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeFieldInfoPtr_search);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocsExtensions.ObjectCompilerGeneratedNPrivateSealedStseUnique.NativeFieldInfoPtr_search), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr_search;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeMethodInfoPtr__GetXmlDocsPathFromNuGetCacheOrDotNetSdk_b__1_Internal_Boolean_String_0;
		}

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>o__33")]
		public static class __o__33 : Object
		{
			// Token: 0x06000219 RID: 537 RVA: 0x0000C03C File Offset: 0x0000A23C
			// Note: this type is marked as 'beforefieldinit'.
			static __o__33()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>o__33");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr);
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__0");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__1");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__2");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__3");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__4");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__5");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__6");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__7");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__8");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__9");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__10");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__11");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__12");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__13");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__14");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__15");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__16");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__17");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__18");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__19");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__20");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__21");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__22");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__23");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__24");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__25");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__26");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__27");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__28");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__29");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__30");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__31");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__32");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__33");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__34");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__35");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__36");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__37");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__38");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__39");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__40");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__41");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__42 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__42");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__43 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__43");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__44 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__44");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__45 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__45");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__46 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__46");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__47 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__47");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__48 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__48");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__49 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__49");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__50");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__51 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__51");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__52 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__52");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__53 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__53");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__54 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__54");
				XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__55 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__33>.NativeClassPtr, "<>p__55");
			}

			// Token: 0x0600021A RID: 538 RVA: 0x00002BBC File Offset: 0x00000DBC
			public __o__33(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600021B RID: 539 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
			// (set) Token: 0x0600021C RID: 540 RVA: 0x0000C4F3 File Offset: 0x0000A6F3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x0600021D RID: 541 RVA: 0x0000C508 File Offset: 0x0000A708
			// (set) Token: 0x0600021E RID: 542 RVA: 0x0000C533 File Offset: 0x0000A733
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x0600021F RID: 543 RVA: 0x0000C548 File Offset: 0x0000A748
			// (set) Token: 0x06000220 RID: 544 RVA: 0x0000C573 File Offset: 0x0000A773
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000221 RID: 545 RVA: 0x0000C588 File Offset: 0x0000A788
			// (set) Token: 0x06000222 RID: 546 RVA: 0x0000C5B3 File Offset: 0x0000A7B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x06000223 RID: 547 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
			// (set) Token: 0x06000224 RID: 548 RVA: 0x0000C5F3 File Offset: 0x0000A7F3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x06000225 RID: 549 RVA: 0x0000C608 File Offset: 0x0000A808
			// (set) Token: 0x06000226 RID: 550 RVA: 0x0000C633 File Offset: 0x0000A833
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x06000227 RID: 551 RVA: 0x0000C648 File Offset: 0x0000A848
			// (set) Token: 0x06000228 RID: 552 RVA: 0x0000C673 File Offset: 0x0000A873
			public unsafe static CallSite<Func<CallSite, Object, string, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x06000229 RID: 553 RVA: 0x0000C688 File Offset: 0x0000A888
			// (set) Token: 0x0600022A RID: 554 RVA: 0x0000C6B3 File Offset: 0x0000A8B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x0600022B RID: 555 RVA: 0x0000C6C8 File Offset: 0x0000A8C8
			// (set) Token: 0x0600022C RID: 556 RVA: 0x0000C6F3 File Offset: 0x0000A8F3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x0600022D RID: 557 RVA: 0x0000C708 File Offset: 0x0000A908
			// (set) Token: 0x0600022E RID: 558 RVA: 0x0000C733 File Offset: 0x0000A933
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x0600022F RID: 559 RVA: 0x0000C748 File Offset: 0x0000A948
			// (set) Token: 0x06000230 RID: 560 RVA: 0x0000C773 File Offset: 0x0000A973
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06000231 RID: 561 RVA: 0x0000C788 File Offset: 0x0000A988
			// (set) Token: 0x06000232 RID: 562 RVA: 0x0000C7B3 File Offset: 0x0000A9B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x06000233 RID: 563 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
			// (set) Token: 0x06000234 RID: 564 RVA: 0x0000C7F3 File Offset: 0x0000A9F3
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06000235 RID: 565 RVA: 0x0000C808 File Offset: 0x0000AA08
			// (set) Token: 0x06000236 RID: 566 RVA: 0x0000C833 File Offset: 0x0000AA33
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x06000237 RID: 567 RVA: 0x0000C848 File Offset: 0x0000AA48
			// (set) Token: 0x06000238 RID: 568 RVA: 0x0000C873 File Offset: 0x0000AA73
			public unsafe static CallSite<Func<CallSite, string, Object, Object>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, string, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000239 RID: 569 RVA: 0x0000C888 File Offset: 0x0000AA88
			// (set) Token: 0x0600023A RID: 570 RVA: 0x0000C8B3 File Offset: 0x0000AAB3
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x0600023B RID: 571 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
			// (set) Token: 0x0600023C RID: 572 RVA: 0x0000C8F3 File Offset: 0x0000AAF3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x0600023D RID: 573 RVA: 0x0000C908 File Offset: 0x0000AB08
			// (set) Token: 0x0600023E RID: 574 RVA: 0x0000C933 File Offset: 0x0000AB33
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x0600023F RID: 575 RVA: 0x0000C948 File Offset: 0x0000AB48
			// (set) Token: 0x06000240 RID: 576 RVA: 0x0000C973 File Offset: 0x0000AB73
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06000241 RID: 577 RVA: 0x0000C988 File Offset: 0x0000AB88
			// (set) Token: 0x06000242 RID: 578 RVA: 0x0000C9B3 File Offset: 0x0000ABB3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06000243 RID: 579 RVA: 0x0000C9C8 File Offset: 0x0000ABC8
			// (set) Token: 0x06000244 RID: 580 RVA: 0x0000C9F3 File Offset: 0x0000ABF3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x06000245 RID: 581 RVA: 0x0000CA08 File Offset: 0x0000AC08
			// (set) Token: 0x06000246 RID: 582 RVA: 0x0000CA33 File Offset: 0x0000AC33
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x06000247 RID: 583 RVA: 0x0000CA48 File Offset: 0x0000AC48
			// (set) Token: 0x06000248 RID: 584 RVA: 0x0000CA73 File Offset: 0x0000AC73
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06000249 RID: 585 RVA: 0x0000CA88 File Offset: 0x0000AC88
			// (set) Token: 0x0600024A RID: 586 RVA: 0x0000CAB3 File Offset: 0x0000ACB3
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x0600024B RID: 587 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
			// (set) Token: 0x0600024C RID: 588 RVA: 0x0000CAF3 File Offset: 0x0000ACF3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x0600024D RID: 589 RVA: 0x0000CB08 File Offset: 0x0000AD08
			// (set) Token: 0x0600024E RID: 590 RVA: 0x0000CB33 File Offset: 0x0000AD33
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x0600024F RID: 591 RVA: 0x0000CB48 File Offset: 0x0000AD48
			// (set) Token: 0x06000250 RID: 592 RVA: 0x0000CB73 File Offset: 0x0000AD73
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000251 RID: 593 RVA: 0x0000CB88 File Offset: 0x0000AD88
			// (set) Token: 0x06000252 RID: 594 RVA: 0x0000CBB3 File Offset: 0x0000ADB3
			public unsafe static CallSite<Func<CallSite, Object, int, Object>> __p__27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000253 RID: 595 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
			// (set) Token: 0x06000254 RID: 596 RVA: 0x0000CBF3 File Offset: 0x0000ADF3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000255 RID: 597 RVA: 0x0000CC08 File Offset: 0x0000AE08
			// (set) Token: 0x06000256 RID: 598 RVA: 0x0000CC33 File Offset: 0x0000AE33
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000257 RID: 599 RVA: 0x0000CC48 File Offset: 0x0000AE48
			// (set) Token: 0x06000258 RID: 600 RVA: 0x0000CC73 File Offset: 0x0000AE73
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x06000259 RID: 601 RVA: 0x0000CC88 File Offset: 0x0000AE88
			// (set) Token: 0x0600025A RID: 602 RVA: 0x0000CCB3 File Offset: 0x0000AEB3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x0600025B RID: 603 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
			// (set) Token: 0x0600025C RID: 604 RVA: 0x0000CCF3 File Offset: 0x0000AEF3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x0600025D RID: 605 RVA: 0x0000CD08 File Offset: 0x0000AF08
			// (set) Token: 0x0600025E RID: 606 RVA: 0x0000CD33 File Offset: 0x0000AF33
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x0600025F RID: 607 RVA: 0x0000CD48 File Offset: 0x0000AF48
			// (set) Token: 0x06000260 RID: 608 RVA: 0x0000CD73 File Offset: 0x0000AF73
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000261 RID: 609 RVA: 0x0000CD88 File Offset: 0x0000AF88
			// (set) Token: 0x06000262 RID: 610 RVA: 0x0000CDB3 File Offset: 0x0000AFB3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000263 RID: 611 RVA: 0x0000CDC8 File Offset: 0x0000AFC8
			// (set) Token: 0x06000264 RID: 612 RVA: 0x0000CDF3 File Offset: 0x0000AFF3
			public unsafe static CallSite<Func<CallSite, Object, ICollection>> __p__36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, ICollection>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000265 RID: 613 RVA: 0x0000CE08 File Offset: 0x0000B008
			// (set) Token: 0x06000266 RID: 614 RVA: 0x0000CE33 File Offset: 0x0000B033
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000267 RID: 615 RVA: 0x0000CE48 File Offset: 0x0000B048
			// (set) Token: 0x06000268 RID: 616 RVA: 0x0000CE73 File Offset: 0x0000B073
			public unsafe static CallSite<Func<CallSite, string, Object, Object>> __p__38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, string, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000269 RID: 617 RVA: 0x0000CE88 File Offset: 0x0000B088
			// (set) Token: 0x0600026A RID: 618 RVA: 0x0000CEB3 File Offset: 0x0000B0B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x0600026B RID: 619 RVA: 0x0000CEC8 File Offset: 0x0000B0C8
			// (set) Token: 0x0600026C RID: 620 RVA: 0x0000CEF3 File Offset: 0x0000B0F3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x0600026D RID: 621 RVA: 0x0000CF08 File Offset: 0x0000B108
			// (set) Token: 0x0600026E RID: 622 RVA: 0x0000CF33 File Offset: 0x0000B133
			public unsafe static CallSite<Func<CallSite, string, Object, Object>> __p__41
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__41, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, string, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__41, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600026F RID: 623 RVA: 0x0000CF48 File Offset: 0x0000B148
			// (set) Token: 0x06000270 RID: 624 RVA: 0x0000CF73 File Offset: 0x0000B173
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__42
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__42, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__42, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000271 RID: 625 RVA: 0x0000CF88 File Offset: 0x0000B188
			// (set) Token: 0x06000272 RID: 626 RVA: 0x0000CFB3 File Offset: 0x0000B1B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__43
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__43, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__43, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000273 RID: 627 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
			// (set) Token: 0x06000274 RID: 628 RVA: 0x0000CFF3 File Offset: 0x0000B1F3
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__44
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__44, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__44, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000275 RID: 629 RVA: 0x0000D008 File Offset: 0x0000B208
			// (set) Token: 0x06000276 RID: 630 RVA: 0x0000D033 File Offset: 0x0000B233
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__45
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__45, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__45, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000277 RID: 631 RVA: 0x0000D048 File Offset: 0x0000B248
			// (set) Token: 0x06000278 RID: 632 RVA: 0x0000D073 File Offset: 0x0000B273
			public unsafe static CallSite<Func<CallSite, Object, MethodBase>> __p__46
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__46, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, MethodBase>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__46, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000279 RID: 633 RVA: 0x0000D088 File Offset: 0x0000B288
			// (set) Token: 0x0600027A RID: 634 RVA: 0x0000D0B3 File Offset: 0x0000B2B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__47
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__47, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__47, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x0600027B RID: 635 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
			// (set) Token: 0x0600027C RID: 636 RVA: 0x0000D0F3 File Offset: 0x0000B2F3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__48
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__48, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__48, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600027D RID: 637 RVA: 0x0000D108 File Offset: 0x0000B308
			// (set) Token: 0x0600027E RID: 638 RVA: 0x0000D133 File Offset: 0x0000B333
			public unsafe static CallSite<Func<CallSite, Object, int, Object>> __p__49
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__49, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__49, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x0600027F RID: 639 RVA: 0x0000D148 File Offset: 0x0000B348
			// (set) Token: 0x06000280 RID: 640 RVA: 0x0000D173 File Offset: 0x0000B373
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__50
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__50, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__50, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000281 RID: 641 RVA: 0x0000D188 File Offset: 0x0000B388
			// (set) Token: 0x06000282 RID: 642 RVA: 0x0000D1B3 File Offset: 0x0000B3B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__51
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__51, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__51, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000283 RID: 643 RVA: 0x0000D1C8 File Offset: 0x0000B3C8
			// (set) Token: 0x06000284 RID: 644 RVA: 0x0000D1F3 File Offset: 0x0000B3F3
			public unsafe static CallSite<Func<CallSite, Object, Il2CppReferenceArray<Type>>> __p__52
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__52, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Il2CppReferenceArray<Type>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__52, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000285 RID: 645 RVA: 0x0000D208 File Offset: 0x0000B408
			// (set) Token: 0x06000286 RID: 646 RVA: 0x0000D233 File Offset: 0x0000B433
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__53
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__53, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__53, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000287 RID: 647 RVA: 0x0000D248 File Offset: 0x0000B448
			// (set) Token: 0x06000288 RID: 648 RVA: 0x0000D273 File Offset: 0x0000B473
			public unsafe static CallSite<Func<CallSite, Type, Object, Func<Object, string>, Object>> __p__54
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__54, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Func<Object, string>, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__54, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000289 RID: 649 RVA: 0x0000D288 File Offset: 0x0000B488
			// (set) Token: 0x0600028A RID: 650 RVA: 0x0000D2B3 File Offset: 0x0000B4B3
			public unsafe static CallSite<Func<CallSite, Object, IEnumerable<string>>> __p__55
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__55, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, IEnumerable<string>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__33.NativeFieldInfoPtr___p__55, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x0400015F RID: 351
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x04000160 RID: 352
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x04000161 RID: 353
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x04000163 RID: 355
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeFieldInfoPtr___p__14;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeFieldInfoPtr___p__15;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeFieldInfoPtr___p__16;

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeFieldInfoPtr___p__17;

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeFieldInfoPtr___p__18;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeFieldInfoPtr___p__19;

			// Token: 0x0400016C RID: 364
			private static readonly IntPtr NativeFieldInfoPtr___p__20;

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeFieldInfoPtr___p__21;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeFieldInfoPtr___p__22;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeFieldInfoPtr___p__23;

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeFieldInfoPtr___p__24;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeFieldInfoPtr___p__25;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeFieldInfoPtr___p__26;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeFieldInfoPtr___p__27;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeFieldInfoPtr___p__28;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeFieldInfoPtr___p__29;

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeFieldInfoPtr___p__30;

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeFieldInfoPtr___p__31;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr___p__32;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr___p__33;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr___p__34;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr___p__35;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeFieldInfoPtr___p__36;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeFieldInfoPtr___p__37;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeFieldInfoPtr___p__38;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeFieldInfoPtr___p__39;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeFieldInfoPtr___p__40;

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeFieldInfoPtr___p__41;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeFieldInfoPtr___p__42;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeFieldInfoPtr___p__43;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeFieldInfoPtr___p__44;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeFieldInfoPtr___p__45;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeFieldInfoPtr___p__46;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeFieldInfoPtr___p__47;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeFieldInfoPtr___p__48;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeFieldInfoPtr___p__49;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeFieldInfoPtr___p__50;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeFieldInfoPtr___p__51;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeFieldInfoPtr___p__52;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeFieldInfoPtr___p__53;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeFieldInfoPtr___p__54;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeFieldInfoPtr___p__55;
		}

		// Token: 0x0200003F RID: 63
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>o__34")]
		public static class __o__34 : Object
		{
			// Token: 0x0600028B RID: 651 RVA: 0x0000D2C8 File Offset: 0x0000B4C8
			// Note: this type is marked as 'beforefieldinit'.
			static __o__34()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>o__34");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr);
				XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr, "<>p__0");
				XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr, "<>p__1");
				XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr, "<>p__2");
				XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr, "<>p__3");
				XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr, "<>p__4");
				XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__34>.NativeClassPtr, "<>p__5");
			}

			// Token: 0x0600028C RID: 652 RVA: 0x00002BBC File Offset: 0x00000DBC
			public __o__34(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x0600028D RID: 653 RVA: 0x0000D36C File Offset: 0x0000B56C
			// (set) Token: 0x0600028E RID: 654 RVA: 0x0000D397 File Offset: 0x0000B597
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x0600028F RID: 655 RVA: 0x0000D3AC File Offset: 0x0000B5AC
			// (set) Token: 0x06000290 RID: 656 RVA: 0x0000D3D7 File Offset: 0x0000B5D7
			public unsafe static CallSite<Func<CallSite, Type, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000291 RID: 657 RVA: 0x0000D3EC File Offset: 0x0000B5EC
			// (set) Token: 0x06000292 RID: 658 RVA: 0x0000D417 File Offset: 0x0000B617
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000293 RID: 659 RVA: 0x0000D42C File Offset: 0x0000B62C
			// (set) Token: 0x06000294 RID: 660 RVA: 0x0000D457 File Offset: 0x0000B657
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000295 RID: 661 RVA: 0x0000D46C File Offset: 0x0000B66C
			// (set) Token: 0x06000296 RID: 662 RVA: 0x0000D497 File Offset: 0x0000B697
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000297 RID: 663 RVA: 0x0000D4AC File Offset: 0x0000B6AC
			// (set) Token: 0x06000298 RID: 664 RVA: 0x0000D4D7 File Offset: 0x0000B6D7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__34.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr___p__5;
		}

		// Token: 0x02000040 RID: 64
		[ObfuscatedName("Namotion.Reflection.XmlDocsExtensions/<>o__38")]
		public static class __o__38 : Object
		{
			// Token: 0x06000299 RID: 665 RVA: 0x0000D4EC File Offset: 0x0000B6EC
			// Note: this type is marked as 'beforefieldinit'.
			static __o__38()
			{
				Il2CppClassPointerStore<XmlDocsExtensions.__o__38>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDocsExtensions>.NativeClassPtr, "<>o__38");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsExtensions.__o__38>.NativeClassPtr);
				XmlDocsExtensions.__o__38.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__38>.NativeClassPtr, "<>p__0");
				XmlDocsExtensions.__o__38.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocsExtensions.__o__38>.NativeClassPtr, "<>p__1");
			}

			// Token: 0x0600029A RID: 666 RVA: 0x00002BBC File Offset: 0x00000DBC
			public __o__38(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x0600029B RID: 667 RVA: 0x0000D540 File Offset: 0x0000B740
			// (set) Token: 0x0600029C RID: 668 RVA: 0x0000D56B File Offset: 0x0000B76B
			public unsafe static CallSite<Func<CallSite, Type, Object, AssemblyName, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__38.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, AssemblyName, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__38.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x0600029D RID: 669 RVA: 0x0000D580 File Offset: 0x0000B780
			// (set) Token: 0x0600029E RID: 670 RVA: 0x0000D5AB File Offset: 0x0000B7AB
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlDocsExtensions.__o__38.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlDocsExtensions.__o__38.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr___p__1;
		}
	}
}
