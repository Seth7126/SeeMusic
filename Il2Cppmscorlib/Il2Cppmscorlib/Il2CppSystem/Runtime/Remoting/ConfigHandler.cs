using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Xml;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200042C RID: 1068
	public class ConfigHandler : Object
	{
		// Token: 0x0600340D RID: 13325 RVA: 0x00123CC4 File Offset: 0x00121EC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319385, RefRangeEnd = 1319386, XrefRangeStart = 1319371, XrefRangeEnd = 1319385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfigHandler(bool onlyDelayedChannels)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onlyDelayedChannels;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x00123D24 File Offset: 0x00121F24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1319388, RefRangeEnd = 1319390, XrefRangeStart = 1319386, XrefRangeEnd = 1319388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidatePath(string element, Il2CppStringArray paths = null)
		{
			if (paths == null)
			{
				paths = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paths);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ValidatePath_Private_Void_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x00123DAC File Offset: 0x00121FAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1319396, RefRangeEnd = 1319398, XrefRangeStart = 1319390, XrefRangeEnd = 1319396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckPath(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_CheckPath_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x00123E14 File Offset: 0x00122014
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnStartParsing(SmallXmlParser parser)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parser);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnStartParsing_Public_Virtual_Final_New_Void_SmallXmlParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x00123E70 File Offset: 0x00122070
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnProcessingInstruction(string name, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnProcessingInstruction_Public_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x00123EE4 File Offset: 0x001220E4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnIgnorableWhitespace(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnIgnorableWhitespace_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x00123F40 File Offset: 0x00122140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319398, XrefRangeEnd = 1319406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnStartElement(string name, SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnStartElement_Public_Virtual_Final_New_Void_String_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x00123FB4 File Offset: 0x001221B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319509, RefRangeEnd = 1319510, XrefRangeStart = 1319406, XrefRangeEnd = 1319509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseElement(string name, SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ParseElement_Public_Void_String_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x00124028 File Offset: 0x00122228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319510, XrefRangeEnd = 1319514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEndElement(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnEndElement_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x00124084 File Offset: 0x00122284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319514, XrefRangeEnd = 1319540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadCustomProviderData(string name, SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadCustomProviderData_Private_Void_String_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x001240F8 File Offset: 0x001222F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319540, XrefRangeEnd = 1319586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadLifetine(SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadLifetine_Private_Void_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x00124154 File Offset: 0x00122354
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1319620, RefRangeEnd = 1319624, XrefRangeStart = 1319586, XrefRangeEnd = 1319620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan ParseTime(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ParseTime_Private_TimeSpan_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x001241BC File Offset: 0x001223BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319624, XrefRangeEnd = 1319696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadChannel(SmallXmlParser.IAttrList attrs, bool isTemplate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTemplate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadChannel_Private_Void_IAttrList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x00124228 File Offset: 0x00122428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319696, XrefRangeEnd = 1319743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProviderData ReadProvider(string name, SmallXmlParser.IAttrList attrs, bool isTemplate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTemplate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadProvider_Private_ProviderData_String_IAttrList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProviderData>(intPtr3) : null;
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x001242C0 File Offset: 0x001224C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319743, XrefRangeEnd = 1319754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadClientActivated(SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadClientActivated_Private_Void_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x0012431C File Offset: 0x0012251C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319754, XrefRangeEnd = 1319762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadServiceActivated(SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadServiceActivated_Private_Void_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x00124378 File Offset: 0x00122578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319762, XrefRangeEnd = 1319782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadClientWellKnown(SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadClientWellKnown_Private_Void_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x001243D4 File Offset: 0x001225D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319782, XrefRangeEnd = 1319812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadServiceWellKnown(SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadServiceWellKnown_Private_Void_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x00124430 File Offset: 0x00122630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319812, XrefRangeEnd = 1319834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadInteropXml(SmallXmlParser.IAttrList attrs, bool isElement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isElement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadInteropXml_Private_Void_IAttrList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x0012449C File Offset: 0x0012269C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319863, RefRangeEnd = 1319864, XrefRangeStart = 1319834, XrefRangeEnd = 1319863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadPreload(SmallXmlParser.IAttrList attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ReadPreload_Private_Void_IAttrList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x001244F8 File Offset: 0x001226F8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1319870, RefRangeEnd = 1319880, XrefRangeStart = 1319864, XrefRangeEnd = 1319870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetNotNull(SmallXmlParser.IAttrList attrs, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_GetNotNull_Private_String_IAttrList_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x00124574 File Offset: 0x00122774
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1319887, RefRangeEnd = 1319892, XrefRangeStart = 1319880, XrefRangeEnd = 1319887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ExtractAssembly(ref string type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(type);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_ExtractAssembly_Private_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				type = IL2CPP.Il2CppStringToManaged(intPtr);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x001245F0 File Offset: 0x001227F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnChars(string ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ch);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnChars_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x0012464C File Offset: 0x0012284C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319892, XrefRangeEnd = 1319907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEndParsing(SmallXmlParser parser)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parser);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigHandler.NativeMethodInfoPtr_OnEndParsing_Public_Virtual_Final_New_Void_SmallXmlParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x001246A5 File Offset: 0x001228A5
		public void ValidatePath(string element, params string[] paths)
		{
			this.ValidatePath(element, new Il2CppStringArray(paths));
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x001246BC File Offset: 0x001228BC
		// Note: this type is marked as 'beforefieldinit'.
		static ConfigHandler()
		{
			Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ConfigHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr);
			ConfigHandler.NativeFieldInfoPtr_typeEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "typeEntries");
			ConfigHandler.NativeFieldInfoPtr_channelInstances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "channelInstances");
			ConfigHandler.NativeFieldInfoPtr_currentChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "currentChannel");
			ConfigHandler.NativeFieldInfoPtr_currentProviderData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "currentProviderData");
			ConfigHandler.NativeFieldInfoPtr_currentClientUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "currentClientUrl");
			ConfigHandler.NativeFieldInfoPtr_appName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "appName");
			ConfigHandler.NativeFieldInfoPtr_currentXmlPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "currentXmlPath");
			ConfigHandler.NativeFieldInfoPtr_onlyDelayedChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, "onlyDelayedChannels");
			ConfigHandler.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670630);
			ConfigHandler.NativeMethodInfoPtr_ValidatePath_Private_Void_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670631);
			ConfigHandler.NativeMethodInfoPtr_CheckPath_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670632);
			ConfigHandler.NativeMethodInfoPtr_OnStartParsing_Public_Virtual_Final_New_Void_SmallXmlParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670633);
			ConfigHandler.NativeMethodInfoPtr_OnProcessingInstruction_Public_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670634);
			ConfigHandler.NativeMethodInfoPtr_OnIgnorableWhitespace_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670635);
			ConfigHandler.NativeMethodInfoPtr_OnStartElement_Public_Virtual_Final_New_Void_String_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670636);
			ConfigHandler.NativeMethodInfoPtr_ParseElement_Public_Void_String_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670637);
			ConfigHandler.NativeMethodInfoPtr_OnEndElement_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670638);
			ConfigHandler.NativeMethodInfoPtr_ReadCustomProviderData_Private_Void_String_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670639);
			ConfigHandler.NativeMethodInfoPtr_ReadLifetine_Private_Void_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670640);
			ConfigHandler.NativeMethodInfoPtr_ParseTime_Private_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670641);
			ConfigHandler.NativeMethodInfoPtr_ReadChannel_Private_Void_IAttrList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670642);
			ConfigHandler.NativeMethodInfoPtr_ReadProvider_Private_ProviderData_String_IAttrList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670643);
			ConfigHandler.NativeMethodInfoPtr_ReadClientActivated_Private_Void_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670644);
			ConfigHandler.NativeMethodInfoPtr_ReadServiceActivated_Private_Void_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670645);
			ConfigHandler.NativeMethodInfoPtr_ReadClientWellKnown_Private_Void_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670646);
			ConfigHandler.NativeMethodInfoPtr_ReadServiceWellKnown_Private_Void_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670647);
			ConfigHandler.NativeMethodInfoPtr_ReadInteropXml_Private_Void_IAttrList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670648);
			ConfigHandler.NativeMethodInfoPtr_ReadPreload_Private_Void_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670649);
			ConfigHandler.NativeMethodInfoPtr_GetNotNull_Private_String_IAttrList_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670650);
			ConfigHandler.NativeMethodInfoPtr_ExtractAssembly_Private_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670651);
			ConfigHandler.NativeMethodInfoPtr_OnChars_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670652);
			ConfigHandler.NativeMethodInfoPtr_OnEndParsing_Public_Virtual_Final_New_Void_SmallXmlParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigHandler>.NativeClassPtr, 100670653);
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x0000215C File Offset: 0x0000035C
		public ConfigHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06003428 RID: 13352 RVA: 0x0012496C File Offset: 0x00122B6C
		// (set) Token: 0x06003429 RID: 13353 RVA: 0x001249A0 File Offset: 0x00122BA0
		public unsafe ArrayList typeEntries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_typeEntries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_typeEntries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600342A RID: 13354 RVA: 0x001249C8 File Offset: 0x00122BC8
		// (set) Token: 0x0600342B RID: 13355 RVA: 0x001249FC File Offset: 0x00122BFC
		public unsafe ArrayList channelInstances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_channelInstances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_channelInstances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x0600342C RID: 13356 RVA: 0x00124A24 File Offset: 0x00122C24
		// (set) Token: 0x0600342D RID: 13357 RVA: 0x00124A58 File Offset: 0x00122C58
		public unsafe ChannelData currentChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentChannel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ChannelData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentChannel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600342E RID: 13358 RVA: 0x00124A80 File Offset: 0x00122C80
		// (set) Token: 0x0600342F RID: 13359 RVA: 0x00124AB4 File Offset: 0x00122CB4
		public unsafe Stack currentProviderData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentProviderData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentProviderData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06003430 RID: 13360 RVA: 0x00124ADC File Offset: 0x00122CDC
		// (set) Token: 0x06003431 RID: 13361 RVA: 0x00124B05 File Offset: 0x00122D05
		public unsafe string currentClientUrl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentClientUrl);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentClientUrl), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06003432 RID: 13362 RVA: 0x00124B2C File Offset: 0x00122D2C
		// (set) Token: 0x06003433 RID: 13363 RVA: 0x00124B55 File Offset: 0x00122D55
		public unsafe string appName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_appName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_appName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06003434 RID: 13364 RVA: 0x00124B7C File Offset: 0x00122D7C
		// (set) Token: 0x06003435 RID: 13365 RVA: 0x00124BA5 File Offset: 0x00122DA5
		public unsafe string currentXmlPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentXmlPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_currentXmlPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06003436 RID: 13366 RVA: 0x00124BCC File Offset: 0x00122DCC
		// (set) Token: 0x06003437 RID: 13367 RVA: 0x00124BF4 File Offset: 0x00122DF4
		public unsafe bool onlyDelayedChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_onlyDelayedChannels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigHandler.NativeFieldInfoPtr_onlyDelayedChannels)) = value;
			}
		}

		// Token: 0x04002D99 RID: 11673
		private static readonly IntPtr NativeFieldInfoPtr_typeEntries;

		// Token: 0x04002D9A RID: 11674
		private static readonly IntPtr NativeFieldInfoPtr_channelInstances;

		// Token: 0x04002D9B RID: 11675
		private static readonly IntPtr NativeFieldInfoPtr_currentChannel;

		// Token: 0x04002D9C RID: 11676
		private static readonly IntPtr NativeFieldInfoPtr_currentProviderData;

		// Token: 0x04002D9D RID: 11677
		private static readonly IntPtr NativeFieldInfoPtr_currentClientUrl;

		// Token: 0x04002D9E RID: 11678
		private static readonly IntPtr NativeFieldInfoPtr_appName;

		// Token: 0x04002D9F RID: 11679
		private static readonly IntPtr NativeFieldInfoPtr_currentXmlPath;

		// Token: 0x04002DA0 RID: 11680
		private static readonly IntPtr NativeFieldInfoPtr_onlyDelayedChannels;

		// Token: 0x04002DA1 RID: 11681
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04002DA2 RID: 11682
		private static readonly IntPtr NativeMethodInfoPtr_ValidatePath_Private_Void_String_Il2CppStringArray_0;

		// Token: 0x04002DA3 RID: 11683
		private static readonly IntPtr NativeMethodInfoPtr_CheckPath_Private_Boolean_String_0;

		// Token: 0x04002DA4 RID: 11684
		private static readonly IntPtr NativeMethodInfoPtr_OnStartParsing_Public_Virtual_Final_New_Void_SmallXmlParser_0;

		// Token: 0x04002DA5 RID: 11685
		private static readonly IntPtr NativeMethodInfoPtr_OnProcessingInstruction_Public_Virtual_Final_New_Void_String_String_0;

		// Token: 0x04002DA6 RID: 11686
		private static readonly IntPtr NativeMethodInfoPtr_OnIgnorableWhitespace_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04002DA7 RID: 11687
		private static readonly IntPtr NativeMethodInfoPtr_OnStartElement_Public_Virtual_Final_New_Void_String_IAttrList_0;

		// Token: 0x04002DA8 RID: 11688
		private static readonly IntPtr NativeMethodInfoPtr_ParseElement_Public_Void_String_IAttrList_0;

		// Token: 0x04002DA9 RID: 11689
		private static readonly IntPtr NativeMethodInfoPtr_OnEndElement_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04002DAA RID: 11690
		private static readonly IntPtr NativeMethodInfoPtr_ReadCustomProviderData_Private_Void_String_IAttrList_0;

		// Token: 0x04002DAB RID: 11691
		private static readonly IntPtr NativeMethodInfoPtr_ReadLifetine_Private_Void_IAttrList_0;

		// Token: 0x04002DAC RID: 11692
		private static readonly IntPtr NativeMethodInfoPtr_ParseTime_Private_TimeSpan_String_0;

		// Token: 0x04002DAD RID: 11693
		private static readonly IntPtr NativeMethodInfoPtr_ReadChannel_Private_Void_IAttrList_Boolean_0;

		// Token: 0x04002DAE RID: 11694
		private static readonly IntPtr NativeMethodInfoPtr_ReadProvider_Private_ProviderData_String_IAttrList_Boolean_0;

		// Token: 0x04002DAF RID: 11695
		private static readonly IntPtr NativeMethodInfoPtr_ReadClientActivated_Private_Void_IAttrList_0;

		// Token: 0x04002DB0 RID: 11696
		private static readonly IntPtr NativeMethodInfoPtr_ReadServiceActivated_Private_Void_IAttrList_0;

		// Token: 0x04002DB1 RID: 11697
		private static readonly IntPtr NativeMethodInfoPtr_ReadClientWellKnown_Private_Void_IAttrList_0;

		// Token: 0x04002DB2 RID: 11698
		private static readonly IntPtr NativeMethodInfoPtr_ReadServiceWellKnown_Private_Void_IAttrList_0;

		// Token: 0x04002DB3 RID: 11699
		private static readonly IntPtr NativeMethodInfoPtr_ReadInteropXml_Private_Void_IAttrList_Boolean_0;

		// Token: 0x04002DB4 RID: 11700
		private static readonly IntPtr NativeMethodInfoPtr_ReadPreload_Private_Void_IAttrList_0;

		// Token: 0x04002DB5 RID: 11701
		private static readonly IntPtr NativeMethodInfoPtr_GetNotNull_Private_String_IAttrList_String_0;

		// Token: 0x04002DB6 RID: 11702
		private static readonly IntPtr NativeMethodInfoPtr_ExtractAssembly_Private_String_byref_String_0;

		// Token: 0x04002DB7 RID: 11703
		private static readonly IntPtr NativeMethodInfoPtr_OnChars_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04002DB8 RID: 11704
		private static readonly IntPtr NativeMethodInfoPtr_OnEndParsing_Public_Virtual_Final_New_Void_SmallXmlParser_0;
	}
}
