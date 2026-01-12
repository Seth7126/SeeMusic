using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Security
{
	// Token: 0x0200037C RID: 892
	[Serializable]
	public sealed class SecurityElement : Object
	{
		// Token: 0x06002B2F RID: 11055 RVA: 0x000F7FD4 File Offset: 0x000F61D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310473, RefRangeEnd = 1310474, XrefRangeStart = 1310472, XrefRangeEnd = 1310473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement(string tag)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000F8038 File Offset: 0x000F6238
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1310523, RefRangeEnd = 1310526, XrefRangeStart = 1310474, XrefRangeEnd = 1310523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement(string tag, string text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06002B31 RID: 11057 RVA: 0x000F80B4 File Offset: 0x000F62B4
		public unsafe ArrayList Children
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_get_Children_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x000F810C File Offset: 0x000F630C
		public unsafe string Tag
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_get_Tag_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170008DA RID: 2266
		// (set) Token: 0x06002B33 RID: 11059 RVA: 0x000F8158 File Offset: 0x000F6358
		public unsafe string Text
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1310548, RefRangeEnd = 1310549, XrefRangeStart = 1310526, XrefRangeEnd = 1310548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_set_Text_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x000F81B4 File Offset: 0x000F63B4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1310583, RefRangeEnd = 1310590, XrefRangeStart = 1310549, XrefRangeEnd = 1310583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAttribute(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_AddAttribute_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x000F8228 File Offset: 0x000F6428
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1310603, RefRangeEnd = 1310605, XrefRangeStart = 1310590, XrefRangeEnd = 1310603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChild(SecurityElement child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_AddChild_Public_Void_SecurityElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x000F8284 File Offset: 0x000F6484
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1310636, RefRangeEnd = 1310640, XrefRangeStart = 1310605, XrefRangeEnd = 1310636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Escape(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_Escape_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x000F82D8 File Offset: 0x000F64D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1310669, RefRangeEnd = 1310672, XrefRangeStart = 1310640, XrefRangeEnd = 1310669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Unescape(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_Unescape_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x000F832C File Offset: 0x000F652C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310672, XrefRangeEnd = 1310673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidAttributeName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_IsValidAttributeName_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x000F8384 File Offset: 0x000F6584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310673, XrefRangeEnd = 1310674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidAttributeValue(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_IsValidAttributeValue_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x000F83DC File Offset: 0x000F65DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310674, XrefRangeEnd = 1310675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidTag(string tag)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_IsValidTag_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x000F8434 File Offset: 0x000F6634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310675, XrefRangeEnd = 1310676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidText(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_IsValidText_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x000F848C File Offset: 0x000F668C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1310680, RefRangeEnd = 1310682, XrefRangeStart = 1310676, XrefRangeEnd = 1310680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement SearchForChildByTag(string tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_SearchForChildByTag_Public_SecurityElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x000F84FC File Offset: 0x000F66FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310682, XrefRangeEnd = 1310687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x000F8548 File Offset: 0x000F6748
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1310754, RefRangeEnd = 1310756, XrefRangeStart = 1310687, XrefRangeEnd = 1310754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToXml(ref StringBuilder s, int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(s);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_ToXml_Private_Void_byref_StringBuilder_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			s = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x000F85D4 File Offset: 0x000F67D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310779, RefRangeEnd = 1310780, XrefRangeStart = 1310756, XrefRangeEnd = 1310779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityElement.SecurityAttribute GetAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_GetAttribute_Internal_SecurityAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement.SecurityAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (set) Token: 0x06002B40 RID: 11072 RVA: 0x000F8644 File Offset: 0x000F6844
		public unsafe string m_strText
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_set_m_strText_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x000F86A0 File Offset: 0x000F68A0
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1310793, RefRangeEnd = 1310810, XrefRangeStart = 1310780, XrefRangeEnd = 1310793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SearchForTextOfLocalName(string strLocalName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strLocalName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.NativeMethodInfoPtr_SearchForTextOfLocalName_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000F8704 File Offset: 0x000F6904
		// Note: this type is marked as 'beforefieldinit'.
		static SecurityElement()
		{
			Il2CppClassPointerStore<SecurityElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "SecurityElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr);
			SecurityElement.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "text");
			SecurityElement.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "tag");
			SecurityElement.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "attributes");
			SecurityElement.NativeFieldInfoPtr_children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "children");
			SecurityElement.NativeFieldInfoPtr_invalid_tag_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "invalid_tag_chars");
			SecurityElement.NativeFieldInfoPtr_invalid_text_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "invalid_text_chars");
			SecurityElement.NativeFieldInfoPtr_invalid_attr_name_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "invalid_attr_name_chars");
			SecurityElement.NativeFieldInfoPtr_invalid_attr_value_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "invalid_attr_value_chars");
			SecurityElement.NativeFieldInfoPtr_invalid_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "invalid_chars");
			SecurityElement.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669551);
			SecurityElement.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669552);
			SecurityElement.NativeMethodInfoPtr_get_Children_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669553);
			SecurityElement.NativeMethodInfoPtr_get_Tag_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669554);
			SecurityElement.NativeMethodInfoPtr_set_Text_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669555);
			SecurityElement.NativeMethodInfoPtr_AddAttribute_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669556);
			SecurityElement.NativeMethodInfoPtr_AddChild_Public_Void_SecurityElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669557);
			SecurityElement.NativeMethodInfoPtr_Escape_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669558);
			SecurityElement.NativeMethodInfoPtr_Unescape_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669559);
			SecurityElement.NativeMethodInfoPtr_IsValidAttributeName_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669560);
			SecurityElement.NativeMethodInfoPtr_IsValidAttributeValue_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669561);
			SecurityElement.NativeMethodInfoPtr_IsValidTag_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669562);
			SecurityElement.NativeMethodInfoPtr_IsValidText_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669563);
			SecurityElement.NativeMethodInfoPtr_SearchForChildByTag_Public_SecurityElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669564);
			SecurityElement.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669565);
			SecurityElement.NativeMethodInfoPtr_ToXml_Private_Void_byref_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669566);
			SecurityElement.NativeMethodInfoPtr_GetAttribute_Internal_SecurityAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669567);
			SecurityElement.NativeMethodInfoPtr_set_m_strText_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669568);
			SecurityElement.NativeMethodInfoPtr_SearchForTextOfLocalName_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, 100669569);
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0000215C File Offset: 0x0000035C
		public SecurityElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x000F8964 File Offset: 0x000F6B64
		// (set) Token: 0x06002B45 RID: 11077 RVA: 0x000F898D File Offset: 0x000F6B8D
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002B46 RID: 11078 RVA: 0x000F89B4 File Offset: 0x000F6BB4
		// (set) Token: 0x06002B47 RID: 11079 RVA: 0x000F89DD File Offset: 0x000F6BDD
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x000F8A04 File Offset: 0x000F6C04
		// (set) Token: 0x06002B49 RID: 11081 RVA: 0x000F8A38 File Offset: 0x000F6C38
		public unsafe ArrayList attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06002B4A RID: 11082 RVA: 0x000F8A60 File Offset: 0x000F6C60
		// (set) Token: 0x06002B4B RID: 11083 RVA: 0x000F8A94 File Offset: 0x000F6C94
		public unsafe ArrayList children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.NativeFieldInfoPtr_children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x000F8ABC File Offset: 0x000F6CBC
		// (set) Token: 0x06002B4D RID: 11085 RVA: 0x000F8AE7 File Offset: 0x000F6CE7
		public unsafe static Il2CppStructArray<char> invalid_tag_chars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SecurityElement.NativeFieldInfoPtr_invalid_tag_chars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityElement.NativeFieldInfoPtr_invalid_tag_chars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x000F8AFC File Offset: 0x000F6CFC
		// (set) Token: 0x06002B4F RID: 11087 RVA: 0x000F8B27 File Offset: 0x000F6D27
		public unsafe static Il2CppStructArray<char> invalid_text_chars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SecurityElement.NativeFieldInfoPtr_invalid_text_chars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityElement.NativeFieldInfoPtr_invalid_text_chars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000F8B3C File Offset: 0x000F6D3C
		// (set) Token: 0x06002B51 RID: 11089 RVA: 0x000F8B67 File Offset: 0x000F6D67
		public unsafe static Il2CppStructArray<char> invalid_attr_name_chars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SecurityElement.NativeFieldInfoPtr_invalid_attr_name_chars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityElement.NativeFieldInfoPtr_invalid_attr_name_chars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x000F8B7C File Offset: 0x000F6D7C
		// (set) Token: 0x06002B53 RID: 11091 RVA: 0x000F8BA7 File Offset: 0x000F6DA7
		public unsafe static Il2CppStructArray<char> invalid_attr_value_chars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SecurityElement.NativeFieldInfoPtr_invalid_attr_value_chars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityElement.NativeFieldInfoPtr_invalid_attr_value_chars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x000F8BBC File Offset: 0x000F6DBC
		// (set) Token: 0x06002B55 RID: 11093 RVA: 0x000F8BE7 File Offset: 0x000F6DE7
		public unsafe static Il2CppStructArray<char> invalid_chars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SecurityElement.NativeFieldInfoPtr_invalid_chars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityElement.NativeFieldInfoPtr_invalid_chars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400269A RID: 9882
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x0400269B RID: 9883
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x0400269C RID: 9884
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x0400269D RID: 9885
		private static readonly IntPtr NativeFieldInfoPtr_children;

		// Token: 0x0400269E RID: 9886
		private static readonly IntPtr NativeFieldInfoPtr_invalid_tag_chars;

		// Token: 0x0400269F RID: 9887
		private static readonly IntPtr NativeFieldInfoPtr_invalid_text_chars;

		// Token: 0x040026A0 RID: 9888
		private static readonly IntPtr NativeFieldInfoPtr_invalid_attr_name_chars;

		// Token: 0x040026A1 RID: 9889
		private static readonly IntPtr NativeFieldInfoPtr_invalid_attr_value_chars;

		// Token: 0x040026A2 RID: 9890
		private static readonly IntPtr NativeFieldInfoPtr_invalid_chars;

		// Token: 0x040026A3 RID: 9891
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040026A4 RID: 9892
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x040026A5 RID: 9893
		private static readonly IntPtr NativeMethodInfoPtr_get_Children_Public_get_ArrayList_0;

		// Token: 0x040026A6 RID: 9894
		private static readonly IntPtr NativeMethodInfoPtr_get_Tag_Public_get_String_0;

		// Token: 0x040026A7 RID: 9895
		private static readonly IntPtr NativeMethodInfoPtr_set_Text_Public_set_Void_String_0;

		// Token: 0x040026A8 RID: 9896
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Public_Void_String_String_0;

		// Token: 0x040026A9 RID: 9897
		private static readonly IntPtr NativeMethodInfoPtr_AddChild_Public_Void_SecurityElement_0;

		// Token: 0x040026AA RID: 9898
		private static readonly IntPtr NativeMethodInfoPtr_Escape_Public_Static_String_String_0;

		// Token: 0x040026AB RID: 9899
		private static readonly IntPtr NativeMethodInfoPtr_Unescape_Private_Static_String_String_0;

		// Token: 0x040026AC RID: 9900
		private static readonly IntPtr NativeMethodInfoPtr_IsValidAttributeName_Public_Static_Boolean_String_0;

		// Token: 0x040026AD RID: 9901
		private static readonly IntPtr NativeMethodInfoPtr_IsValidAttributeValue_Public_Static_Boolean_String_0;

		// Token: 0x040026AE RID: 9902
		private static readonly IntPtr NativeMethodInfoPtr_IsValidTag_Public_Static_Boolean_String_0;

		// Token: 0x040026AF RID: 9903
		private static readonly IntPtr NativeMethodInfoPtr_IsValidText_Public_Static_Boolean_String_0;

		// Token: 0x040026B0 RID: 9904
		private static readonly IntPtr NativeMethodInfoPtr_SearchForChildByTag_Public_SecurityElement_String_0;

		// Token: 0x040026B1 RID: 9905
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040026B2 RID: 9906
		private static readonly IntPtr NativeMethodInfoPtr_ToXml_Private_Void_byref_StringBuilder_Int32_0;

		// Token: 0x040026B3 RID: 9907
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Internal_SecurityAttribute_String_0;

		// Token: 0x040026B4 RID: 9908
		private static readonly IntPtr NativeMethodInfoPtr_set_m_strText_Internal_set_Void_String_0;

		// Token: 0x040026B5 RID: 9909
		private static readonly IntPtr NativeMethodInfoPtr_SearchForTextOfLocalName_Internal_String_String_0;

		// Token: 0x0200037D RID: 893
		public class SecurityAttribute : Object
		{
			// Token: 0x06002B56 RID: 11094 RVA: 0x000F8BFC File Offset: 0x000F6DFC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1310471, RefRangeEnd = 1310472, XrefRangeStart = 1310430, XrefRangeEnd = 1310471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SecurityAttribute(string name, string value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.SecurityAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170008DE RID: 2270
			// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000F8C78 File Offset: 0x000F6E78
			public unsafe string Name
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.SecurityAttribute.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170008DF RID: 2271
			// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000F8CC4 File Offset: 0x000F6EC4
			public unsafe string Value
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityElement.SecurityAttribute.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06002B59 RID: 11097 RVA: 0x000F8D10 File Offset: 0x000F6F10
			// Note: this type is marked as 'beforefieldinit'.
			static SecurityAttribute()
			{
				Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SecurityElement>.NativeClassPtr, "SecurityAttribute");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr);
				SecurityElement.SecurityAttribute.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr, "_name");
				SecurityElement.SecurityAttribute.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr, "_value");
				SecurityElement.SecurityAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr, 100669571);
				SecurityElement.SecurityAttribute.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr, 100669572);
				SecurityElement.SecurityAttribute.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityElement.SecurityAttribute>.NativeClassPtr, 100669573);
			}

			// Token: 0x06002B5A RID: 11098 RVA: 0x0000215C File Offset: 0x0000035C
			public SecurityAttribute(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008DC RID: 2268
			// (get) Token: 0x06002B5B RID: 11099 RVA: 0x000F8DA0 File Offset: 0x000F6FA0
			// (set) Token: 0x06002B5C RID: 11100 RVA: 0x000F8DC9 File Offset: 0x000F6FC9
			public unsafe string _name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.SecurityAttribute.NativeFieldInfoPtr__name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.SecurityAttribute.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170008DD RID: 2269
			// (get) Token: 0x06002B5D RID: 11101 RVA: 0x000F8DF0 File Offset: 0x000F6FF0
			// (set) Token: 0x06002B5E RID: 11102 RVA: 0x000F8E19 File Offset: 0x000F7019
			public unsafe string _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.SecurityAttribute.NativeFieldInfoPtr__value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityElement.SecurityAttribute.NativeFieldInfoPtr__value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040026B6 RID: 9910
			private static readonly IntPtr NativeFieldInfoPtr__name;

			// Token: 0x040026B7 RID: 9911
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x040026B8 RID: 9912
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

			// Token: 0x040026B9 RID: 9913
			private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

			// Token: 0x040026BA RID: 9914
			private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;
		}
	}
}
