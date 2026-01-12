using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200069A RID: 1690
	public sealed class IdnMapping : Object
	{
		// Token: 0x06005259 RID: 21081 RVA: 0x001BCF78 File Offset: 0x001BB178
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1355574, RefRangeEnd = 1355577, XrefRangeStart = 1355427, XrefRangeEnd = 1355574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdnMapping()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x001BCFC4 File Offset: 0x001BB1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355577, XrefRangeEnd = 1355579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600525B RID: 21083 RVA: 0x001BD02C File Offset: 0x001BB22C
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600525C RID: 21084 RVA: 0x001BD07C File Offset: 0x001BB27C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1355580, RefRangeEnd = 1355582, XrefRangeStart = 1355579, XrefRangeEnd = 1355580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAscii(string unicode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(unicode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_GetAscii_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x001BD0E0 File Offset: 0x001BB2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355582, XrefRangeEnd = 1355583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAscii(string unicode, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(unicode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_GetAscii_Public_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600525E RID: 21086 RVA: 0x001BD168 File Offset: 0x001BB368
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1355614, RefRangeEnd = 1355618, XrefRangeStart = 1355583, XrefRangeEnd = 1355614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Convert(string input, int index, int count, bool toAscii)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toAscii;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_Convert_Private_String_String_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600525F RID: 21087 RVA: 0x001BD204 File Offset: 0x001BB404
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1355632, RefRangeEnd = 1355634, XrefRangeStart = 1355618, XrefRangeEnd = 1355632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToAscii(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_ToAscii_Private_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005260 RID: 21088 RVA: 0x001BD27C File Offset: 0x001BB47C
		[CallerCount(0)]
		public unsafe void VerifyLength(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_VerifyLength_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005261 RID: 21089 RVA: 0x001BD2E8 File Offset: 0x001BB4E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1355641, RefRangeEnd = 1355643, XrefRangeStart = 1355634, XrefRangeEnd = 1355641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string NamePrep(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_NamePrep_Private_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005262 RID: 21090 RVA: 0x001BD360 File Offset: 0x001BB560
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355653, RefRangeEnd = 1355654, XrefRangeStart = 1355643, XrefRangeEnd = 1355653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VerifyProhibitedCharacters(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_VerifyProhibitedCharacters_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005263 RID: 21091 RVA: 0x001BD3CC File Offset: 0x001BB5CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355658, RefRangeEnd = 1355659, XrefRangeStart = 1355654, XrefRangeEnd = 1355658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VerifyStd3AsciiRules(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_VerifyStd3AsciiRules_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x001BD438 File Offset: 0x001BB638
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1355660, RefRangeEnd = 1355663, XrefRangeStart = 1355659, XrefRangeEnd = 1355660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetUnicode(string ascii)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ascii);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_GetUnicode_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x001BD49C File Offset: 0x001BB69C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355663, XrefRangeEnd = 1355664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetUnicode(string ascii, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ascii);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_GetUnicode_Public_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x001BD524 File Offset: 0x001BB724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355679, RefRangeEnd = 1355680, XrefRangeStart = 1355664, XrefRangeEnd = 1355679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToUnicode(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdnMapping.NativeMethodInfoPtr_ToUnicode_Private_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005267 RID: 21095 RVA: 0x001BD59C File Offset: 0x001BB79C
		// Note: this type is marked as 'beforefieldinit'.
		static IdnMapping()
		{
			Il2CppClassPointerStore<IdnMapping>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "IdnMapping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr);
			IdnMapping.NativeFieldInfoPtr_allow_unassigned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, "allow_unassigned");
			IdnMapping.NativeFieldInfoPtr_use_std3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, "use_std3");
			IdnMapping.NativeFieldInfoPtr_puny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, "puny");
			IdnMapping.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674259);
			IdnMapping.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674260);
			IdnMapping.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674261);
			IdnMapping.NativeMethodInfoPtr_GetAscii_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674262);
			IdnMapping.NativeMethodInfoPtr_GetAscii_Public_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674263);
			IdnMapping.NativeMethodInfoPtr_Convert_Private_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674264);
			IdnMapping.NativeMethodInfoPtr_ToAscii_Private_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674265);
			IdnMapping.NativeMethodInfoPtr_VerifyLength_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674266);
			IdnMapping.NativeMethodInfoPtr_NamePrep_Private_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674267);
			IdnMapping.NativeMethodInfoPtr_VerifyProhibitedCharacters_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674268);
			IdnMapping.NativeMethodInfoPtr_VerifyStd3AsciiRules_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674269);
			IdnMapping.NativeMethodInfoPtr_GetUnicode_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674270);
			IdnMapping.NativeMethodInfoPtr_GetUnicode_Public_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674271);
			IdnMapping.NativeMethodInfoPtr_ToUnicode_Private_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdnMapping>.NativeClassPtr, 100674272);
		}

		// Token: 0x06005268 RID: 21096 RVA: 0x0000215C File Offset: 0x0000035C
		public IdnMapping(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06005269 RID: 21097 RVA: 0x001BD720 File Offset: 0x001BB920
		// (set) Token: 0x0600526A RID: 21098 RVA: 0x001BD748 File Offset: 0x001BB948
		public unsafe bool allow_unassigned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdnMapping.NativeFieldInfoPtr_allow_unassigned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdnMapping.NativeFieldInfoPtr_allow_unassigned)) = value;
			}
		}

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x0600526B RID: 21099 RVA: 0x001BD76C File Offset: 0x001BB96C
		// (set) Token: 0x0600526C RID: 21100 RVA: 0x001BD794 File Offset: 0x001BB994
		public unsafe bool use_std3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdnMapping.NativeFieldInfoPtr_use_std3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdnMapping.NativeFieldInfoPtr_use_std3)) = value;
			}
		}

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x0600526D RID: 21101 RVA: 0x001BD7B8 File Offset: 0x001BB9B8
		// (set) Token: 0x0600526E RID: 21102 RVA: 0x001BD7EC File Offset: 0x001BB9EC
		public unsafe Punycode puny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdnMapping.NativeFieldInfoPtr_puny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Punycode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdnMapping.NativeFieldInfoPtr_puny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040045BB RID: 17851
		private static readonly IntPtr NativeFieldInfoPtr_allow_unassigned;

		// Token: 0x040045BC RID: 17852
		private static readonly IntPtr NativeFieldInfoPtr_use_std3;

		// Token: 0x040045BD RID: 17853
		private static readonly IntPtr NativeFieldInfoPtr_puny;

		// Token: 0x040045BE RID: 17854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040045BF RID: 17855
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040045C0 RID: 17856
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040045C1 RID: 17857
		private static readonly IntPtr NativeMethodInfoPtr_GetAscii_Public_String_String_0;

		// Token: 0x040045C2 RID: 17858
		private static readonly IntPtr NativeMethodInfoPtr_GetAscii_Public_String_String_Int32_Int32_0;

		// Token: 0x040045C3 RID: 17859
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Private_String_String_Int32_Int32_Boolean_0;

		// Token: 0x040045C4 RID: 17860
		private static readonly IntPtr NativeMethodInfoPtr_ToAscii_Private_String_String_Int32_0;

		// Token: 0x040045C5 RID: 17861
		private static readonly IntPtr NativeMethodInfoPtr_VerifyLength_Private_Void_String_Int32_0;

		// Token: 0x040045C6 RID: 17862
		private static readonly IntPtr NativeMethodInfoPtr_NamePrep_Private_String_String_Int32_0;

		// Token: 0x040045C7 RID: 17863
		private static readonly IntPtr NativeMethodInfoPtr_VerifyProhibitedCharacters_Private_Void_String_Int32_0;

		// Token: 0x040045C8 RID: 17864
		private static readonly IntPtr NativeMethodInfoPtr_VerifyStd3AsciiRules_Private_Void_String_Int32_0;

		// Token: 0x040045C9 RID: 17865
		private static readonly IntPtr NativeMethodInfoPtr_GetUnicode_Public_String_String_0;

		// Token: 0x040045CA RID: 17866
		private static readonly IntPtr NativeMethodInfoPtr_GetUnicode_Public_String_String_Int32_Int32_0;

		// Token: 0x040045CB RID: 17867
		private static readonly IntPtr NativeMethodInfoPtr_ToUnicode_Private_String_String_Int32_0;
	}
}
